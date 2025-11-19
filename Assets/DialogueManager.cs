using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System; 

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public event Action OnDialogueStarted;
    public event Action OnDialogueEnded;

    [Header("UI Bağlantıları")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Button continueButton; // TALK butonu ile değiştirilecekse, bu referans kullanılmaz

    [Header("Yazma Ayarları")]
    public float typingSpeed = 0.05f;

    private Dialogue currentDialogue;
    private int currentLineIndex = 0;
    private bool isDialogueActive = false; 
    private bool isTyping = false;
    private Coroutine typingCoroutine; 
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject); 
        }
        
        InitializeUI();
    }

    private void InitializeUI()
    {
         if (dialoguePanel != null)
         {
             // Eğer continueButton kullanılacaksa, bu atama yapılır.
             if (continueButton != null)
             {
                 continueButton.onClick.RemoveAllListeners();
                 continueButton.onClick.AddListener(DisplayNextLine);
             }
             
             dialoguePanel.SetActive(false);
         }
    }
    
    public void StartDialogue(Dialogue dialogueToStart)
    {
        // 🚨 Çift Tetiklenme Kilidi
        if (isDialogueActive)
        {
            return;
        }

        isDialogueActive = true; 
        
        OnDialogueStarted?.Invoke();
        
        ClearAndForceUpdateUI();
        
        currentDialogue = dialogueToStart;
        currentLineIndex = 0;
        
        if (currentDialogue == null || currentDialogue.lines.Length == 0)
        {
            isDialogueActive = false; 
            OnDialogueEnded?.Invoke(); 
            return;
        }
        
        dialoguePanel.SetActive(true);
        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        if (!isDialogueActive || currentDialogue == null)
        {
            return;
        }
        
        // 1. Hızlandırma Kontrolü
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            isTyping = false;
            
            dialogueText.maxVisibleCharacters = int.MaxValue;
            dialogueText.ForceMeshUpdate();
            
            // Eğer butona metin güncellemesi gerekiyorsa
            if (currentLineIndex > 0 && currentLineIndex <= currentDialogue.lines.Length)
            {
                UpdateContinueButtonText(currentDialogue.lines[currentLineIndex - 1]);
            }
            return; 
        }

        // 3. Diyalog Sonu Kontrolü
        if (currentLineIndex >= currentDialogue.lines.Length)
        {
            CloseDialogue();
            return;
        }

        // 2. Yeni Satırı Görüntüleme
        ClearAndForceUpdateUI(); 

        DialogueLine line = currentDialogue.lines[currentLineIndex];

        nameText.text = line.speakerName;
        
        typingCoroutine = StartCoroutine(TypeText(line.text, line)); 
        
        currentLineIndex++;
    }

    private IEnumerator TypeText(string textToType, DialogueLine line)
    {
        isTyping = true;
        dialogueText.text = textToType;
        dialogueText.maxVisibleCharacters = 0; 
        
        UpdateContinueButtonText(null, "HIZLANDIR >");

        for (int i = 0; i < textToType.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;
            dialogueText.ForceMeshUpdate();
            
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        
        dialogueText.maxVisibleCharacters = int.MaxValue; 
        dialogueText.ForceMeshUpdate();

        UpdateContinueButtonText(line); 
    }
    
    // Bu metot, eğer DialogueManager'a atanmış bir 'continueButton' varsa çalışır
    private void UpdateContinueButtonText(DialogueLine line, string customText = null)
    {
        if (continueButton == null) return;
        TextMeshProUGUI buttonText = continueButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText == null) return;
        
        if (!string.IsNullOrEmpty(customText))
        {
            buttonText.text = customText;
            return;
        }
        
        bool isLastLine = currentLineIndex == currentDialogue.lines.Length; 
        
        if (line.endOfDialogue || isLastLine)
        {
            buttonText.text = "BİTİR";
        }
        else
        {
            buttonText.text = "DEVAM ET >"; 
        }
    }

    public void CloseDialogue()
    {
        if (!isDialogueActive) return;

        ClearAndForceUpdateUI();
        
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
        
        isDialogueActive = false;
        currentDialogue = null;
        
        OnDialogueEnded?.Invoke();
    }
    
    private void ClearAndForceUpdateUI()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null; 
            isTyping = false;
        }

        if (nameText != null) 
        {
            nameText.text = "";
            nameText.ForceMeshUpdate();
        }
        if (dialogueText != null) 
        {
            dialogueText.text = "";
            dialogueText.maxVisibleCharacters = int.MaxValue; 
        }
    }
}