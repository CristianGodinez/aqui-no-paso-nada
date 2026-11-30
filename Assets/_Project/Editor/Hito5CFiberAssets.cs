using System;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class Hito5CFiberAssets
    {
        private const string Art="Assets/_Project/Art/Tools/TrapeadorFisico/";
        private const string Prefab="Assets/_Project/Resources/Tools/TrapeadorConAgarre.prefab";
        [MenuItem("Aqui No Paso Nada/Hito 5C/Preparar algodón físico del trapeador")]
        public static void Ensure()=>Prepare(false);
        [MenuItem("Aqui No Paso Nada/Hito 5C/Actualizar geometría del algodón físico")]
        public static void Rebuild()=>Prepare(true);
        private static void Prepare(bool rebuild)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(!AssetDatabase.IsValidFolder(Art.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/_Project/Art/Tools","TrapeadorFisico");
            const string config="Assets/_Project/Resources/Tools/FibrasTrapeador.asset";
            var settings=AssetDatabase.LoadAssetAtPath<MopFiberSettings>(config);
            if(settings==null) { settings=ScriptableObject.CreateInstance<MopFiberSettings>(); AssetDatabase.CreateAsset(settings,config); }
            EditorUtility.SetDirty(settings);
            Material cotton=Material("AlgodonCrudo",new Color(.85f,.84f,.78f),.05f),blue=Material("VirolaAzul",new Color(.035f,.12f,.35f),.3f),wood=Material("MaderaNatural",Color.white,.18f);
            if(rebuild) { cotton.color=new Color(.85f,.84f,.78f); EditorUtility.SetDirty(cotton); }
            wood.mainTexture=Wood(); EditorUtility.SetDirty(wood);
            string meshPath=Art+"AlgodonTrenzado.asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(mesh==null || rebuild)
            {
                var solver=new MopFiberSolver(settings,null); solver.Reset(Matrix4x4.identity,true);
                var builder=new MopFiberMesh(solver,settings); builder.Update(solver,Matrix4x4.identity);
                if(mesh==null) { mesh=builder.Mesh; mesh.name="Algodón denso trenzado"; AssetDatabase.CreateAsset(mesh,meshPath); }
                else { EditorUtility.CopySerialized(builder.Mesh,mesh); UnityEngine.Object.DestroyImmediate(builder.Mesh); EditorUtility.SetDirty(mesh); }
            }
            GameObject root=PrefabUtility.LoadPrefabContents(Prefab);
            try
            {
                var model=root.GetComponent<MopGripModel>();
                MeshFilter fibers=model.Cotton.Find("Mechas curvas").GetComponent<MeshFilter>(); fibers.sharedMesh=mesh; fibers.GetComponent<Renderer>().sharedMaterial=cotton;
                Transform knot=model.Cotton.Find("Unión del mango"); knot.GetComponent<Renderer>().sharedMaterial=cotton;
                knot.GetComponent<MeshFilter>().sharedMesh=Knot(rebuild); knot.localPosition=Vector3.zero; knot.localRotation=Quaternion.identity; knot.localScale=Vector3.one;
                model.Shaft.GetComponent<Renderer>().sharedMaterial=wood;
                Transform sleeve=root.transform.Find("Virola azul");
                if(sleeve==null)
                {
                    GameObject part=GameObject.CreatePrimitive(PrimitiveType.Cylinder); part.name="Virola azul"; UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>()); sleeve=part.transform; sleeve.SetParent(root.transform,false);
                }
                sleeve.GetComponent<Renderer>().sharedMaterial=blue; model.ConfigureFibers(fibers,sleeve);
                model.SetHandleDiameter(AssetDatabase.LoadAssetAtPath<ToolResponseSettings>("Assets/_Project/Resources/Tools/RespuestaHerramientas.asset").mopHandleDiameter);
                model.Pose(Vector3.zero,Vector3.up,Vector3.forward,new Vector3(.12f,1.5f,-.35f),1.8f);
                foreach(Transform part in root.GetComponentsInChildren<Transform>(true)) part.gameObject.layer=2;
                foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true)) renderer.shadowCastingMode=ShadowCastingMode.Off;
                PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada.");
            try { Prepare(true); EditorApplication.Exit(0); } catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        private static Mesh Knot(bool rebuild)
        {
            string path=Art+"NudoAlgodon.asset"; var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null && !rebuild) return existing;
            const int rings=48,sides=8; var vertices=new Vector3[2*rings*sides]; var normals=new Vector3[vertices.Length]; var triangles=new int[2*rings*sides*6]; int index=0;
            for(int band=0;band<2;band++) for(int ring=0;ring<rings;ring++) for(int side=0;side<sides;side++)
            {
                float angle=ring*Mathf.PI*2f/rings,tube=side*Mathf.PI*2f/sides; Vector3 radial=new Vector3(Mathf.Cos(angle),0f,Mathf.Sin(angle));
                Vector3 normal=radial*Mathf.Cos(tube)+Vector3.up*Mathf.Sin(tube); int a=(band*rings+ring)*sides+side,b=(band*rings+(ring+1)%rings)*sides+side,c=(band*rings+ring)*sides+(side+1)%sides,d=(band*rings+(ring+1)%rings)*sides+(side+1)%sides;
                vertices[a]=radial*(.034f-band*.003f)+Vector3.up*(.096f+band*.023f)+normal*.01f; normals[a]=normal;
                triangles[index++]=a; triangles[index++]=c; triangles[index++]=b; triangles[index++]=c; triangles[index++]=d; triangles[index++]=b;
            }
            var mesh=new Mesh{name="Dos vueltas de algodón en la abrazadera",vertices=vertices,normals=normals,triangles=triangles}; mesh.RecalculateBounds();
            if(existing==null) { AssetDatabase.CreateAsset(mesh,path); return mesh; }
            EditorUtility.CopySerialized(mesh,existing); UnityEngine.Object.DestroyImmediate(mesh); EditorUtility.SetDirty(existing); return existing;
        }
        private static Material Material(string name,Color color,float smoothness)
        {
            string path=Art+name+".mat"; var existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,color=color}; material.SetFloat("_Smoothness",smoothness); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Texture2D Wood()
        {
            string path=Art+"VetaMadera.asset"; var existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing!=null) return existing;
            var texture=new Texture2D(64,256,TextureFormat.RGB24,true,false){name="Veta longitudinal propia",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear,anisoLevel=2};
            var pixels=new Color[64*256];
            for(int y=0;y<256;y++) for(int x=0;x<64;x++)
            {
                float grain=Mathf.PerlinNoise(x*.17f,y*.014f)*.20f+Mathf.Sin(x*1.7f+Mathf.Sin(y*.025f)*.6f)*.035f;
                pixels[y*64+x]=new Color(.60f+grain,.46f+grain*.85f,.28f+grain*.6f);
            }
            texture.SetPixels(pixels); texture.Apply(); AssetDatabase.CreateAsset(texture,path); return texture;
        }
    }
}
