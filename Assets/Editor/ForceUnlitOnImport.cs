using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

public class ForceUnlitOnImport : AssetPostprocessor
{
    void OnPreprocessMaterialDescription(MaterialDescription description, Material material, AnimationClip[] animations)
    {
        // Luôn ép shader mặc định thành URP/Unlit
        Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlitShader != null && material.shader != unlitShader)
        {
            material.shader = unlitShader;
        }
    }
}
