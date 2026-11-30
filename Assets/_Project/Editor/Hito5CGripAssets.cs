using System;
using System.Collections.Generic;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class Hito5CGripAssets
    {
        private const string Art="Assets/_Project/Art/Tools/Hito5C";
        private const string Resources="Assets/_Project/Resources/Tools/";
        [MenuItem("Aqui No Paso Nada/Hito 5C/Crear recursos de agarre ausentes")]
        public static void Ensure()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            Folder(Art);
            Material sleeve=Material("UniformeVerde",new Color(.08f,.23f,.18f));
            Material cotton=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/Trapeador.mat");
            Material handle=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/Mango.mat");
            Mesh cloth=Cotton();
            var settings=AssetDatabase.LoadAssetAtPath<ToolResponseSettings>(Resources+"RespuestaHerramientas.asset");
            if(settings==null) throw new InvalidOperationException("Falta la configuración del Hito 5C.");
            if(settings.mopModel==null) settings.mopModel=Mop(cloth,cotton,handle,sleeve);
            EditorUtility.SetDirty(settings); AssetDatabase.SaveAssets();
            Hito5CFiberAssets.Ensure();
        }
        private static MopGripModel Mop(Mesh cloth,Material cotton,Material handle,Material plastic)
        {
            string path=Resources+"TrapeadorConAgarre.prefab";
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(existing!=null) return existing.GetComponent<MopGripModel>();
            var root=new GameObject("Trapeador de algodón · mango largo");
            try
            {
                Transform head=new GameObject("Cabezal de algodón").transform; head.SetParent(root.transform,false);
                var strands=new GameObject("Mechas curvas"); strands.transform.SetParent(head,false); strands.AddComponent<MeshFilter>().sharedMesh=cloth; strands.AddComponent<MeshRenderer>().sharedMaterial=cotton;
                Part(head,"Unión del mango",PrimitiveType.Sphere,new Vector3(0f,.125f,0f),new Vector3(.085f,.09f,.085f),plastic);
                Transform shaft=Part(root.transform,"Mango largo",PrimitiveType.Cylinder,new Vector3(0f,1f,0f),new Vector3(.028f,.9f,.028f),handle);
                MopGripModel model=root.AddComponent<MopGripModel>(); model.Configure(head,shaft);
                model.Pose(Vector3.zero,Vector3.up,Vector3.forward,new Vector3(.12f,1.5f,-.35f),1.8f);
                Renderers(root); return PrefabUtility.SaveAsPrefabAsset(root,path).GetComponent<MopGripModel>();
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Transform Part(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material)
        {
            GameObject part=GameObject.CreatePrimitive(type); part.name=name; part.transform.SetParent(parent,false); part.transform.localPosition=position; part.transform.localScale=scale;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>()); part.GetComponent<Renderer>().sharedMaterial=material; return part.transform;
        }
        private static void Renderers(GameObject root)
        {
            foreach(Transform part in root.GetComponentsInChildren<Transform>()) part.gameObject.layer=2;
            foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>()) renderer.shadowCastingMode=ShadowCastingMode.Off;
        }
        private static Mesh Cotton()
        {
            const string path=Art+"/MechasTrapeador.asset"; Mesh existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null) return existing;
            var draft=new Tubes();
            for(int strand=0;strand<16;strand++)
            {
                float angle=strand*Mathf.PI*2f/16f; Vector3 direction=new Vector3(Mathf.Cos(angle),0f,Mathf.Sin(angle));
                float length=.13f+(strand%3)*.018f;
                var points=new Vector3[9];
                for(int index=0;index<points.Length;index++)
                {
                    float t=index/8f; points[index]=direction*(.018f+length*Mathf.Sin(t*Mathf.PI*.5f))+Vector3.up*Mathf.Lerp(.125f,.014f,Mathf.Sin(t*Mathf.PI*.5f));
                    points[index]+=Vector3.Cross(Vector3.up,direction)*(Mathf.Sin(t*Mathf.PI)*.016f);
                }
                draft.Add(points,.014f);
            }
            return draft.Save(path,"Mechas de algodón con apoyo curvo");
        }
        private static Material Material(string name,Color color)
        {
            string path=Art+"/"+name+".mat"; var existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,color=color}; material.SetFloat("_Smoothness",.24f); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static void Folder(string path)
        {
            if(AssetDatabase.IsValidFolder(path)) return;
            string parent=System.IO.Path.GetDirectoryName(path).Replace('\\','/'); Folder(parent); AssetDatabase.CreateFolder(parent,System.IO.Path.GetFileName(path));
        }
        private sealed class Tubes
        {
            private readonly List<Vector3> vertices=new List<Vector3>();
            private readonly List<int> triangles=new List<int>();
            internal void Add(Vector3[] points,float radius)
            {
                const int sides=8; int first=vertices.Count;
                for(int index=0;index<points.Length;index++)
                {
                    Vector3 tangent=points[Mathf.Min(index+1,points.Length-1)]-points[Mathf.Max(index-1,0)]; tangent.Normalize();
                    Vector3 right=Vector3.Cross(tangent,Mathf.Abs(tangent.y)>.9f?Vector3.forward:Vector3.up).normalized,up=Vector3.Cross(tangent,right);
                    for(int side=0;side<sides;side++) { float angle=side*Mathf.PI*2f/sides; vertices.Add(points[index]+(right*Mathf.Cos(angle)+up*Mathf.Sin(angle))*radius); }
                    if(index==0) continue;
                    for(int side=0;side<sides;side++)
                    {
                        int a=first+(index-1)*sides+side,b=first+index*sides+side,c=first+(index-1)*sides+(side+1)%sides,d=first+index*sides+(side+1)%sides;
                        triangles.AddRange(new[]{a,c,b,c,d,b});
                    }
                }
                int bottom=vertices.Count; vertices.Add(points[0]); int top=vertices.Count; vertices.Add(points[points.Length-1]);
                for(int side=0;side<sides;side++) { triangles.AddRange(new[]{bottom,first+(side+1)%sides,first+side,top,first+(points.Length-1)*sides+side,first+(points.Length-1)*sides+(side+1)%sides}); }
            }
            internal Mesh Save(string path,string name)
            {
                var mesh=new Mesh{name=name}; mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,path); return mesh;
            }
        }
    }
}
