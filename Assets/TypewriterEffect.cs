using UnityEngine;
using TMPro;
using System.Collections;
using System; // Action için gerekli

public class TypewriterEffect : MonoBehaviour
{
    // Hızlandırma için event. DialogueManager bu event'i çağıracak.
    public event Action OnTextFinishedTyping; 

    private TextMeshProUGUI _textMeshPro;
    private Coroutine _typeCoroutine;
    private bool _isTyping = false;

    private void Awake()
    {
        _textMeshPro = GetComponent<TextMeshProUGUI>();
        if (_textMeshPro == null)
        {
            Debug.LogError("TypewriterEffect, bir TextMeshProUGUI bileşenine bağlı olmalıdır!");
        }
    }

    /// <summary>
    /// Metnin harf harf yazılmasını başlatır.
    /// </summary>
    /// <param name="fullText">Yazılacak metin.</param>
    /// <param name="speed">Harf aralığı süresi.</param>
    public void StartTyping(string fullText, float speed)
    {
        // Önceki işlemi durdur ve temizle
        StopTyping();
        
        // Coroutine'i başlat
        _typeCoroutine = StartCoroutine(TypeTextCoroutine(fullText, speed));
    }

    /// <summary>
    /// Yazma işlemini durdurur ve metni anında tamamlar.
    /// </summary>
    public void StopTyping()
    {
        if (_isTyping && _typeCoroutine != null)
        {
            StopCoroutine(_typeCoroutine);
        }
        _isTyping = false;
    }
    
    /// <summary>
    /// Yazma işleminin devam edip etmediğini döndürür.
    /// </summary>
    public bool IsTyping()
    {
        return _isTyping;
    }

    private IEnumerator TypeTextCoroutine(string fullText, float speed)
    {
        _isTyping = true;
        _textMeshPro.text = fullText;
        _textMeshPro.maxVisibleCharacters = 0; // Başlangıçta karakter görünmesin

        for (int i = 0; i < fullText.Length; i++)
        {
            _textMeshPro.maxVisibleCharacters = i + 1;
            
            // Render'ı zorla (Game View sorununu çözmek için)
            _textMeshPro.ForceMeshUpdate(); 
            
            yield return new WaitForSeconds(speed);
        }

        // Yazma bitti
        _isTyping = false;
        
        // Metnin tamamının görünür olduğundan emin ol
        _textMeshPro.maxVisibleCharacters = int.MaxValue; 
        _textMeshPro.ForceMeshUpdate();
        
        // Diyalog yöneticisine bittiği bilgisini gönder
        OnTextFinishedTyping?.Invoke();
    }
    
    /// <summary>
    /// Yazma işlemini anında tamamlar (Tıklama ile hızlandırma).
    /// </summary>
    public void CompleteTextInstantly()
    {
        if (!_isTyping) return;

        StopTyping();

        // Metnin tamamını görünür yap
        _textMeshPro.maxVisibleCharacters = int.MaxValue;
        _textMeshPro.ForceMeshUpdate();
        
        // Yazma tamamlandığı bilgisini gönder (yeni diyaloga geçişi sağlamak için)
        OnTextFinishedTyping?.Invoke();
    }
}