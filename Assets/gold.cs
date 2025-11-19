using UnityEngine;

// Bu script'i toplamak istediğiniz Coin veya Altın objesine ekleyin.
// Objenin kalıcı olması için (sahne değişiminde geri gelmemesi için) PersistentObject.cs de eklenmelidir.
public class GoldPickup : MonoBehaviour
{
    [Tooltip("Bu altının kaç para ekleyeceğini belirler.")]
    public float coinValue = 1.0f;

    // Objenin kalıcı durumunu yönetmek için PersistentObject referansı
    private PersistentObject persistentObject;

    private void Awake()
    {
        // PersistentObject script'ini al. Obje toplanınca kaydı tutmak için gerekli.
        persistentObject = GetComponent<PersistentObject>();

        if (persistentObject == null)
        {
            Debug.LogError($"GoldPickup: PersistentObject script'i {gameObject.name} üzerinde bulunamadı! Toplanan altınlar sahne değişiminde geri gelecektir.");
        }
    }

    // OnTriggerEnter2D kullanmak için, Altın objesinin Collider2D'si "Is Trigger" işaretli olmalıdır.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Temas eden objenin "Player" etiketi olup olmadığını kontrol et
        if (other.CompareTag("Player"))
        {
            // 1. Altını oyuncu istatistiklerine ekle
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.AddCoins(coinValue);
                Debug.Log($"💰 Altın alındı! Değer: {coinValue}. Mevcut Toplam: {PlayerStats.Instance.currentCoins}");
            }
            else
            {
                Debug.LogWarning("PlayerStats Instance'ı sahnede bulunamadı. Altın eklenemedi.");
            }

            // 2. Altın objesinin toplanma kaydını tut ve objeyi yok et.
            if (persistentObject != null)
            {
                // Kalıcılık sistemine toplanma bilgisini kaydeder ve sonra objeyi yok eder.
                persistentObject.CollectAndRecordDestruction(); 
            }
            else
            {
                // PersistentObject yoksa, sadece objeyi yok et. (Ama bu durumda kalıcı olmaz.)
                Destroy(gameObject); 
            }
        }
    }
}