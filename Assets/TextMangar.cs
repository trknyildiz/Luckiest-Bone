using UnityEngine;
using System.Collections.Generic;

public class TextManager : MonoBehaviour
{
    public static TextManager Instance;

    private List<TextUpdaterComponent> textUpdaters = new List<TextUpdaterComponent>();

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
    }

    public void Register(TextUpdaterComponent component)
    {
        if (!textUpdaters.Contains(component))
        {
            textUpdaters.Add(component);
        }
    }

    public void Unregister(TextUpdaterComponent component)
    {
        textUpdaters.Remove(component);
    }

    public void UpdateAllText()
    {
        foreach (var updater in textUpdaters)
        {
            updater.UpdateText();
        }
    }
}