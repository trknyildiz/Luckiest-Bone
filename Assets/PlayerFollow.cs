using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // === Singleton Tanımı ===
    public static CameraFollow Instance; 
    // =========================

    public Transform target;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // ✅ Awake: Kalıcılığı ve Singleton'ı sağlar.
    void Awake()
    {
        // Singleton Kontrolü
        if (Instance == null)
        {
            Instance = this;
            // Kamerayı sahneler arası kalıcı yap
            DontDestroyOnLoad(gameObject); 
        }
        else if (Instance != this)
        {
            // Eğer zaten bir kamera kopyası varsa, bu yeniyi yok et.
            Destroy(gameObject);
            return;
        }
        
        // Kamera ilk kez yüklendiğinde hedefi bulmayı başlat.
        InitializeTarget();
    }
    
    // OnEnable/Start yerine bu metodu hedef bulma için kullanıyoruz.
    void InitializeTarget()
    {
         // Hedef atanmamışsa, sahnedeki "Player" etiketli objeyi bul.
         if (target == null)
         {
             GameObject player = GameObject.FindGameObjectWithTag("Player");
             if (player != null)
             {
                 target = player.transform;
                 // İlk odaklanma: Karakterin konumu henüz ayarlanmadıysa bile, en azından başlangıç konumuna gider.
                 SnapToTarget(); 
             }
             else
             {
                 Debug.LogWarning("Kamera Hatası: Sahnede 'Player' etiketi olan GameObject bulunamadı.");
             }
         }
         else
         {
             // Hedef elle atanmışsa da ilk yüklemede odaklan.
             SnapToTarget();
         }
    }

    // Sahne geçişlerinde hedef değişirse veya kaybedilirse yeniden bulmayı dener.
    public void Reinitialize()
    {
        target = null; // Mevcut hedefi sıfırla
        InitializeTarget(); // Yeni hedefi bulmayı ve odaklanmayı dene
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Yumuşak takip LateUpdate'te devam eder.
        transform.position = desiredPosition;
    }

    // YENİ METOT: Kamerayı anında hedefe ışınlar.
    // Bu, PlayerStats.cs içinden çağrılacaktır.
    public void SnapToTarget()
    {
        // Karakterin transform'u sahneye geri dönmemiş veya yok edilmişse hata vermemek için kontrol et.
        if (target != null && target.gameObject.activeInHierarchy) 
        {
            Vector3 desiredPosition = target.position + offset;
            transform.position = desiredPosition;
            Debug.Log($"Kamera anında {target.name} objesine odaklandı. Konum: {transform.position}");
        }
        else if (target == null)
        {
            // Eğer hedef kaybolduysa, yeniden bulmayı dene.
            InitializeTarget();
            if(target != null)
            {
                SnapToTarget();
            }
        }
    }
}