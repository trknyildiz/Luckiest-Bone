using UnityEngine;

public class DoubleMovementShop : MonoBehaviour
{
    [Header("Satın Alma Ayarları")]
    public float cost = 5.0f;  
    public GameObject purchaseEffectPrefab; 

    private bool isPurchased = false;
    // PersistentObject referansı
    private PersistentObject persistentObject;

    private void Awake()
    {
        // PersistentObject referansını al ve kontrol et
        persistentObject = GetComponent<PersistentObject>();
        if (persistentObject == null)
        {
            Debug.LogError("DoubleMovementShop: Objenin kalıcı olması için PersistentObject script'i eksik!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Oyuncu kontrolü
        if (!other.CompareTag("Player")) return;

        // 2. Yalnızca bir kez satın alınabilir
        if (isPurchased) return;

        // 3. Gerekli bileşenleri al
        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        TeleportVirtual1 teleportScript = other.GetComponent<TeleportVirtual1>();

        // 4. Oyuncu ve yetenek kontrolü
        if (playerStats != null && teleportScript != null)
        {
            // Satın alma işlemini dene
            if (playerStats.SpendCoins(cost))
            {
                // Satın alma başarılı!
                
                // 5. Yeteneği aktif et
                // Bu metot, TeleportVirtual1.cs içindeki isDoubleMovementUnlocked = true; satırını çalıştırır.
                teleportScript.UnlockDoubleMovement(); 
                isPurchased = true;

                // 6. Görsel/işitsel geri bildirim ve Objenin kaldırılması
                Debug.Log("Çift Hareket Yeteneği Başarıyla Satın Alındı!");
                
                if (purchaseEffectPrefab != null)
                {
                    Instantiate(purchaseEffectPrefab, transform.position, Quaternion.identity);
                }

                // KRİTİK: Objeyi kalıcı olarak yok et
                if (persistentObject != null)
                {
                    // Satın alma bilgisini kaydeder ve objeyi sahneden kaldırır.
                    persistentObject.CollectAndRecordDestruction(); 
                }
                else
                {
                    Destroy(gameObject); 
                }
            }
            // ELSE kısmı: Yeterli para yoksa, SpendCoins metodu mesajı zaten yazdıracaktır.
        }
    }
}