using UnityEditor;
using UnityEngine;

// One-time setup: replaces the template's Mobile/PC quality levels (Mobile is hidden on PC)
// with Low/Medium/High available on every platform. Does nothing once the levels are changed.
[InitializeOnLoad]
static class QualityLevelsSetup
{
    static QualityLevelsSetup() => EditorApplication.delayCall += Run;

    static void Run()
    {
        var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
        var levels = so.FindProperty("m_QualitySettings");
        if (levels.arraySize != 2 || levels.GetArrayElementAtIndex(0).FindPropertyRelative("name").stringValue != "Mobile") return;

        levels.InsertArrayElementAtIndex(0); // [Mobile, Mobile, PC] -> Low, Medium, High
        string[] names = { "Low", "Medium", "High" };
        for (int i = 0; i < names.Length; i++)
        {
            var level = levels.GetArrayElementAtIndex(i);
            level.FindPropertyRelative("name").stringValue = names[i];
            level.FindPropertyRelative("excludedTargetPlatforms").ClearArray();
            level.FindPropertyRelative("vSyncCount").intValue = i == 0 ? 0 : 1;
            level.FindPropertyRelative("shadows").intValue = i == 0 ? 0 : 2;
            level.FindPropertyRelative("anisotropicTextures").intValue = i;
        }

        so.FindProperty("m_CurrentQuality").intValue = 2;
        var defaults = so.FindProperty("m_PerPlatformDefaultQuality");
        for (int i = 0; defaults != null && i < defaults.arraySize; i++)
        {
            var platform = defaults.GetArrayElementAtIndex(i);
            var value = platform.FindPropertyRelative("second");
            if (value != null) value.intValue = platform.FindPropertyRelative("first").stringValue == "Standalone" ? 2 : 1;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log("Quality levels set to Low / Medium / High.");
    }
}
