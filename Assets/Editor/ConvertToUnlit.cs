using UnityEngine;
using UnityEditor;

public class ConvertToUnlit : EditorWindow
{
    [MenuItem("Tools/Convert To URP Unlit")]
    public static void ConvertSelected()
    {
        Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlitShader == null)
        {
            Debug.LogError("Không tìm thấy shader URP Unlit! Bạn đã cài URP chưa?");
            return;
        }

        // Duyệt qua tất cả object đang chọn
        foreach (var obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);

            foreach (var asset in assets)
            {
                if (asset is Material mat)
                {
                    mat.shader = unlitShader;
                    EditorUtility.SetDirty(mat);
                    Debug.Log($"Đã đổi material {mat.name} sang URP Unlit");
                }
            }

            if (obj is GameObject go)
            {
                var renderers = go.GetComponentsInChildren<Renderer>(true);
                foreach (var r in renderers)
                {
                    foreach (var mat in r.sharedMaterials)
                    {
                        if (mat != null)
                        {
                            mat.shader = unlitShader;
                            EditorUtility.SetDirty(mat);
                            Debug.Log($"Đã đổi material {mat.name} sang URP Unlit (Scene)");
                        }
                    }
                }
            }
        }

        AssetDatabase.SaveAssets();
    }
}
