using System;
using System.Collections.Generic;
using UnityEngine;

public static class MultiToggleState
{
    private static readonly Dictionary<string, bool> states = new Dictionary<string, bool>();

    public static event Action<string, bool> OnStateChanged;

    public static bool GetState(string objectKey)
        => states.TryGetValue(objectKey, out var v) ? v : false;

    public static void SetState(string objectKey, bool value)
    {
        if (states.TryGetValue(objectKey, out var old) && old == value) return;
        states[objectKey] = value;
        OnStateChanged?.Invoke(objectKey, value);
    }

    public static void Toggle(string objectKey)
        => SetState(objectKey, !GetState(objectKey));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        states.Clear();
        OnStateChanged = null;
    }
}