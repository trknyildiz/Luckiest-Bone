using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ClickerUpgrade : MonoBehaviour
{
    // ✅ YENİ: Yükseltme seviyesini takip eden değişken
    [Header("Seviye Takibi")]
    [Tooltip("Mevcut yükseltme seviyesi (0'dan başlar).")]
    public int currentUpgradeLevel = 0;

    // ✅ YENİ: Yükseltme maliyetleri dizisi (Public olarak Inspector'da ayarlanır)
    [Header("Yükseltme Değerleri")]
    [Tooltip("Her seviye için ödenmesi gereken ALTIN maliyeti.")]
    public float[] costPerLevel = { 10f, 15f, 25f, 50f, 80f, 120f };
    
    // ✅ YENİ: Her yükseltmede kazanımı artırma miktarları dizisi
    [Tooltip("Her seviye için temel kazanımı artırma miktarı (goldPerClick).")]
    public float[] gainPerLevel = { 0.50f, 1.0f, 1.5f, 2.0f, 2.5f, 3.0f };

    [Header("UI Bağlantıları")]
    public Button upgradeButton;
    public TextMeshProUGUI upgradeCostText;
    
    // Yöneticiler
    private ClickerGameManager gameManager;
    private PlayerStats playerStats;
    // 💾 KALICI VERİ REFERANSI
    private SceneDataPersistence dataPersistence; 

    void Start()
    {
        gameManager = ClickerGameManager.Instance;
        playerStats = PlayerStats.Instance;
        dataPersistence = SceneDataPersistence.Instance; // 1. Kalıcı veriyi al

        if (gameManager == null) Debug.LogError("[ClickerUpgrade] ClickerGameManager bulunamadı!");
        if (playerStats == null) Debug.LogError("[ClickerUpgrade] PlayerStats bulunamadı!");
        
        // 🚨 SEVİYEYİ YÜKLE 🚨
        if (dataPersistence != null)
        {
            // Kalıcı verideki seviyeyi çek
            currentUpgradeLevel = dataPersistence.clickUpgradeLevel; 
            Debug.Log($"[ClickUpgrade] Yüklenen Seviye: {currentUpgradeLevel}");
        }

        // Butonun event'ini bağla
        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(AttemptUpgrade);
        }
        
        // UI'ı ve buton durumunu başlangıçta güncelle
        UpdateUpgradeUI();
        CheckButtonState();
    }
    
    // Yükseltme butonu tıklandığında çağrılır
    public void AttemptUpgrade()
    {
        if (gameManager == null || playerStats == null) return;
        
        // 1. Maksimum seviyeyi kontrol et (Dizinin dışına çıkmayı engelle)
        if (currentUpgradeLevel >= costPerLevel.Length)
        {
            Debug.Log("🎉 Maksimum yükseltme seviyesine ulaşıldı!");
            return;
        }

        float currentCost = costPerLevel[currentUpgradeLevel];
        float currentGain = gainPerLevel[currentUpgradeLevel];
        
        // 2. Maliyeti harcamayı dene
        if (playerStats.SpendCoins(currentCost))
        {
            // 3. Başarılı: Tıklama kazancını artır.
            gameManager.UpdateBaseClickValue(currentGain);

            // 4. Yükseltme seviyesini ilerlet
            currentUpgradeLevel++;
            
            // 💾 SEVİYEYİ KAYDET 💾
            if (dataPersistence != null)
            {
                // Yeni seviyeyi kalıcı veriye yaz
                dataPersistence.clickUpgradeLevel = currentUpgradeLevel; 
                Debug.Log($"[ClickUpgrade] Yeni Seviye Kalıcı Veriye Kaydedildi: {currentUpgradeLevel}");
            }
            
            Debug.Log($"⬆️ Yükseltme {currentUpgradeLevel} başarılı. Eklenen Kazanım: {currentGain:F2}");

            // 5. UI'ı ve buton durumunu güncelle
            UpdateUpgradeUI();
            CheckButtonState();
        }
        // Yetersiz altın durumunda SpendCoins metodu zaten log yazdırır.
    }

    // Maliyet UI'ını günceller (Metodun geri kalanı aynı)
    private void UpdateUpgradeUI()
    {
        if (upgradeCostText == null) return;

        // 1. Maksimum seviye kontrolü
        if (currentUpgradeLevel >= costPerLevel.Length)
        {
            upgradeCostText.text = "MAX"; 
            return;
        }

        // 2. Bir sonraki seviye için maliyeti al
        float nextCost = costPerLevel[currentUpgradeLevel];
        
        string costDisplay = nextCost.ToString("F2");
        
        // Metni sadece maliyet olarak ayarla.
        upgradeCostText.text = costDisplay;
    }

    void Update()
    {
        CheckButtonState();
    }

    // Yükseltme Butonunun Durumunu Kontrol Et (Metodun geri kalanı aynı)
    private void CheckButtonState()
    {
        if (upgradeButton == null || playerStats == null) return;
        
        // Maksimum seviyedeyse pasif yap
        if (currentUpgradeLevel >= costPerLevel.Length)
        {
            upgradeButton.interactable = false;
            return;
        }

        float nextCost = costPerLevel[currentUpgradeLevel];

        // Yeterli altın varsa butonu etkileştir
        bool canAfford = playerStats.currentCoins >= nextCost;
        
        if (upgradeButton.interactable != canAfford)
        {
            upgradeButton.interactable = canAfford;
        }
    }
}