using UnityEngine;

// Diyalogdaki her bir konuşma satırı
[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    [TextArea(3, 10)] // Inspector'da büyük metin kutusu sağlar
    public string text;
    public bool endOfDialogue = false; // Bu satırdan sonra diyalog bitmeli mi?
}

// Yeni Diyalog Varlığı oluşturmamızı sağlayan ana veri sınıfı
[CreateAssetMenu(fileName = "NewDialogue", menuName = "Custom/Dialogue Data")]
public class Dialogue : ScriptableObject
{
    public DialogueLine[] lines;
}