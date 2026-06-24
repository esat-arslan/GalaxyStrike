using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class AutoRefresh
{
    static AutoRefresh()
    {
        EditorApplication.focusChanged += OnFocusChanged;
    }

    static void OnFocusChanged(bool hasFocus)
    {
        if (hasFocus)
        {
            AssetDatabase.ReleaseCachedFileHandles();
            AssetDatabase.Refresh();
        }
    }
}
