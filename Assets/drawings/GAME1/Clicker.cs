using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ClickerGameManager : MonoBehaviour
{
    // === Singleton Prensibi ===
    public static ClickerGameManager Instance;

    // 🏆 YENİ: Maksimum Kazanım Sabiti (2000 Altın)
    [Header("Kazanç Limitleri")]
    [Tooltip("Clicker oyunundan bugüne kadar kazanılabilen maksimum brüt altın miktarı.")]
    public const float MAX_GROSS_GOLD = 2200f; // Sabit değer 2000 olarak ayarlandı

    // === AYARLAR ===
    [Header("Oyun Ayarları")]
    [Tooltip("Tıklamalar arasındaki minimum bekleme süresi.")]
    public float clickCooldown = 0.1f;
    
    [Tooltip("Kalıcı veride (persistence) kayıtlı bir değer yoksa kullanılacak başlangıç tıklama başına altın miktarı.")]
    public float initialGoldPerClick = 0.5f; 
    
    [Header("Kazanım Takibi")]
    // totalGrossGoldEarned artık SceneDataPersistence'da saklanıyor.
    
    [Header("Ritim Kontrol Ayarları")]
    public float rhythmClickInterval = 2.0f; 
    public float cueDisplayDuration = 1.0f; 
    public float rhythmTolerance = 0.1f; 
    
    [Header("Ritim Görsel İpucu")]
    public GameObject rhythmCueObject;
    
    // === UI BAĞLANTILARI ===
    public GameObject clickerPanel;
    public Button clickButton;
    public Button exitButton; 
    public TextMeshProUGUI timerText;

    [Tooltip("Clicker'dan bugüne kadar kazanılan BRÜT altın miktarının yazılacağı Text bileşeni.")]
    public TextMeshProUGUI grossGoldText; 

    // === Özel Değişkenler ===
    private float lastClickTime;
    private bool isGameActive = false;
    
    // 🔗 KALICI VERİ REFERANSLARI
    private PlayerStats playerStatsInstance; 
    [HideInInspector] public SceneDataPersistence dataPersistence; // DDOL nesnesi
    
    private float currentBonusChance = 0f; 
    private float currentRhythmPercentage = 0f;
    private bool isRhythmActive = false; 
    private Coroutine rhythmCueCoroutine;
    private bool isRhythmBonusConsumed = false; 
    
    // --------------------------------------------------------------------------------

    private void Awake()
    {
        // Singleton ve Referans atamaları
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        playerStatsInstance = PlayerStats.Instance;
        dataPersistence = SceneDataPersistence.Instance;
        
        if (playerStatsInstance == null || dataPersistence == null)
        {
           Debug.LogError("[DEBUG] PlayerStats veya SceneDataPersistence referansı bulunamadı!");
        }
    }

    void Start()
    {
        SetupButtons();
        
        // 1. Başlangıç tıklama değerini ayarla
        if (dataPersistence != null && dataPersistence.currentScorePerClick < 0.01f)
        {
            dataPersistence.currentScorePerClick = initialGoldPerClick;
        }
        
        StartGame(); 
        
        if (rhythmCueObject != null) rhythmCueObject.SetActive(false);
        
        // Başlangıçta kalıcı veriden BRÜT altını çek ve Text'i güncelle
        if (dataPersistence != null && grossGoldText != null)
        {
            // 🚨 ÖNCE LİMİT KONTROLÜ YAP: Eğer limit Start'ta aşılmışsa butonu kapat.
            CheckMaxGoldCap();
            
            // UI'ı güncelle
            if (dataPersistence.totalGrossGoldEarned >= MAX_GROSS_GOLD)
            {
                 grossGoldText.text = $"MAX ({MAX_GROSS_GOLD:F0})";
            }
            else
            {
                grossGoldText.text = dataPersistence.totalGrossGoldEarned.ToString("F2");
            }
        }
        
        float currentClickValue = (dataPersistence != null) ? dataPersistence.currentScorePerClick : initialGoldPerClick;
        Debug.Log($"Clicker Oyunu Başladı. Tıklama Başına Altın (Kalıcı): {currentClickValue:F2}");
        Debug.Log($"💰 [Manager] Başlangıç Toplam BRÜT Altın (Kalıcı Veriden): {(dataPersistence != null ? dataPersistence.totalGrossGoldEarned : 0f):F2}");
        
        Debug.Log($"[Manager] Başlangıç Ayarları: Aralık={rhythmClickInterval:F2}s, Görünme Süresi={cueDisplayDuration:F2}s. Ritim şu an PASİF.");
    }
    
    // --------------------------------------------------------------------------------
    // Tıklama butonu için Event metodu
    // --------------------------------------------------------------------------------
    public void OnClicked() 
    {
        if (playerStatsInstance == null || dataPersistence == null) return;
        
        // Buton kapalıysa tıklama işlemini yapma
        if (!clickButton.interactable)
        {
             Debug.LogWarning("[CAP] Maksimum brüt altın limitine ulaşıldı. Tıklama engellendi.");
             return;
        }

        if (!isGameActive || Time.time < lastClickTime + clickCooldown) return;
        
        lastClickTime = Time.time;

        float baseGoldPerClick = dataPersistence.currentScorePerClick; 
        float goldEarned = baseGoldPerClick;
        bool isBonus = false;
        bool isRhythmHit = false;

        // Bonus ve Ritim hesaplamaları
        if (currentBonusChance > 0f && Random.value < currentBonusChance)
        {
            goldEarned *= 2f;
            isBonus = true;
        }
        // ... Ritim Bonusu Kontrolü (Aynı kaldı) ...
        if (isRhythmActive && !isRhythmBonusConsumed) 
        {
            if (rhythmCueObject != null && rhythmCueObject.activeSelf) 
            {
                float rhythmBonus = baseGoldPerClick * currentRhythmPercentage; 
                goldEarned += rhythmBonus;
                isRhythmHit = true;
                
                rhythmCueObject.SetActive(false); 
                isRhythmBonusConsumed = true; 
                Debug.Log($"[Manager:RHYTHM_HIT] RİTİM BAŞARILI! Bonus: {rhythmBonus:F2} Altın. Bonus Tüketildi.");
            }
        }

        // 🏆 YENİ KOD: Maksimum Kazanım (2000 Gold) Kontrolü ve Kısıtlama
        float currentGrossGold = dataPersistence.totalGrossGoldEarned;
        
        if (currentGrossGold + goldEarned > MAX_GROSS_GOLD)
        {
            // Limiti aşan kısmı kes
            goldEarned = MAX_GROSS_GOLD - currentGrossGold;
            
            if (goldEarned <= 0.001f) // Zaten limit aşıldıysa veya tam sınırdaysa
            {
                 goldEarned = 0f;
                 Debug.LogWarning("[CAP] Maksimum brüt altın limitine ulaşıldı (2000). Kazanç 0 olarak ayarlandı.");
            }
            else
            {
                 Debug.LogWarning($"[CAP] Limit Aşıldı! Eklenen Altın Kısıldı: Yeni Kazanım Sadece {goldEarned:F2} Altın.");
            }
        }
        
        // Altın ekle (Net altın)
        if (goldEarned > 0f)
        {
            playerStatsInstance.AddCoins(goldEarned);
            
            // Kalıcı veriyi artır (Brüt Altın)
            dataPersistence.totalGrossGoldEarned += goldEarned;
        }

        // Tıklamadan sonra limit kontrolünü yap ve butonu kapat (eğer 2000'e ulaşıldıysa)
        CheckMaxGoldCap();
        
        // Text bileşenini güncelle
        if (grossGoldText != null)
        {
            if (dataPersistence.totalGrossGoldEarned >= MAX_GROSS_GOLD)
            {
                 grossGoldText.text = $"MAX ({MAX_GROSS_GOLD:F0})";
            }
            else
            {
                grossGoldText.text = dataPersistence.totalGrossGoldEarned.ToString("F2");
            }
        }
        
        // DEBUG mesajı 
        string logMessage = "💰 [DEBUG] Tıklandı. ";
        if (isBonus) logMessage += "(x2 BONUS!) ";
        if (isRhythmHit) logMessage += $"(RİTİM +{currentRhythmPercentage:P0}!) ";
        logMessage += $"Eklendi: {goldEarned:F2}. Toplam Kazanılan Altın (HARCAMA HARİÇ/KALICI): {dataPersistence.totalGrossGoldEarned:F2}";
        Debug.Log(logMessage);
    }
    
    // --------------------------------------------------------------------------------
    // YENİ METOT: Maksimum Altın Sınırı Kontrolü
    // --------------------------------------------------------------------------------

    private void CheckMaxGoldCap()
    {
        if (dataPersistence == null || clickButton == null) return;

        if (dataPersistence.totalGrossGoldEarned >= MAX_GROSS_GOLD)
        {
            clickButton.interactable = false;
            if (grossGoldText != null)
            {
                 grossGoldText.text = $"MAX ({MAX_GROSS_GOLD:F0})";
            }
            Debug.Log($"🛑 [CAP] {MAX_GROSS_GOLD} Altın sınırına ulaşıldığı için Clicker Butonu kapatıldı.");
        }
        else if (!clickButton.interactable)
        {
            // Limit aşılmamışsa ve buton kapalıysa (eğer harcama mekaniği brüt skoru düşürmüyorsa, bu kısım genellikle gereksizdir)
            clickButton.interactable = true; 
        }
    }


    // --------------------------------------------------------------------------------
    // ⬆️ YÜKSELTME METOTLARI
    // --------------------------------------------------------------------------------
    
    public void UpdateBaseClickValue(float amountToAdd)
    {
        if (dataPersistence != null)
        {
            // Temel tıklama değerini doğrudan kalıcı veride artır
            dataPersistence.currentScorePerClick += amountToAdd;
            
            Debug.Log($"⬆️ [Manager:UPGRADE] Temel Tıklama Gücü Güncellendi. Yeni Değer (Kalıcı): {dataPersistence.currentScorePerClick:F2}");
        }
        else
        {
            Debug.LogError("SceneDataPersistence bulunamadığı için tıklama gücü güncellenemedi.");
        }
    }

    public void UpdateBonusChance(float newChance)
    {
        currentBonusChance = newChance;
        Debug.Log($"[Manager] x2 Bonus İhtimali güncellendi: {newChance:P0}"); 
    }
    
    public void UpdateRhythmBonus(float newPercentage, bool isActive)
    {
        currentRhythmPercentage = newPercentage;
        isRhythmActive = isActive;
        
        Debug.Log($"[Manager] Ritim Bonusu Güncellendi: Aktif={isActive}. Yüzde={newPercentage:P0}.");

        if (isRhythmActive)
        {
            if (rhythmCueCoroutine != null) StopCoroutine(rhythmCueCoroutine);
            if (cueDisplayDuration >= rhythmClickInterval)
            {
                Debug.LogError("[RHYTHM HATA] Görsel kalma süresi (cueDisplayDuration) tempo aralığından (rhythmClickInterval) kısa OLMALIDIR.");
                rhythmClickInterval = cueDisplayDuration + 0.1f; 
            }

            Debug.Log($"[Manager] Ritim Coroutine Başlatılıyor. Görsel aralığı: {rhythmClickInterval:F2}s. Görünme süresi: {cueDisplayDuration:F2}s.");
            rhythmCueCoroutine = StartCoroutine(StartRhythmCue());
        }
        else
        {
            if (rhythmCueCoroutine != null) StopCoroutine(rhythmCueCoroutine);
            if (rhythmCueObject != null) rhythmCueObject.SetActive(false);
            Debug.Log($"[Manager] Ritim Coroutine Durduruldu.");
        }
    }
    
    public void UpdateRhythmBonusInterval(float newInterval)
    {
        rhythmClickInterval = newInterval;
        Debug.Log($"[Manager] YENİ Görsel Aralığı güncellendi: {rhythmClickInterval:F2}s");
        
        if (isRhythmActive)
        {
            UpdateRhythmBonus(currentRhythmPercentage, true);
        }
    }
    
    // --------------------------------------------------------------------------------
    // DİĞER METOTLAR
    // --------------------------------------------------------------------------------

    private void SetupButtons()
    {
        if (clickButton != null)
        {
            clickButton.onClick.RemoveAllListeners();
            clickButton.onClick.AddListener(OnClicked); 
        }
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(ExitMiniGameAndReturn);
        }
        if (clickerPanel != null)
        {
            clickerPanel.SetActive(true); 
        }
    }

    public void StartGame()
    {
        if (isGameActive) return;
        isGameActive = true;
        Debug.Log("✅ [DEBUG] Mini Oyun BAŞLATILDI. Oyun süresiz.");
    }

    public void EndGame()
    {
        if (!isGameActive) return;
        
        isGameActive = false;
        
        if (rhythmCueCoroutine != null) StopCoroutine(rhythmCueCoroutine);
        if (rhythmCueObject != null) rhythmCueObject.SetActive(false);
        
        Debug.Log("🛑 [DEBUG] Mini Oyun SONLANDIRILDI.");
    }

    private IEnumerator StartRhythmCue()
    {
        if (rhythmCueObject == null)
        {
            Debug.LogError("RhythmCueObject atanmamış! Lütfen Inspector'da atayın.");
            yield break;
        }
        
        while (isRhythmActive)
        {
            isRhythmBonusConsumed = false;
            
            float cueWaitDuration = rhythmClickInterval - cueDisplayDuration;
            if (cueWaitDuration < 0) cueWaitDuration = 0;

            yield return new WaitForSeconds(cueWaitDuration);
            
            rhythmCueObject.SetActive(true);
            Debug.Log($"[Manager:CUE_START] Görsel aktif. {cueDisplayDuration:F2}s içinde tıkla!");

            yield return new WaitForSeconds(cueDisplayDuration);

            if (rhythmCueObject.activeSelf) 
            {
                rhythmCueObject.SetActive(false);
                Debug.Log("[Manager:CUE_END] Görsel pasifleşti. Tıklama penceresi kapandı.");
            }
            
            yield return null; 
        }
        
        if (rhythmCueObject != null) rhythmCueObject.SetActive(false);
        
        yield break; 
    }

    public void ExitMiniGameAndReturn()
    {
        EndGame(); 
        
        string targetScene = "Main"; 
        
        if (Application.CanStreamedLevelBeLoaded(targetScene))
        {
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            Debug.LogError($"❌ [DEBUG] HATA: Geri dönüş sahnesi yüklenemiyor: '{targetScene}'. Sahne adını kontrol edin.");
        }
    }
}