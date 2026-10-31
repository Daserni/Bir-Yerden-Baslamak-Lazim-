using System;
using UnityEngine;

[System.Serializable]
public struct Choice
{
    [Tooltip("Butonda görünecek yazı")]
    public string text;

    [Tooltip("Tıklanınca hangi düğüme gideceği (Bitiş için -1)")]
    public int nextIndex;

    [Tooltip("GameState'e yazılacak durum (İsteğe bağlı)")]
    public string setKey;

    [Tooltip("GameState'e yazılacak değer")]
    public int setValue;
}

[System.Serializable]
public class DialogueNode
{
    [TextArea(2, 5)]
    public string text;
    public Choice[] choices;
}

[System.Serializable]
public class DialogueSet
{
    [Tooltip("Diyalogun tetiklenmesi için gereken şart (Örn: trash_collected)")]
    public string requiredKey;
    public int minValue;
    public DialogueNode[] nodes;
    public bool IsMet()
    {
        if (string.IsNullOrEmpty(requiredKey)) return true; // Şart yoksa her zaman çalışır
        return GameState.Get(requiredKey) >= minValue;
    }
}