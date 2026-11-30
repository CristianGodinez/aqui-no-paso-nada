using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class ApartmentExteriorInstaller
    {
        public const string ScenePath="Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity";
        public const string PrefabPath="Assets/_Project/Prefabs/Environment/ColoniaDepartamento.prefab";
        public const string RootName="Colonia del departamento · Hito 5A";
        private const string Art="Assets/_Project/Art/Environment/Departamento";
        [MenuItem("Aqui No Paso Nada/Hito 5A/Integrar exterior del departamento")]
        public static void InstallFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene=EditorSceneManager.OpenScene(ScenePath); Install(scene);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("El comando batch requiere la copia de verificación.");
            try
            {
                Scene scene=EditorSceneManager.OpenScene(ScenePath); Install(scene);
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar la escena.");
                AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void Install(Scene scene)
        {
            if(scene.GetRootGameObjects().Any(item=>item.name==RootName || PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(item)==PrefabPath)) { Debug.Log("El exterior ya está integrado; se conserva sin duplicarlo."); return; }
            Transform[] objects=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).ToArray();
            Transform room=Single(objects,"Pared sala"),kitchen=Single(objects,"Pared fondo"),livingPane=Single(objects,"Ventana sala"),kitchenPane=Single(objects,"Ventana cocina");
            CampaignAssetsBuilder.EnsureFolder(Art); CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Environment");
            Mesh living=Opening(room,livingPane,"MuroSalaVentana"),back=Opening(kitchen,kitchenPane,"MuroCocinaVentana");
            Material glass=Glass();
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if(prefab==null)
            {
                Transform built=ApartmentExteriorBuilder.Create(); prefab=PrefabUtility.SaveAsPrefabAsset(built.gameObject,PrefabPath); UnityEngine.Object.DestroyImmediate(built.gameObject);
            }
            if(prefab==null) throw new InvalidOperationException("No se pudo crear el prefab exterior.");
            room.GetComponent<MeshFilter>().sharedMesh=living; kitchen.GetComponent<MeshFilter>().sharedMesh=back;
            foreach(Transform pane in new[]{livingPane,kitchenPane})
            {
                MeshRenderer renderer=pane.GetComponent<MeshRenderer>(); renderer.sharedMaterial=glass; renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=false;
            }
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene); instance.name=RootName; instance.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            Physics.SyncTransforms();
            PresentationCleanup.ApplyToLoadedScene();
        }
        private static Transform Single(Transform[] objects,string name)
        {
            Transform[] matches=objects.Where(item=>item.name==name).ToArray();
            if(matches.Length!=1 || matches[0].GetComponent<MeshRenderer>()==null || matches[0].GetComponent<MeshFilter>()==null) throw new InvalidOperationException("Se esperaba una sola pieza original: "+name);
            return matches[0];
        }
        private static Material Glass()
        {
            string path=Art+"/VidrioVentanaTransparente.mat"; Material material=AssetDatabase.LoadAssetAtPath<Material>(path); if(material!=null) return material;
            material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Vidrio claro de ventanas",renderQueue=3000};
            material.SetColor("_BaseColor",new Color(.77f,.87f,.87f,.045f)); material.SetFloat("_Smoothness",.55f); material.SetFloat("_Metallic",0f);
            material.SetFloat("_Surface",1f); material.SetFloat("_Blend",0f); material.SetFloat("_ZWrite",0f); material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha); material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha",1f); material.SetFloat("_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha); material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType","Transparent"); material.SetShaderPassEnabled("ShadowCaster",false); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Mesh Opening(Transform wall,Transform pane,string name)
        {
            string path=Art+"/"+name+".asset"; Mesh existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null) return existing;
            if(wall.GetComponent<BoxCollider>()==null || wall.GetComponent<MeshFilter>().sharedMesh.name!="Cube") throw new InvalidOperationException("La pared cambió; revisar su geometría antes de abrir la ventana: "+wall.name);
            bool alongX=wall.lossyScale.x>wall.lossyScale.z; Bounds paneBounds=pane.GetComponent<Renderer>().bounds;
            Vector3 minimum=Vector3.one*float.PositiveInfinity,maximum=Vector3.one*float.NegativeInfinity;
            for(int corner=0;corner<8;corner++)
            {
                Vector3 offset=Vector3.Scale(paneBounds.extents,new Vector3((corner&1)==0?-1f:1f,(corner&2)==0?-1f:1f,(corner&4)==0?-1f:1f));
                Vector3 point=wall.InverseTransformPoint(paneBounds.center+offset); minimum=Vector3.Min(minimum,point); maximum=Vector3.Max(maximum,point);
            }
            float left=alongX?minimum.x:minimum.z,right=alongX?maximum.x:maximum.z,bottom=minimum.y,top=maximum.y;
            if(left<=-.5f || right>=.5f || bottom<=-.5f || top>=.5f || right<=left || top<=bottom) throw new InvalidOperationException("La ventana debe quedar dentro de su pared.");
            GameObject temporary=GameObject.CreatePrimitive(PrimitiveType.Cube); Mesh cube=temporary.GetComponent<MeshFilter>().sharedMesh; UnityEngine.Object.DestroyImmediate(temporary);
            var pieces=new List<CombineInstance>();
            Add(-.5f,left,-.5f,.5f); Add(right,.5f,-.5f,.5f); Add(left,right,-.5f,bottom); Add(left,right,top,.5f);
            var result=new Mesh{name=name}; result.CombineMeshes(pieces.ToArray(),true,true); result.RecalculateBounds(); AssetDatabase.CreateAsset(result,path); return result;
            void Add(float a,float b,float low,float high)
            {
                Vector3 size=alongX?new Vector3(b-a,high-low,1f):new Vector3(1f,high-low,b-a);
                Vector3 center=alongX?new Vector3((a+b)*.5f,(low+high)*.5f,0f):new Vector3(0f,(low+high)*.5f,(a+b)*.5f);
                pieces.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(center,Quaternion.identity,size)});
            }
        }
    }
}
