using System.Collections.Generic;
using UnityEngine;

public static class SceneAutoBootstrap
{
    private static readonly HashSet<string> WarningKeys = new HashSet<string>();

    public static T ResolveIfNull<T>(T current, bool includeInactive = true) where T : Component
    {
        if (current != null)
        {
            return current;
        }

        return includeInactive
            ? Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            : Object.FindFirstObjectByType<T>();
    }

    public static void WarnMissingOnce(Object owner, string fieldName, string context)
    {
        if (owner == null)
        {
            return;
        }

        string key = owner.GetInstanceID() + "|" + fieldName;
        if (WarningKeys.Contains(key))
        {
            return;
        }

        WarningKeys.Add(key);
        Debug.LogWarning(owner.name + " is missing '" + fieldName + "'. " + context, owner);
    }
}

