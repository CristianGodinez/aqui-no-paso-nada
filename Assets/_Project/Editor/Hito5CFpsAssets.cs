using System;
using System.Collections.Generic;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class Hito5CFpsAssets
    {
        private const string Art="Assets/_Project/Art/Tools/Hito5C/";
        [MenuItem("Aqui No Paso Nada/Hito 5C/Crear bolsa abierta FPS ausente")]
        public static void Ensure()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            var settings=AssetDatabase.LoadAssetAtPath<ToolResponseSettings>("Assets/_Project/Resources/Tools/RespuestaHerramientas.asset");
            if(settings==null) throw new InvalidOperationException("Falta RespuestaHerramientas.asset.");
            if(settings.openBagModel==null) settings.openBagModel=CreateBag();
            EditorUtility.SetDirty(settings); AssetDatabase.SaveAssets();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada.");
            try { Ensure(); EditorApplication.Exit(0); }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        private static GameObject CreateBag()
        {
            const string path="Assets/_Project/Resources/Tools/BolsaAbiertaFPS.prefab";
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(prefab!=null) return prefab;
            Mesh mesh=BagMesh(); var root=new GameObject("Bolsa abierta FPS");
            try
            {
                root.layer=2; root.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=root.AddComponent<MeshRenderer>(); renderer.sharedMaterials=new[]{Plastic("BolsaExteriorFPS",new Color(.035f,.042f,.037f)),Plastic("BolsaInteriorFPS",new Color(.006f,.009f,.007f))};
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                return PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Material Plastic(string name,Color color)
        {
            string path=Art+name+".mat"; var existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,color=color}; material.SetFloat("_Smoothness",.30f); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Mesh BagMesh()
        {
            string path=Art+"BolsaAbiertaFPS.asset"; var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null) return existing;
            const int slices=64,rings=9; int sideCount=slices*rings;
            var vertices=new List<Vector3>(); var outside=new List<int>(); var inside=new List<int>(); var uv=new List<Vector2>();
            for(int shell=0;shell<2;shell++) for(int ring=0;ring<rings;ring++) for(int slice=0;slice<slices;slice++)
            {
                float t=ring/(float)(rings-1),angle=slice*Mathf.PI*2f/slices;
                float fold=1f+.032f*Mathf.Sin(angle*7f+t*2f)+.018f*Mathf.Cos(angle*11f-t);
                float rx=Mathf.Lerp(.24f,.15f,t)*fold-shell*.008f,rz=Mathf.Lerp(.16f,.11f,t)*fold-shell*.008f;
                float y=-t*.50f+(1f-t)*.010f*Mathf.Sin(angle*5f)+shell*Mathf.Lerp(-.008f,.008f,t);
                vertices.Add(new Vector3(Mathf.Cos(angle)*rx,y,Mathf.Sin(angle)*rz)); uv.Add(new Vector2(slice/(float)slices,t));
            }
            for(int ring=0;ring<rings-1;ring++) for(int slice=0;slice<slices;slice++)
            {
                int a=ring*slices+slice,b=(ring+1)*slices+slice,c=ring*slices+(slice+1)%slices,d=(ring+1)*slices+(slice+1)%slices;
                outside.AddRange(new[]{a,c,b,c,d,b}); inside.AddRange(new[]{a+sideCount,b+sideCount,c+sideCount,c+sideCount,b+sideCount,d+sideCount});
            }
            for(int slice=0;slice<slices;slice++)
            {
                int next=(slice+1)%slices; outside.AddRange(new[]{slice,sideCount+slice,next,next,sideCount+slice,sideCount+next});
            }
            int bottom=vertices.Count; vertices.Add(new Vector3(0f,-.50f,0f)); uv.Add(Vector2.one*.5f);
            int innerBottom=vertices.Count; vertices.Add(new Vector3(0f,-.492f,0f)); uv.Add(Vector2.one*.5f);
            for(int slice=0;slice<slices;slice++)
            {
                int current=(rings-1)*slices+slice,next=(rings-1)*slices+(slice+1)%slices;
                outside.AddRange(new[]{bottom,current,next}); inside.AddRange(new[]{innerBottom,next+sideCount,current+sideCount});
            }
            var mesh=new Mesh{name="Bolsa con abertura, pliegues e interior"}; mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.subMeshCount=2;
            mesh.SetTriangles(outside,0); mesh.SetTriangles(inside,1); mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,path); return mesh;
        }
    }
}
