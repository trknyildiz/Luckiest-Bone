using UnityEngine;
using System.Collections;

public class KickbackEffect : MonoBehaviour
{
    // ... (Değişkenler aynı) ...
    [Header("Karakter Titremesi")]
    public float characterShakeDuration = 0.15f; // Süreyi biraz artırdım
    public float characterShakeMagnitude = 0.15f; // Şiddeti biraz artırdım
    
    [Header("Kamera Titremesi")]
    public float cameraShakeDuration = 0.2f; // Süreyi biraz artırdım
    public float cameraShakeMagnitude = 0.5f; // Kameranın şiddeti genellikle daha fazla olur

    private Rigidbody2D rb;
    private Camera mainCamera;
    
    // Coroutine Referansları
    private Coroutine characterShakeCoroutine;
    private Coroutine cameraShakeCoroutine;

    private Vector3 originalCameraPos; // Kameranın başlangıç lokal pozisyonunu tutar
    private Vector3 originalCharacterPos; // Karakterin başlangıç dünya pozisyonunu tutar

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main; 
        if (mainCamera == null)
        {
            Debug.LogWarning("KickbackEffect: Sahne'de 'MainCamera' Tag'li bir kamera bulunamadı.");
        }

        // Başlangıç pozisyonlarını kaydet (Start'ta da yenilenir)
        originalCharacterPos = transform.position;
        if (mainCamera != null)
        {
            originalCameraPos = mainCamera.transform.localPosition;
        }
    }

    // TeleportVirtual1 tarafından çağrılır
    public void ApplyEffect()
    {
        // Tüm Coroutine'leri durdur
        if (characterShakeCoroutine != null) StopCoroutine(characterShakeCoroutine);
        if (cameraShakeCoroutine != null) StopCoroutine(cameraShakeCoroutine);

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; 
            rb.angularVelocity = 0f;
        }
        
        // Titreme başlangıcında güncel pozisyonu al (Hareket varsa önemli)
        originalCharacterPos = transform.position;
        if (mainCamera != null)
        {
            originalCameraPos = mainCamera.transform.localPosition;
        }

        // Karakter Titremesi
        characterShakeCoroutine = StartCoroutine(ShakeObject());
        
        // Kamera Titremesi
        if (mainCamera != null)
        {
            cameraShakeCoroutine = StartCoroutine(ShakeCamera());
        }
    }

    // Karakteri titreten KORUTİN (Şiddet Azalarak Titrer)
    private IEnumerator ShakeObject()
    {
        float elapsed = 0.0f;
        float duration = characterShakeDuration;
        Vector3 startPos = originalCharacterPos; 
        
        while (elapsed < duration)
        {
            // 1. Geçen zamana göre ilerleme yüzdesini hesapla (0'dan 1'e)
            float percentComplete = elapsed / duration;
            
            // 2. Azalan şiddeti hesapla (Başlangıç Şiddeti * (1 - Yüzde))
            // Shake, başladığında en güçlü, biterken en zayıf olur.
            float currentMagnitude = characterShakeMagnitude * (1f - percentComplete); 

            // 3. Azalan şiddeti kullanarak rastgele offset oluştur
            float x = Random.Range(-1f, 1f) * currentMagnitude;
            float y = Random.Range(-1f, 1f) * currentMagnitude;

            // 4. Pozisyonu uygula
            transform.position = startPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Titreme bittiğinde orijinal pozisyonuna dön
        transform.position = startPos; 
    }
    
    // Kamerayı titreten KORUTİN (Şiddet Azalarak Titrer)
    private IEnumerator ShakeCamera()
    {
        Vector3 startPos = originalCameraPos;
        float elapsed = 0.0f;
        float duration = cameraShakeDuration;

        while (elapsed < duration)
        {
            // 1. Geçen zamana göre ilerleme yüzdesini hesapla (0'dan 1'e)
            float percentComplete = elapsed / duration;
            
            // 2. Azalan şiddeti hesapla
            float currentMagnitude = cameraShakeMagnitude * (1f - percentComplete); 

            // 3. Azalan şiddeti kullanarak rastgele offset oluştur
            float x = Random.Range(-1f, 1f) * currentMagnitude;
            float y = Random.Range(-1f, 1f) * currentMagnitude;

            // 4. Lokal pozisyonu uygula
            mainCamera.transform.localPosition = startPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }
        // Titreme bittiğinde orijinal lokal pozisyonuna dön
        mainCamera.transform.localPosition = startPos;
    }
}