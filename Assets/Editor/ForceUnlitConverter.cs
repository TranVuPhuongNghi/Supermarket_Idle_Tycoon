using UnityEngine;
using UnityEditor;

public class ForceUnlitConverter : Editor
{
    [MenuItem("Tools/Convert All Materials To URP Unlit")]
    static void ConvertToUnlit()
    {
        string[] materialGuids = AssetDatabase.FindAssets("t:Material");
        foreach (string guid in materialGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat != null)
            {
                mat.shader = Shader.Find("Universal Render Pipeline/Unlit");
                EditorUtility.SetDirty(mat);
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("🔥 All materials converted to URP/Unlit!");
    }
}
