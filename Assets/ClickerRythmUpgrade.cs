using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RhythmUpgrade : MonoBehaviour
{
    // === Upgrade Ayarları ===
    [Header("Upgrade: Ritim Bonusu Kontrolü")]
    [Tooltip("Mevcut Ritim Bonusu Seviyesi (0'dan başlar).")]
    public int currentRhythmLevel = 0; 
    
    [Header("Sabit Ritim Zamanlaması")]
    [Tooltip("Ritim görselinin ne sıklıkla ortaya çıkacağı (Tempo Aralığı).")]
    public float fixedRhythmInterval = 2.0f;
    
    [Tooltip("Görselin ekranda kalma süresi (Bonus Tıklama Penceresi).")]
    public float fixedCueDisplayDuration = 1.0f;
    
    [Header("Seviye Başına Maliyet & Kazanç")]
    [Tooltip("Ritim Bonusu için ödenmesi gereken ALTIN maliyeti.")]
    public float[] rhythmCostPerLevel = { 20f, 40f, 80f }; 
    
    [Tooltip("Her seviye için ekstra kazanılacak yüzdelik oran (Örn: 0.1 = %10).")]
    public float[] bonusPercentagePerLevel = { 0.10f, 0.20f, 0.30f }; 
    
    [HideInInspector]
    public float currentBonusPercentage = 0f; 

    [Header("UI Bağlantıları")]
    public Button rhythmUpgradeButton;
    public TextMeshProUGUI rhythmCostText;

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
        
        if (gameManager == null) Debug.LogError("[RhythmUpgrade] ClickerGameManager bulunamadı!");
        if (playerStats == null) Debug.LogError("[RhythmUpgrade] PlayerStats bulunamadı!");
        
        // 🚨 SEVİYEYİ YÜKLE 🚨
        if (dataPersistence != null)
        {
            // Kalıcı verideki seviyeyi çek
            currentRhythmLevel = dataPersistence.rhythmUpgradeLevel;
            Debug.Log($"[RhythmUpgrade] Yüklenen Seviye: {currentRhythmLevel}");
        }

        // Buton event'ini bağla
        if (rhythmUpgradeButton != null)
        {
            rhythmUpgradeButton.onClick.RemoveAllListeners();
            rhythmUpgradeButton.onClick.AddListener(AttemptRhythmUpgrade);
        }
        
        // UI ve buton durumunu başlangıçta güncelle
        UpdateUpgradeUI();
        CheckButtonState();
        
        // ✅ KRİTİK BAŞLANGIÇ AYARI (Yüklenen seviyeye göre ayarla)
        if (gameManager != null)
        {
            // 1. Ritim aralığını ve görünme süresini Manager'a bir defa, doğrudan bildir
            gameManager.rhythmClickInterval = fixedRhythmInterval;
            gameManager.cueDisplayDuration = fixedCueDisplayDuration;
            
            // 2. Başlangıç Yüzdesi ve Aktiflik Durumu
            bool isRhythmActiveInitially = currentRhythmLevel > 0;
            float initialPercentage = 0f;
            
            // Seviye 1 veya daha fazlasıysa başlangıç yüzdesini ayarla
            if (isRhythmActiveInitially && currentRhythmLevel <= bonusPercentagePerLevel.Length)
            {
                // currentRhythmLevel - 1, sahip olunan son yükseltmenin kazancını temsil eder.
                initialPercentage = bonusPercentagePerLevel[currentRhythmLevel - 1]; 
            }
            
            currentBonusPercentage = initialPercentage; 

            // 3. Manager'a Ritim durumunu gönder.
            gameManager.UpdateRhythmBonus(initialPercentage, isRhythmActiveInitially);
            
            Debug.Log($"[RhythmUpgrade] Başlangıç Ayarı: Seviye {currentRhythmLevel}. Ritim Aktif: {isRhythmActiveInitially}. Sabit Aralık: {fixedRhythmInterval:F2}s");
        }
    }
    
    // Yükseltme butonu tıklandığında çağrılır
    public void AttemptRhythmUpgrade()
    {
        if (gameManager == null || playerStats == null) return;
        
        // 1. Maksimum seviyeyi kontrol et 
        int maxLevel = rhythmCostPerLevel.Length;
        
        if (currentRhythmLevel >= maxLevel)
        {
            Debug.Log("🎉 [RhythmUpgrade] Maksimum seviyeye ulaşıldı!");
            return;
        }

        float currentCost = rhythmCostPerLevel[currentRhythmLevel];
        
        // 2. Maliyeti harcamayı dene
        if (playerStats.SpendCoins(currentCost))
        {
            // 3. Başarılı: Yeni bonus yüzdesini al
            float nextPercentage = bonusPercentagePerLevel[currentRhythmLevel];
            
            // 4. ClickerGameManager'a yeni değerleri bildir
            currentBonusPercentage = nextPercentage;
            
            // RİTİMİ AKTİF ET ve Yüzdeyi güncelle
            gameManager.UpdateRhythmBonus(currentBonusPercentage, true); 

            // 5. Yükseltme seviyesini ilerlet
            currentRhythmLevel++;
            
            // 💾 SEVİYEYİ KAYDET 💾
            if (dataPersistence != null)
            {
                // Yeni seviyeyi kalıcı veriye yaz
                dataPersistence.rhythmUpgradeLevel = currentRhythmLevel; 
                Debug.Log($"[RhythmUpgrade] Yeni Seviye Kalıcı Veriye Kaydedildi: {currentRhythmLevel}");
            }
            
            Debug.Log($"🎶 [RhythmUpgrade] YÜKSELTME BAŞARILI. Seviye {currentRhythmLevel}. Yeni Kazanç: {currentBonusPercentage:P0}");

            // 6. UI'ı ve buton durumunu güncelle
            UpdateUpgradeUI();
            CheckButtonState(); 
        }
        else
        {
            Debug.LogWarning($"[RhythmUpgrade] Yükseltme Başarısız. Yetersiz Altın! Maliyet: {currentCost:F2}. Mevcut Altın: {playerStats.currentCoins:F2}");
        }
    }

    // Maliyet UI'ını günceller
    private void UpdateUpgradeUI()
    {
        if (rhythmCostText == null) return;

        if (currentRhythmLevel >= rhythmCostPerLevel.Length)
        {
            rhythmCostText.text = "MAX"; 
            return;
        }

        float nextCost = rhythmCostPerLevel[currentRhythmLevel];
        rhythmCostText.text = nextCost.ToString("F2");
    }

    void Update()
    {
        CheckButtonState();
    }

    // Yükseltme Butonunun Durumunu Kontrol Et
    private void CheckButtonState()
    {
        if (rhythmUpgradeButton == null || playerStats == null) return;
        
        if (currentRhythmLevel >= rhythmCostPerLevel.Length)
        {
            rhythmUpgradeButton.interactable = false;
            return;
        }

        float nextCost = rhythmCostPerLevel[currentRhythmLevel];
        bool canAfford = playerStats.currentCoins >= nextCost;
        
        // Buton durumunu ayarla
        rhythmUpgradeButton.interactable = canAfford;
    }
}