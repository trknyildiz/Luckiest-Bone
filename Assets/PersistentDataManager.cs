using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;

public class PersistentDataManager : MonoBehaviour
{
    public static PersistentDataManager Instance;

    // Yok edilen objelerin ID'lerini tutan set
    private HashSet<string> destroyedObjects = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Obje yok edildiğinde çağrılır
    public void MarkAsDestroyed(string id)
    {
        if (!destroyedObjects.Contains(id))
        {
            destroyedObjects.Add(id);
            Debug.Log($"[Persistence] Obje yok edildi olarak işaretlendi: {id}");
        }
    }

    // Sahne yüklendiğinde çalışır
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyDestructionState();
    }

    // Yok edilen objeleri sahnede arar ve devre dışı bırakır.
    public void ApplyDestructionState()
    {
        // ❌ ESKİ: PersistentObject[] persistentObjects = FindObjectsOfType<PersistentObject>();
        // ✅ YENİ: FindObjectsByType kullanılarak uyarı giderildi.
        // FindObjectsSortMode.None, performansı en yüksek tutar.
        PersistentObject[] persistentObjects = FindObjectsByType<PersistentObject>(FindObjectsSortMode.None);

        int count = 0;
        foreach (var pObject in persistentObjects)
        {
            // Eğer objenin ID'si yok edilenler listesindeyse
            if (destroyedObjects.Contains(pObject.objectID))
            {
                // Objenin kendisini (GameObject) devre dışı bırak
                pObject.gameObject.SetActive(false);
                count++;
            }
        }

        if (count > 0)
        {
             Debug.Log($"[Persistence] Sahne yüklendi. Yok edilen {count} obje devre dışı bırakıldı.");
        }
        else
        {
             Debug.Log("[Persistence] Sahne yüklendi. Yok edilmiş obje bulunamadı.");
        }
    }
}