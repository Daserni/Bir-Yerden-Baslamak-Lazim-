using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    static readonly Dictionary<string, int> values = new();
    public static event Action<string, int> OnChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnStart() { values.Clear(); OnChanged = null; }

    public static void Reset() { values.Clear(); }
    public static int Get(string key) => values.TryGetValue(key, out var v) ? v : 0;
    public static bool Has(string key, int min = 1) => Get(key) >= min;
    public static void Set(string key, int v) { values[key] = v; OnChanged?.Invoke(key, v); }
    public static void Add(string key, int d = 1) => Set(key, Get(key) + d);
}