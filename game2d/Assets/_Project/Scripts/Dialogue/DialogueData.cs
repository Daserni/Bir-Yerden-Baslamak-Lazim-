using System;
using UnityEngine;

[Serializable]
public class Choice
{
    public string text;
    public int nextIndex = -1;   // -1 = diyalog biter
    public string setKey;        // boşsa bir şey yazmaz
    public int setValue = 1;
}

[Serializable]
public class DialogueNode
{
    public string speaker;
    public Sprite portrait;
    [TextArea(2, 5)] public string text;
    public Choice[] choices;     // boşsa tuşla bir sonrakine geçer
}

[Serializable]
public class DialogueSet
{
    public string requiredKey;   // boşsa koşulsuz
    public int minValue = 1;
    public DialogueNode[] nodes;
    public bool IsMet() => string.IsNullOrEmpty(requiredKey) || GameState.Get(requiredKey) >= minValue;
}