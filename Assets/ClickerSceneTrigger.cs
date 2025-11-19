using UnityEngine;
using UnityEngine.SceneManagement;

public class ClickerSceneTrigger : MonoBehaviour
{
    private const string CLICKER_SCENE_NAME = "ClickerGame"; 
    private const string PLAYER_TAG = "Player";
    
    // Player'ın tetikleyici alana girip girmediğini tutan değişken
    private bool isPlayerInside = false; 

    void Update()
    {
        // 1. Oyuncu içerideyse (isPlayerInside == true)
        // 2. ve Z tuşuna basılıyorsa
        if (isPlayerInside && Input.GetKeyDown(KeyCode.Z))
        {
            AttemptSceneChange();
        }
    }

    // Oyuncu alana girdiğinde
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerInside = true;
            Debug.Log("Player tetikleyici alana girdi. Z tuşu ile geçiş yapabilir.");
        }
    }

    // Oyuncu alandan çıktığında
    private void OnTriggerExit2D(Collider2D other) // ⬅️ HATA DÜZELTİLDİ: 'other' kelimesi eklendi.
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerInside = false;
            Debug.Log("Player tetikleyici alandan çıktı.");
        }
    }
    
    // Konum, yön kaydı ve sahne geçişi mantığı
    private void AttemptSceneChange()
    {
        // SceneDataPersistence Manager'ı varsa (DDOL)
        if (SceneDataPersistence.Instance != null)
        {
            // Mevcut sahne adını kaydet
            SceneDataPersistence.Instance.previousSceneName = SceneManager.GetActiveScene().name;
            
            // Player'ı bul
            GameObject playerObject = GameObject.FindGameObjectWithTag(PLAYER_TAG);
            if (playerObject != null)
            {
                // 1. Konumu Kaydet
                SceneDataPersistence.Instance.playerReturnPosition = playerObject.transform.position; 
                
                // 2. Yönü Kaydet (Geri dönüşte ters çevirmek için)
                SpriteRenderer playerSprite = playerObject.GetComponent<SpriteRenderer>();

                if (playerSprite != null)
                {
                    // flipX = true (Sola bakıyorsa) -> Kaydedilen değer: -1f
                    // flipX = false (Sağa bakıyorsa) -> Kaydedilen değer: 1f
                    float currentScaleX = playerSprite.flipX ? -1f : 1f;
                    
                    SceneDataPersistence.Instance.playerReturnScaleX = currentScaleX;
                    Debug.Log($"[Trigger] Kaydedilen Dönüş Pozisyonu: {playerObject.transform.position}, Yön: {currentScaleX}");
                }
                else
                {
                    // SpriteRenderer yoksa varsayılan sağa bakışı kaydet
                    SceneDataPersistence.Instance.playerReturnScaleX = 1f;
                    Debug.LogWarning("Player'da SpriteRenderer bulunamadı. Yön kaydedilemedi.");
                }
            }
            else
            {
                Debug.LogError("Player objesi 'Player' tag'i ile bulunamadı.");
            }
        }
        
        // Clicker Oyun sahnesine geçiş
        if (Application.CanStreamedLevelBeLoaded(CLICKER_SCENE_NAME))
        {
            SceneManager.LoadScene(CLICKER_SCENE_NAME);
        }
        else
        {
            Debug.LogError($"[Trigger] HATA: '{CLICKER_SCENE_NAME}' sahnesi yüklenemiyor. Sahne adını kontrol edin.");
        }
    }
}