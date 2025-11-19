using UnityEngine;
using System.Collections.Generic; // Dictionary kullanmak için gerekli

public class SceneDataPersistence : MonoBehaviour
{
    // Singleton kalıbı (DDOL - sahne geçişlerinde yok olmasın)
    public static SceneDataPersistence Instance;
    
    // NOT: totalGrossGoldEarned, önceki konuşmalarımızdaki ClickerTotalScore'un karşılığıdır.
    // ClickerDialogueTrigger'ın çalışması için, o scriptteki "ClickerTotalScore"
    // ismini "totalGrossGoldEarned" olarak değiştirmeniz GEREKİR.
    [Header("Genel Kalıcı Veri")]
    public float totalGrossGoldEarned = 0f; 

    // --- SAHNE VERİLERİ ---
    
    [Header("Sahne Geçiş Verileri")]
    public string previousSceneName;
    public Vector3 playerReturnPosition;
    public float playerReturnScaleX = 1f;
    
    // --- CLICKER YÜKSELTME SEVİYELERİ ---
    
    [Header("Clicker Yükseltme Seviyeleri")]
    public int clickUpgradeLevel = 0;
    public int bonusUpgradeLevel = 0;
    public int rhythmUpgradeLevel = 0;
    
    // --- CLICKER OYUN DURUMU (Örn. Otomatik Başlatma İçin) ---
    
    [Header("Clicker Oyun Durumu")]
    public float currentScorePerClick = 1f; // Tıklama başına puan
    // Buradaki "currentTotalScore" geçici skor tutabilir, 
    // ancak kalıcı skor için "totalGrossGoldEarned" kullanılmalıdır.
    public float currentTotalScore = 0f;      
    public int upgradeLevel = 0;              // Genel yükseltme seviyesi (Kullanılıyorsa)

    // --- HEDİYE VE SATIN ALMA DURUMLARI ---
    
    [Header("Hediye/Satın Alma Durumları")]
    // Anahtar: Hediye ID'si (GiftShopButton'daki giftID), Değer: Alındı mı (true/false)
    public Dictionary<string, bool> receivedGifts = new Dictionary<string, bool>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Sahne geçişlerinde objeyi yok etme
            DontDestroyOnLoad(gameObject);
            
            // Dictionary'nin her zaman başlatıldığından emin ol
            if (receivedGifts == null)
            {
                receivedGifts = new Dictionary<string, bool>();
            }
        }
        else if (Instance != this)
        {
            // Tekil olduğundan emin ol
            Destroy(gameObject);
        }
    }
}