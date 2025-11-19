using UnityEngine;
using TMPro;

public class MainSceneGrossGoldDisplay : MonoBehaviour
{
    // === UI Bağlantısı ===
    [Tooltip("Brüt altın miktarının yazılacağı Text bileşeni.")]
    public TextMeshProUGUI grossGoldText;

    // === Kalıcı Veri Referansı ===
    private SceneDataPersistence dataPersistence;

    void Start()
    {
        // SceneDataPersistence örneğini bul
        dataPersistence = SceneDataPersistence.Instance;
        
        if (dataPersistence == null)
        {
            Debug.LogError("[MainScene] SceneDataPersistence bulunamadı. Brüt altın gösterilemiyor.");
            return;
        }

        if (grossGoldText == null)
        {
            Debug.LogError("[MainScene] TextMeshProUGUI atanmamış.");
            return;
        }

        // Oyuna ilk girildiğinde hemen güncel değeri göster
        UpdateDisplay();
    }

    void Update()
    {
        // ⚠️ Alternatif olarak, değeri sürekli kontrol edip güncelleyebiliriz (Her karede kontrol eder, hafiftir)
        // Eğer Main Scene'de bu değerin değiştiği varsayılmıyorsa Update yerine sadece Start yeterlidir.
        // Ancak emin olmak için Update'te tutmak daha güvenlidir.
        UpdateDisplay();
    }
    
    // Text'i kalıcı veriden okunan değerle günceller.
    public void UpdateDisplay()
    {
        if (dataPersistence != null && grossGoldText != null)
        {
            // Kalıcı veriden okunan brüt altın değerini göster
            grossGoldText.text = dataPersistence.totalGrossGoldEarned.ToString("F2");
        }
    }
}