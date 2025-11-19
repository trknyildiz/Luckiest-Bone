using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    [Tooltip("Bu NPC için kullanılacak Diyalog Veri Dosyası.")]
    public Dialogue npcDialogueData; 

    // ✅ BU METOT, BUTONUN ON CLICK() EVENT'İ İLE DOĞRUDAN BAĞLANIR.
    public void StartInteraction() 
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("Diyalog Yöneticisi sahnede bulunamıyor.");
            return;
        }
        
        if (npcDialogueData != null)
        {
            // Diyalog Manager'ı çağır ve diyalog verisini gönder
            DialogueManager.Instance.StartDialogue(npcDialogueData);
        }
        else
        {
            Debug.LogError($"NPC: {gameObject.name} için Diyalog verisi atanmamış.");
        }
    }
}