using UnityEngine;
using TMPro;

public class TextUpdaterComponent : MonoBehaviour
{
    public string localizationKey; 
    private TextMeshProUGUI textComponent;

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        
        if (TextManager.Instance != null)
        {
            TextManager.Instance.Register(this); 
        }
        else
        {
             Debug.LogError("TextManager sahneye eklenmemiş veya başlatılmamış!");
        }
    }

    void Start()
    {
        // Başlangıçta metni bir kez güncelle
        UpdateText();
    }

    void OnDestroy()
    {
        if (TextManager.Instance != null)
        {
            TextManager.Instance.Unregister(this); 
        }
    }

    public void UpdateText()
    {
        if (LocalizationManager.Instance != null && textComponent != null)
        {
            if (string.IsNullOrEmpty(localizationKey)) 
            {
                Debug.LogWarning($"'{gameObject.name}' objesinde Localization Key boş bırakılmış.");
                textComponent.text = "---KEY EKSİK---"; 
                return;
            }

            textComponent.text = LocalizationManager.Instance.GetLocalizedValue(localizationKey);
        }
    }
}