using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshProUGUI için gerekli olan kütüphane

public class GiftShopButton : MonoBehaviour
{
    // === Ayarlar ===
    [Header("Hediye Ayarları")]
    [Tooltip("Bu hediyenin kalıcı olarak kaydedileceği benzersiz ID (Örn: 'BonusGift1').")]
    public string giftID = "DefaultGift"; 

    [Tooltip("Hediye satın alma maliyeti.")]
    public float giftCost = 200f;

    [Tooltip("Hediye bir kez alındıktan sonra tekrar alınabilir mi?")]
    public bool isOneTimePurchase = false;

    // === UI Bağlantıları ===
    [Header("UI Bağlantıları")]
    public Button buyGiftButton;
    // 🚨 HATA DÜZELTİLDİ: TextMeshProUGPU -> TextMeshProUGUI
    public TextMeshProUGUI costText;
    public TextMeshProUGUI statusText; 
    
    [Tooltip("Hediye satın alındığında butonu gizleyip bu görseli açar.")]
    public Image giftImage; 

    // === Yönetici Referansları ===
    private PlayerStats playerStats;
    private SceneDataPersistence dataPersistence; // Kalıcı veri yöneticisi

    void Start()
    {
        // Yöneticileri al
        playerStats = PlayerStats.Instance;
        dataPersistence = SceneDataPersistence.Instance;

        if (playerStats == null || dataPersistence == null)
        {
            Debug.LogError("[GiftShop] PlayerStats veya SceneDataPersistence örneği bulunamadı. Script devredışı.");
            enabled = false; 
            return;
        }

        // Buton event'ini bağla
        if (buyGiftButton != null)
        {
            buyGiftButton.onClick.RemoveAllListeners();
            buyGiftButton.onClick.AddListener(AttemptBuyGift);
        }
        
        // UI'ı başlangıçta ayarla
        if (costText != null)
        {
            costText.text = giftCost.ToString("F0") + " G";
        }

        // Kalıcı veriyi kontrol et ve buton durumunu ayarla
        CheckInitialState();
    }

    void Update()
    {
        // Altın miktarı sürekli değişebileceği için butonu kontrol et
        CheckButtonState();
    }
    
    /// <summary>
    /// Kalıcı veriyi yükler ve butonu başlangıç durumuna ayarlar.
    /// </summary>
    private void CheckInitialState()
    {
        // Hediye durumunu kalıcı veriden al
        bool isAlreadyPurchased = dataPersistence.receivedGifts.ContainsKey(giftID) && dataPersistence.receivedGifts[giftID];

        if (isOneTimePurchase && isAlreadyPurchased)
        {
            // Eğer daha önce alınmışsa, butonu gizle, görseli göster
            UpdateUIOnPurchase(isAlreadyPurchased: true); 
        }
        else
        {
            // Buton ve metinleri göster, görseli gizle
            if (buyGiftButton != null) buyGiftButton.gameObject.SetActive(true);
            if (costText != null) costText.gameObject.SetActive(true);
            if (statusText != null) statusText.gameObject.SetActive(false);
            if (giftImage != null) giftImage.gameObject.SetActive(false);
        }
    }

    // Butona tıklandığında çağrılan metot
    public void AttemptBuyGift()
    {
        if (playerStats == null || dataPersistence == null) return;
        
        // Kalıcı veriden satın alma kontrolü
        bool isAlreadyPurchased = dataPersistence.receivedGifts.ContainsKey(giftID) && dataPersistence.receivedGifts[giftID];
        
        if (isOneTimePurchase && isAlreadyPurchased)
        {
            Debug.LogWarning($"[GiftShop] '{giftID}' hediyesi zaten kalıcı olarak satın alındı.");
            return;
        }

        // Satın alma işlemini dene
        if (playerStats.SpendCoins(giftCost))
        {
            // Başarılı Satın Alma
            Debug.Log($"🎁 [GiftShop] Hediye başarıyla alındı! {giftCost} Altın harcandı.");
            
            // Hediye ödülünü burada verin (örneğin: PlayerStats.Instance.AddClickPower(5);)
            
            // Kalıcı Veriye Kayıt
            if (isOneTimePurchase)
            {
                dataPersistence.receivedGifts[giftID] = true; 
            }
            
            // Hediye alındığında UI'ı güncelle
            UpdateUIOnPurchase();
        }
        else
        {
            // Başarısız Satın Alma
            Debug.LogWarning($"[GiftShop] Satın alma başarısız. Yetersiz Altın! Maliyet: {giftCost}, Mevcut: {playerStats.currentCoins:F2}");
        }
    }

    // Butonun etkileşim durumunu kontrol eder (Affordability ve One-Time kontrolü)
    private void CheckButtonState()
    {
        if (buyGiftButton == null || playerStats == null) return;

        bool canAfford = playerStats.currentCoins >= giftCost;
        
        // Kalıcı veri kontrolü
        bool isAlreadyPurchased = dataPersistence != null && dataPersistence.receivedGifts.ContainsKey(giftID) && dataPersistence.receivedGifts[giftID];

        if (isOneTimePurchase && isAlreadyPurchased)
        {
            // Zaten alınmışsa, etkileşimi kapat.
            buyGiftButton.interactable = false;
        }
        else
        {
            buyGiftButton.interactable = canAfford;
        }
    }

    /// <summary>
    /// Satın alma sonrası (veya başlangıç yüklemesinde) UI güncellemeleri
    /// </summary>
    private void UpdateUIOnPurchase(bool isAlreadyPurchased = false)
    {
        if (isOneTimePurchase || isAlreadyPurchased)
        {
            // 1. Butonu, maliyet metnini tamamen gizle
            if (buyGiftButton != null)
            {
                buyGiftButton.gameObject.SetActive(false); 
            }
            if (costText != null)
            {
                costText.gameObject.SetActive(false);
            }

            // 2. Durum Metnini (ALINDI!) ve Hediye Görselini göster
            if (statusText != null)
            {
                statusText.text = "ALINDI!";
                statusText.gameObject.SetActive(true);
            }
            
            if (giftImage != null)
            {
                giftImage.gameObject.SetActive(true);
            }
            Debug.Log($"UI Güncellendi: Buton gizlendi, '{statusText?.text}' ve görsel aktif.");
        }
    }
}