using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections; 

public class PlayerStats : MonoBehaviour
{
    // === Singleton Deseni ile Sahneler Arası Kalıcılık ===
    public static PlayerStats Instance;

    // ✅ float olarak güncellendi!
    public float currentCoins = 0.0f; 
    
    [Header("UI Bağlantısı")]
    [Tooltip("Bu alana elle atama yapılması gerekmez. Sahne yüklenince otomatik aranır.")]
    public TextMeshProUGUI coinTextDisplay; 

    private const string CoinUITag = "CoinDisplay"; 

    void Awake()
    {
        // 1. Singleton Kontrolü ve Kalıcılık
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Sahne değişimi olayına abone ol
            SceneManager.sceneLoaded += OnSceneLoaded; 
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        // 2. LocalizationManager hazırsa, hemen abone ol.
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += UpdateCoinUI;
        }
        
        // UI güncellemesini bir kare erteleyen Coroutine'i başlat
        StartCoroutine(DeferredInitialUIUpdate());
    }

    // Uygulama kapatılırken abonelikten çık
    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        
        if (LocalizationManager.Instance != null && Instance == this)
        {
            LocalizationManager.Instance.OnLanguageChanged -= UpdateCoinUI;
        }
    }
    
    // Başlangıç UI Güncellemesini Erteleme Metodu
    private IEnumerator DeferredInitialUIUpdate()
    {
        yield return null;
        UpdateCoinUI();
        Debug.Log("[DEBUG] Başlangıç UI Güncellemesi bir kare sonra yapıldı.");
    }
    
    // OnSceneLoaded Metodu
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(DeferredSceneUpdates()); 
    }
    
    // OnSceneLoaded içindeki UI arama ve Kamera odaklama işlerini yapar.
    private IEnumerator DeferredSceneUpdates()
    {
        yield return null; // Bir sonraki kareye bekle

        // === 1. UI Referansını Yeniden Kurma ===
        GameObject uiObject = GameObject.FindGameObjectWithTag(CoinUITag);
        
        if (uiObject != null)
        {
            coinTextDisplay = uiObject.GetComponent<TextMeshProUGUI>();
            if (coinTextDisplay == null)
            {
                 Debug.LogError($"PlayerStats: '{CoinUITag}' Tag'li objede TextMeshProUGUI bileşeni bulunamadı.");
            }
        }
        else
        {
            coinTextDisplay = null;
            Debug.LogWarning($"PlayerStats: Yeni sahnede '{CoinUITag}' Tag'li UI objesi bulunamadı.");
        }

        // Yeni UI referansını aldıktan sonra altın miktarını ekranda göster.
        UpdateCoinUI(); 
        
        // === 2. Kamerayı Odaklama ===
        // ✅ Uyarı düzeltildi: FindObjectOfType yerine FindAnyObjectByType kullanıldı.
        CameraFollow cameraFollow = FindAnyObjectByType<CameraFollow>(); 
        
        if (cameraFollow != null)
        {
            // Bu metodun CameraFollow script'inizde tanımlı olduğundan emin olun.
            cameraFollow.SnapToTarget(); 
        }
    }

    // Altın ekler
    // ✅ Parametre float olarak değiştirildi
    public void AddCoins(float amount) 
    {
        if (amount > 0f)
        {
            currentCoins += amount;
            UpdateCoinUI(); 
        }
    }

    // Altın harcamayı dener
    // ✅ Parametre float olarak değiştirildi
    public bool SpendCoins(float amount) 
    {
        if (amount > 0f && currentCoins >= amount)
        {
            currentCoins -= amount;
            UpdateCoinUI();
            return true; 
        }
        else
        {
            if (LocalizationManager.Instance != null)
            {
                Debug.Log(LocalizationManager.Instance.GetLocalizedValue("INSUFFICIENT_COIN"));
            }
            return false; 
        }
    }

    // UI Metnini günceller ve Lokalizasyonu kullanır
    private void UpdateCoinUI()
    {
        // Ondalıklı gösterim için "F2" (virgülden sonra 2 hane) formatı kullanılır.
        string formattedCoins = currentCoins.ToString("F2"); 

        if (coinTextDisplay != null && LocalizationManager.Instance != null)
        {
            string localizedString = LocalizationManager.Instance.GetLocalizedValueWithParam("COIN_TEXT", formattedCoins);
            
            coinTextDisplay.text = localizedString;
        }
        else if (coinTextDisplay != null)
        {
            // LocalizationManager hazır değilse, en azından sayıyı göster.
            coinTextDisplay.text = "COINS: " + formattedCoins;
        }
    }
}