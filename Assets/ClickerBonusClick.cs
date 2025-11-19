using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BonusUpgrade : MonoBehaviour
{
    // === Upgrade Ayarları ===
    [Header("Upgrade: x2 Bonus İhtimali")]
    [Tooltip("Mevcut x2 Bonus İhtimali Seviyesi (0'dan başlar).")]
    public int currentBonusLevel = 0; 

    [Tooltip("x2 Bonus İhtimali için ödenmesi gereken ALTIN maliyeti.")]
    public float[] bonusCostPerLevel = { 5f, 10f, 20f }; 
    
    [Tooltip("Her seviye için x2 bonusunun kazanılma ihtimali (Örn: 0.05 = %5).")]
    public float[] bonusChancePerLevel = { 0.05f, 0.10f, 0.15f }; 
    
    [HideInInspector]
    public float currentBonusChance = 0f; 

    [Header("UI Bağlantıları")]
    public Button bonusUpgradeButton;
    public TextMeshProUGUI bonusCostText;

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
        
        // 🚨 SEVİYEYİ YÜKLE 🚨
        if (dataPersistence != null)
        {
            // Kalıcı verideki seviyeyi çek
            currentBonusLevel = dataPersistence.bonusUpgradeLevel;
            Debug.Log($"[BonusUpgrade] Yüklenen Seviye: {currentBonusLevel}");
        }

        // Başlangıçta mevcut seviyeye göre ihtimali hesapla ve Manager'a bildir
        if (currentBonusLevel > 0 && currentBonusLevel <= bonusChancePerLevel.Length)
        {
            // currentBonusLevel - 1, şu anda sahip olunan son yükseltme seviyesinin kazancını temsil eder.
            currentBonusChance = bonusChancePerLevel[currentBonusLevel - 1]; 
        }
        else if (currentBonusLevel == 0 && bonusChancePerLevel.Length > 0)
        {
             // Başlangıçta seviye 0 ise ihtimal 0 olmalıdır.
             currentBonusChance = 0f;
        }

        // Manager'a başlangıç bonus ihtimalini bildir
        if (gameManager != null)
        {
             gameManager.UpdateBonusChance(currentBonusChance);
        }

        // Butonun event'ini bağla
        if (bonusUpgradeButton != null)
        {
            bonusUpgradeButton.onClick.RemoveAllListeners();
            bonusUpgradeButton.onClick.AddListener(AttemptBonusUpgrade);
        }
        
        // UI'ı ve buton durumunu başlangıçta güncelle
        UpdateUpgradeUI();
        CheckButtonState();
    }
    
    // Yükseltme butonu tıklandığında çağrılır
    public void AttemptBonusUpgrade()
    {
        if (gameManager == null || playerStats == null) return;
        
        // 1. Maksimum seviyeyi kontrol et
        if (currentBonusLevel >= bonusCostPerLevel.Length)
        {
            Debug.Log("🎉 Maksimum x2 Bonus seviyesine ulaşıldı!");
            return;
        }

        float currentCost = bonusCostPerLevel[currentBonusLevel];
        
        // 2. Maliyeti harcamayı dene
        if (playerStats.SpendCoins(currentCost))
        {
            // 3. Başarılı: Yeni bonus ihtimalini ata (Bir sonraki seviyenin ihtimali)
            currentBonusChance = bonusChancePerLevel[currentBonusLevel];
            
            // 4. ClickerGameManager'a yeni ihtimali bildir
            gameManager.UpdateBonusChance(currentBonusChance); 

            // 5. Yükseltme seviyesini ilerlet
            currentBonusLevel++;
            
            // 💾 SEVİYEYİ KAYDET 💾
            if (dataPersistence != null)
            {
                // Yeni seviyeyi kalıcı veriye yaz
                dataPersistence.bonusUpgradeLevel = currentBonusLevel; 
                Debug.Log($"[BonusUpgrade] Yeni Seviye Kalıcı Veriye Kaydedildi: {currentBonusLevel}");
            }
            
            Debug.Log($"⭐ Bonus Yükseltme {currentBonusLevel} başarılı. Yeni ihtimal: {currentBonusChance:P0}"); 

            // 6. UI'ı ve buton durumunu güncelle
            UpdateUpgradeUI();
            CheckButtonState();
        }
    }

    // Maliyet UI'ını günceller (Sadece sayıyı gösterir)
    private void UpdateUpgradeUI()
    {
        if (bonusCostText == null) return;

        // Maksimum seviye kontrolü
        if (currentBonusLevel >= bonusCostPerLevel.Length)
        {
            bonusCostText.text = "MAX"; 
            return;
        }

        // Bir sonraki seviye için maliyeti al
        float nextCost = bonusCostPerLevel[currentBonusLevel];
        
        // SADECE MALİYETİN KENDİSİ GÖSTERİLİYOR
        bonusCostText.text = nextCost.ToString("F2");
    }

    void Update()
    {
        CheckButtonState();
    }

    // Yükseltme Butonunun Durumunu Kontrol Et
    private void CheckButtonState()
    {
        if (bonusUpgradeButton == null || playerStats == null) return;
        
        // Maksimum seviyedeyse pasif yap
        if (currentBonusLevel >= bonusCostPerLevel.Length)
        {
            bonusUpgradeButton.interactable = false;
            return;
        }

        float nextCost = bonusCostPerLevel[currentBonusLevel];

        // Yeterli altın varsa butonu etkileştir
        bool canAfford = playerStats.currentCoins >= nextCost;
        
        if (bonusUpgradeButton.interactable != canAfford)
        {
            bonusUpgradeButton.interactable = canAfford;
        }
    }
}