using System;
using AquiNoPasoNada.Furniture;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class FurnitureHandlingAssets
    {
        public const string Root="Assets/_Project/Resources/Furniture";
        public static void EnsureForBatch()
        {
            try { Ensure(); EditorApplication.Exit(0); } catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static void Ensure()
        {
            if(AssetDatabase.LoadAssetAtPath<FurnitureHandlingSettings>(Root+"/TransporteMuebles.asset")!=null) return;
            CampaignAssetsBuilder.EnsureFolder(Root);
            Shader shader=Shader.Find("Hidden/Internal-Colored"); if(shader==null) throw new InvalidOperationException("Falta el shader integrado de silueta.");
            var material=new Material(shader){name="Destino visible a través de obstáculos",renderQueue=3200};
            if(!material.HasProperty("_ZTest")) throw new InvalidOperationException("El material requiere prueba de profundidad configurable.");
            material.SetInt("_ZTest",(int)CompareFunction.Always); material.SetInt("_ZWrite",0); material.SetInt("_Cull",(int)CullMode.Off);
            material.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha); material.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            material.SetColor("_Color",new Color(.15f,1f,.6f,.3f));
            AssetDatabase.CreateAsset(material,Root+"/DestinoVisible.mat");
            var settings=ScriptableObject.CreateInstance<FurnitureHandlingSettings>(); var serialized=new SerializedObject(settings);
            serialized.FindProperty("destinationMaterial").objectReferenceValue=material; serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(settings,Root+"/TransporteMuebles.asset"); AssetDatabase.SaveAssets();
        }
    }
}
