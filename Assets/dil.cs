using UnityEngine;
using System.Collections.Generic;
using System.Linq; 
using System.IO; 
using System; // ✅ Action/Event kullanmak için eklendi

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;
    
    // ✅ YENİ EKLENTİ: Dil değiştiğinde PlayerStats gibi dinamik UI'ları bilgilendirir.
    public event Action OnLanguageChanged; 

    [Header("Ayarlar")]
    public string defaultLanguage = "TR";
    public string currentLanguage;
    public string csvFileName = "LocalizationData"; 
    
    private Dictionary<string, Dictionary<string, string>> localizedText = new Dictionary<string, Dictionary<string, string>>();
    private Dictionary<string, string> currentTranslations;
    private List<string> availableLanguages; 
    private int currentLanguageIndex = 0; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
            LoadLocalizedText();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Tab tuşu ile dil değiştirme
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CycleLanguage();
        }
    }

    private void LoadLocalizedText()
    {
        TextAsset csvFile = Resources.Load<TextAsset>(csvFileName);

        if (csvFile == null)
        {
            Debug.LogError("Lokalizasyon dosyası bulunamadı: Resources/" + csvFileName + ". Lütfen dosyayı kontrol edin.");
            return;
        }

        string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length <= 1) return;

        string[] headers = lines[0].Split(',');
        availableLanguages = headers.Skip(1).ToList(); 

        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');
            if (columns.Length < headers.Length) continue;

            string key = columns[0];
            Dictionary<string, string> translations = new Dictionary<string, string>();
            
            for (int j = 1; j < headers.Length; j++)
            {
                // Çeviriyi eklerken trim yaparak boşlukları temizlemek iyi bir uygulamadır
                translations.Add(headers[j].Trim(), columns[j].Trim()); 
            }

            localizedText.Add(key, translations);
        }

        if (localizedText.Count > 0 && availableLanguages.Contains(defaultLanguage))
        {
            currentLanguageIndex = availableLanguages.IndexOf(defaultLanguage);
            SetLanguage(defaultLanguage);
        }
        else if (availableLanguages.Count > 0)
        {
            currentLanguageIndex = 0;
            SetLanguage(availableLanguages[0]); 
        }
    }

    public void CycleLanguage()
    {
        if (availableLanguages == null || availableLanguages.Count <= 1) return;

        currentLanguageIndex = (currentLanguageIndex + 1) % availableLanguages.Count;
        
        string nextLanguageCode = availableLanguages[currentLanguageIndex];
        SetLanguage(nextLanguageCode);
    }

    public void SetLanguage(string languageCode)
    {
        if (availableLanguages != null && availableLanguages.Contains(languageCode))
        {
            currentLanguage = languageCode;
            currentTranslations = new Dictionary<string, string>();
            
            foreach (var item in localizedText)
            {
                // Dictionary'de anahtarın olup olmadığını kontrol etmek daha güvenlidir.
                if(item.Value.ContainsKey(languageCode))
                {
                    currentTranslations.Add(item.Key, item.Value[languageCode]);
                }
            }
            
            if (TextManager.Instance != null)
            {
                TextManager.Instance.UpdateAllText(); 
            }
            
            // ✅ YENİ EKLENTİ: Dil değiştiğini bildir!
            OnLanguageChanged?.Invoke(); 
        }
        else
        {
            Debug.LogError($"Dil kodu '{languageCode}' geçersiz veya mevcut değil.");
        }
    }

    public string GetLocalizedValue(string key)
    {
        if (currentTranslations != null && currentTranslations.ContainsKey(key))
        {
            return currentTranslations[key];
        }

        Debug.LogWarning($"Lokalizasyon Anahtarı bulunamadı: {key}");
        return key; 
    }

    public string GetLocalizedValueWithParam(string key, object paramValue)
    {
        string template = GetLocalizedValue(key);
        // Parametreleri şablona yerleştirir (Örn: "Altın: {0}" -> "Altın: 5")
        return string.Format(template, paramValue); 
    }
}