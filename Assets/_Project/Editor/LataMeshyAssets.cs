using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class LataMeshyAssets
    {
        public const string Source="Assets/_Project/Art/Models/Latas/ModeloEspecial/Meshy";
        public const string Folder="Assets/_Project/Art/LataModeloEspecial";
        public const string PrefabPath="Assets/_Project/Prefabs/Party/LataModeloEspecial_Visual.prefab";
        public const float Height=.30f;
        public const float LabelYaw=225f;
        public static readonly string[] Scenes={"Hito4B_RevisionQuinta","Hito3_5_LaPedaDelViernes","Hito4C_LosXVDeLaDestruccion"};
        public static GameObject Ensure()
        {
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); if(existing!=null) return existing;
            string path=AssetDatabase.FindAssets("t:Model",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).Single();
            var importer=(ModelImporter)AssetImporter.GetAtPath(path); importer.materialImportMode=ModelImporterMaterialImportMode.None; importer.SaveAndReimport();
            CampaignAssetsBuilder.EnsureFolder(Folder); CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Party");
            Material material=CreateMaterial(path.Substring(0,path.Length-4));
            var root=new GameObject("LataModeloEspecial_Visual");
            try
            {
                var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path)); model.transform.SetParent(root.transform,false); model.name="Modelo Meshy original";
                foreach(Renderer part in model.GetComponentsInChildren<Renderer>()) part.sharedMaterials=Enumerable.Repeat(material,part.sharedMaterials.Length).ToArray();
                model.transform.localRotation=Quaternion.AngleAxis(LabelYaw,Vector3.up)*model.transform.localRotation;
                Bounds bounds=LaDesveladaAssets.Bounds(root);
                if(bounds.size.y<Mathf.Max(bounds.size.x,bounds.size.z)) throw new InvalidOperationException("Revisar el eje vertical de la lata.");
                model.transform.localScale*=Height/bounds.size.y; bounds=LaDesveladaAssets.Bounds(root);
                model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                return PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Material CreateMaterial(string stem)
        {
            string path=Folder+"/LataModeloEspecial_URP.mat";
            Material existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            SetTexture(stem+".png",false,false); SetTexture(stem+"_normal.png",true,false);
            Texture2D packed=Pack(stem);
            var result=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Lata Modelo Especial · etiqueta original"};
            result.SetColor("_BaseColor",Color.white); result.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(stem+".png"));
            result.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_normal.png")); result.SetFloat("_BumpScale",.45f); result.EnableKeyword("_NORMALMAP");
            result.SetTexture("_MetallicGlossMap",packed); result.SetFloat("_Metallic",1f); result.SetFloat("_Smoothness",.8f); result.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(result,path); return result;
        }
        private static void SetTexture(string path,bool normal,bool readable)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            if(importer==null) throw new FileNotFoundException("Falta una textura de la lata: "+path);
            importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            importer.sRGBTexture=!normal && !path.Contains("_metallic") && !path.Contains("_roughness"); importer.isReadable=readable;
            importer.mipmapEnabled=true; importer.anisoLevel=4; importer.SaveAndReimport();
        }
        private static Texture2D Pack(string stem)
        {
            string path=Folder+"/LataModeloEspecial_MetallicSmoothness.png";
            Texture2D existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing!=null) return existing;
            SetTexture(stem+"_metallic.png",false,true); SetTexture(stem+"_roughness.png",false,true);
            Texture2D metal=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_metallic.png"),rough=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_roughness.png");
            var image=new Texture2D(metal.width,metal.height,TextureFormat.RGBA32,false,true);
            try
            {
                Color32[] a=metal.GetPixels32(),b=rough.GetPixels32(); if(a.Length!=b.Length) throw new InvalidOperationException("Los mapas de la lata tienen dimensiones distintas.");
                for(int index=0;index<a.Length;index++) a[index]=new Color32(a[index].r,0,0,(byte)(255-b[index].r));
                image.SetPixels32(a); image.Apply(); File.WriteAllBytes(path,image.EncodeToPNG()); AssetDatabase.ImportAsset(path);
            }
            finally { UnityEngine.Object.DestroyImmediate(image); SetTexture(stem+"_metallic.png",false,false); SetTexture(stem+"_roughness.png",false,false); }
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.sRGBTexture=false; importer.alphaSource=TextureImporterAlphaSource.FromInput; importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        public static void InspectForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada para inspección batch.");
            try
            {
                var data=new Inspection();
                string path=AssetDatabase.FindAssets("t:Model",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).Single();
                var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                data.modelBounds=LaDesveladaAssets.Bounds(model);
                data.meshes=model.GetComponentsInChildren<MeshFilter>().Select(item=>new MeshInfo{name=item.name,vertices=item.sharedMesh.vertexCount,triangles=item.sharedMesh.triangles.Length/3,bounds=item.sharedMesh.bounds,rotation=item.transform.eulerAngles,scale=item.transform.lossyScale}).ToArray();
                UnityEngine.Object.DestroyImmediate(model);
                data.scenes=Scenes.Select(name=>
                {
                    EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity");
                    var parts=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name.IndexOf("lata",StringComparison.OrdinalIgnoreCase)>=0 || item.name=="Anilla" || item.name=="Tapa de aluminio").ToArray();
                    return new SceneInfo{name=name,parts=parts.Select(item=>new PartInfo{name=item.name,parent=item.transform.parent.name,enabled=item.enabled,batch=item.isPartOfStaticBatch,pickup=item.GetComponentInParent<TrashPickup>()?.Identifier,position=item.transform.position,rotation=item.transform.rotation}).ToArray()};
                }).ToArray();
                Directory.CreateDirectory("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/LataMeshy");
                File.WriteAllText("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/LataMeshy/Inspection.json",JsonUtility.ToJson(data,true));
                EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        [Serializable] private sealed class Inspection { public Bounds modelBounds; public MeshInfo[] meshes; public SceneInfo[] scenes; }
        [Serializable] private sealed class MeshInfo { public string name; public int vertices,triangles; public Bounds bounds; public Vector3 rotation,scale; }
        [Serializable] private sealed class SceneInfo { public string name; public PartInfo[] parts; }
        [Serializable] private sealed class PartInfo { public string name,parent,pickup; public bool enabled,batch; public Vector3 position; public Quaternion rotation; }
    }
}
