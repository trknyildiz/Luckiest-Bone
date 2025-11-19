using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPositionRestorer : MonoBehaviour
{
    void Start()
    {
        // Yükleme sırasında geri dönüş verisi varsa kontrol et
        if (SceneDataPersistence.Instance != null)
        {
            string savedSceneName = SceneDataPersistence.Instance.previousSceneName;
            string currentSceneName = SceneManager.GetActiveScene().name;

            // Eğer doğru sahneye döndüysek (Karakter bu sahnede başlamışsa)
            if (!string.IsNullOrEmpty(savedSceneName) && currentSceneName == savedSceneName)
            {
                // Konumu geri yükle
                transform.position = SceneDataPersistence.Instance.playerReturnPosition;
                
                Debug.Log($"[Geri Yükleme] Konum {transform.position}'a ayarlandı.");
                
                // Kullanılan veriyi temizle
                SceneDataPersistence.Instance.previousSceneName = null; 
            }
        }
    }
}