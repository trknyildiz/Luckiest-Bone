using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClickerDialogueTrigger : MonoBehaviour
{
    // Serileştirilebilir (Inspector'da görünebilir) yapı
    [System.Serializable]
    public struct DialogueEntry
    {
        [Tooltip("Diyalogun tetikleneceği minimum skor (dahil).")]
        public float minScore;
        [Tooltip("Diyalogun tetikleneceği maksimum skor (dahil).")]
        public float maxScore; // 👈 Max Score eklendi
        [Tooltip("Diyalog metni.")]
        [TextArea(3, 5)]
        public string dialogueText;
    }

    // --- Inspector Alanları ---
    
    [Header("Oyun Kontrolleri")]
    [Tooltip("Diyalog sırasında devre dışı bırakılacak ana UI kök objesi.")]
    public GameObject GameControlsRoot; 
    
    [Header("Diyalog Tetikleyici")]
    [Tooltip("Diyaloğu başlatan ve ilerleten butonu buraya atayın.")]
    public Button TalkButton; 
    
    [Header("Diyalog İçerikleri")]
    [Tooltip("Skor aralıklarını ve ilgili diyalogları tutar. (Sıralama bu metotta önemli değildir.)")]
    public DialogueEntry[] dialogueEntries;

    // --- Özel Değişkenler ---
    
    private bool isDialogueActive = false;
    
    // --- Başlangıç ve Abonelik ---

    private void Start()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager.Instance bulunamadı.");
            return;
        }

        DialogueManager.Instance.OnDialogueStarted += OnDialogueStart;
        DialogueManager.Instance.OnDialogueEnded += OnDialogueEnd;
        
        if (TalkButton != null)
        {
            TalkButton.onClick.RemoveAllListeners();
            TalkButton.onClick.AddListener(HandleTalkClick);
        }
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStarted -= OnDialogueStart;
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnd;
        }
        
        if (TalkButton != null)
        {
            TalkButton.onClick.RemoveListener(HandleTalkClick);
        }
    }
    
    // --- Event Handlers (UI ve Kontrol) ---
    
    private void OnDialogueStart()
    {
        isDialogueActive = true;
        
        if (GameControlsRoot != null) GameControlsRoot.SetActive(false); 
        
        TextMeshProUGUI buttonText = TalkButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null) 
        {
            buttonText.text = "DEVAM ET >";
        }
    }

    private void OnDialogueEnd()
    {
        isDialogueActive = false;
        
        if (GameControlsRoot != null) GameControlsRoot.SetActive(true); 
        
        TextMeshProUGUI buttonText = TalkButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null) 
        {
            buttonText.text = "TALK";
        }
    }
    
    // --- TALK Butonunun Yeni Çift Görevli Metodu ---

    public void HandleTalkClick()
    {
        if (DialogueManager.Instance == null) return;
        
        if (isDialogueActive)
        {
            // GÖREV 2: Diyalog aktifse, satırı ilerlet (Continue Button görevi)
            DialogueManager.Instance.DisplayNextLine();
        }
        else
        {
            // GÖREV 1: Diyalog aktif değilse, diyaloğu başlat
            StartNewDialogueFlow();
        }
    }
    
    private void StartNewDialogueFlow()
    {
        if (SceneDataPersistence.Instance == null)
        {
            Debug.LogError("SceneDataPersistence bulunamadı.");
            return;
        }

        float grossGold = SceneDataPersistence.Instance.totalGrossGoldEarned;
        string messageText = GetDialogueTextByScore(grossGold);

        Dialogue clickerDialogue = CreateSingleLineDialogue("Clicker Karakteri", messageText);
        DialogueManager.Instance.StartDialogue(clickerDialogue);
    }

    /// <summary>
    /// Toplam skora göre karakter mesajını döndürür (minScore ve maxScore kontrolü).
    /// </summary>
    private string GetDialogueTextByScore(float grossGold)
    {
        string defaultMessage = "Şu an konuşmak için doğru zaman değil gibi görünüyor.";

        if (dialogueEntries == null || dialogueEntries.Length == 0)
        {
            return defaultMessage;
        }

        foreach (var entry in dialogueEntries)
        {
            // Skorun [minScore, maxScore] aralığına tam olarak düşüp düşmediğini kontrol et
            if (grossGold >= entry.minScore && grossGold <= entry.maxScore)
            {
                return entry.dialogueText; // Eşleşme bulundu, diyalog metnini döndür
            }
        }

        return defaultMessage;
    }
    
    // Tek bir metin satırından oluşan bir Dialogue nesnesi oluşturan yardımcı metot
    private Dialogue CreateSingleLineDialogue(string speaker, string text)
    {
        // Dialogue, ScriptableObject olduğu için CreateInstance kullanılır.
        Dialogue clickerDialogue = ScriptableObject.CreateInstance<Dialogue>(); 
        
        // DialogueLine, ScriptableObject değil, new ile oluşturulur.
        DialogueLine line = new DialogueLine
        {
            speakerName = speaker,
            text = text,
            endOfDialogue = true 
        };

        clickerDialogue.lines = new DialogueLine[] { line };

        return clickerDialogue;
    }
}