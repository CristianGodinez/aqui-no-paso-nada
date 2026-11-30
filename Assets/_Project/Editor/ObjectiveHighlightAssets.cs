using AquiNoPasoNada.Missions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class ObjectiveHighlightAssets
    {
        public const string SettingsPath="Assets/_Project/Resources/Objectives/ResaltadoObjetivos.asset";
        public static void Ensure()
        {
            if(AssetDatabase.LoadAssetAtPath<ObjectiveHighlightSettings>(SettingsPath)!=null) return;
            CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Resources/Objectives");
            var material=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Resaltado temporal de tareas",renderQueue=(int)RenderQueue.Transparent+50};
            material.SetFloat("_Surface",1f); material.SetFloat("_Blend",0f); material.SetFloat("_ZWrite",0f);
            material.SetFloat("_QueueOffset",50f);
            material.SetFloat("_Cull",(float)CullMode.Off); material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha); material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha",(float)BlendMode.One); material.SetFloat("_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); material.SetOverrideTag("RenderType","Transparent");
            material.SetShaderPassEnabled("ShadowCaster",false); material.color=Color.white;
            AssetDatabase.CreateAsset(material,"Assets/_Project/Resources/Objectives/ResaltadoTemporal.mat");
            var settings=ScriptableObject.CreateInstance<ObjectiveHighlightSettings>();
            var serialized=new SerializedObject(settings); serialized.FindProperty("overlayMaterial").objectReferenceValue=material; serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(settings,SettingsPath); AssetDatabase.SaveAssets();
        }
    }
}
