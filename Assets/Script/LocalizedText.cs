using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    public string key;
    private TextMeshProUGUI tmpText;

    private static List<LocalizedText> allInstances = new List<LocalizedText>();

    void Awake()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        allInstances.Add(this);
        Refresh();
    }

    void OnDisable()
    {
        allInstances.Remove(this);
    }

    public void Refresh()
    {
        if (tmpText != null && !string.IsNullOrEmpty(key))
            tmpText.text = LocalizationManager.Get(key);
    }

    public static void RefreshAll()
    {
        foreach (var instance in allInstances)
            instance.Refresh();
    }
}