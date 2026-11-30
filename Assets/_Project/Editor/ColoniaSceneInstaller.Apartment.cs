using System.Linq;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaSceneInstaller
    {
        private static void Apartment(Transform world)
        {
            MeshRenderer[] old=world.GetComponentsInChildren<MeshRenderer>(true);
            Material tile=Paint("Vitropiso beige de departamento",new Color(.79f,.735f,.61f),.22f,true),cream=Paint("Aplanado crema habitado",new Color(.86f,.82f,.71f),.08f,true),grout=Paint("Junta beige de vitropiso",new Color(.57f,.56f,.49f),.05f),metal=Paint("Herrería económica",new Color(.095f,.16f,.145f),.25f);
            foreach(var renderer in old)
            {
                if(renderer.name=="Piso continuo"||renderer.name=="Loseta cocina") renderer.sharedMaterial=tile;
                else if(renderer.name.StartsWith("Junta ")) renderer.sharedMaterial=grout;
                else if(renderer.name.StartsWith("Pared ")&&!renderer.name.Contains("cenefa")) renderer.sharedMaterial=cream;
            }
            Model("Ventilador",new Vector3(-3.7f,.008f,3.85f),110f);
            for(int index=0;index<11;index++) Box("Protección de herrería de ventana",art,new Vector3(-4.21f,1.95f,1.03f+index*.174f),new Vector3(.026f,1.15f,.025f),metal,false);
            foreach(float y in new[]{1.41f,2.49f}) Box("Travesaño de ventana de colonia",art,new Vector3(-4.205f,y,1.9f),new Vector3(.035f,.035f,1.85f),metal,false);
            Material fabric=Paint("Cortina sencilla de manta",new Color(.81f,.77f,.64f),.02f,true);
            Curtain(new Vector3(-4.10f,1.92f,.86f),.35f,1.4f,fabric); Curtain(new Vector3(-4.10f,1.92f,2.94f),.35f,1.4f,fabric);
            Box("Cortinero",art,new Vector3(-4.08f,2.64f,1.9f),new Vector3(.035f,.035f,2.65f),metal,false);
            Material water=Paint("Garrafón plástico azul",new Color(.22f,.50f,.60f),.48f);
            Cylinder("Garrafón doméstico",art,new Vector3(3.83f,1.23f,4.35f),new Vector3(.27f,.20f,.27f),water);
            Shape(PrimitiveType.Sphere,"Hombros del garrafón",art,new Vector3(3.83f,1.41f,4.35f),new Vector3(.26f,.16f,.26f),water);
            Cylinder("Boca y tapa del garrafón",art,new Vector3(3.83f,1.51f,4.35f),new Vector3(.11f,.04f,.11f),metal);
            Box("Trapo junto a la tarja",art,new Vector3(2.90f,1.033f,4.26f),new Vector3(.28f,.016f,.34f),fabric,false);
            Box("Fachada vecina cercana",art,new Vector3(-9.7f,1.6f,2.1f),new Vector3(2.4f,3.2f,6.6f),Paint("Aplanado de vecino terracota",new Color(.67f,.49f,.37f),.08f,true),false);
            Box("Azotea vecina cercana",art,new Vector3(-9.7f,3.28f,2.1f),new Vector3(2.6f,.16f,6.8f),grout,false);
            QuintaGeometry.Tank(art,new Vector3(-9.5f,3.4f,3.7f));
            Box("Ventana de la casa vecina",art,new Vector3(-8.48f,1.7f,.8f),new Vector3(.035f,1.05f,1.3f),metal,false);
            Box("Pretil de azotea vecina",art,new Vector3(-8.45f,3.45f,2.1f),new Vector3(.14f,.25f,6.7f),cream,false);
            TuneSurfaces();
        }
        private static void Curtain(Vector3 position,float width,float height,Material material)
        {
            var vertices=new Vector3[34]; var uv=new Vector2[34]; var triangles=new int[96];
            for(int index=0;index<=16;index++)
            {
                float t=index/16f; float fold=Mathf.Cos(t*Mathf.PI*8f)*.035f;
                vertices[index*2]=new Vector3(fold,-height*.5f,(t-.5f)*width); vertices[index*2+1]=new Vector3(fold,height*.5f,(t-.5f)*width); uv[index*2]=new Vector2(t,0); uv[index*2+1]=new Vector2(t,1);
                if(index<16) { int start=index*6,a=index*2; triangles[start]=a; triangles[start+1]=a+1; triangles[start+2]=a+3; triangles[start+3]=a; triangles[start+4]=a+3; triangles[start+5]=a+2; }
            }
            var mesh=new Mesh{name="Cortina con pliegues"}; mesh.vertices=vertices; mesh.uv=uv; mesh.triangles=triangles; mesh.RecalculateNormals();
            string path=ColoniaAssetPipeline.Generated+"/Cortina.asset"; Mesh stored=UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(stored==null) { UnityEditor.AssetDatabase.CreateAsset(mesh,path); stored=mesh; } else Object.DestroyImmediate(mesh);
            var root=new GameObject("Cortina de manta"); root.transform.SetParent(art,false); root.transform.localPosition=position; root.AddComponent<MeshFilter>().sharedMesh=stored; root.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
    }
}
