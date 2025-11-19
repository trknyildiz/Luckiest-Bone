using UnityEngine;
using UnityEngine.SceneManagement; 
using System; 

[ExecuteInEditMode] 
public class PersistentObject : MonoBehaviour
{
    [HideInInspector] public string objectID;

    private void Awake()
    {
        // ... (ID oluşturma mantığı aynı) ...
        if (Application.isEditor && !Application.isPlaying)
        {
            if (string.IsNullOrEmpty(objectID))
            {
                objectID = System.Guid.NewGuid().ToString(); 
            }
        }
    }

    // ----------------------------------------------------------------------
    // ✅ YENİ METOT: Obje toplandığında veya yok edildiğinde çağrılır
    // ----------------------------------------------------------------------
    public void CollectAndRecordDestruction()
    {
        if (Application.isPlaying && PersistentDataManager.Instance != null)
        {
            // Bu objenin ID'sini kalıcı olarak yok edilmiş olarak kaydet.
            PersistentDataManager.Instance.MarkAsDestroyed(objectID);
            Debug.Log($"[Persistence] Obje toplandı ve kaybolması kaydedildi: {objectID}");
        }

        // Objeyi fiziksel olarak sahneden kaldır.
        Destroy(gameObject);
    }
}