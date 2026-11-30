using System;
using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.XvGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class XvFurnitureAssets
    {
        internal const string Root = "Assets/_Project/Art/LosXV";
        internal const string ChairPath = "Assets/_Project/Prefabs/Furniture/SillaBanqueteXV.prefab";
        internal static readonly Vector3 ChairSize = new Vector3(.56f, 1.04f, .58f);
        internal static readonly Vector2[] TableCenters = { new Vector2(-11f,-5f), new Vector2(-5.5f,-5f), new Vector2(-11f,1f), new Vector2(-11f,7f), new Vector2(10f,-5f), new Vector2(6f,1.5f) };

        internal static void Ensure()
        {
            CampaignAssetsBuilder.EnsureFolder(Root);
            CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Furniture");
            if (AssetDatabase.LoadAssetAtPath<GameObject>(ChairPath) != null) return;
            var fabric = new MoldedMeshBuilder();
            fabric.Loft(new[] { new Vector3(0f,.035f,0f), new Vector3(0f,.09f,0f), new Vector3(0f,.40f,0f), new Vector3(0f,.46f,0f), new Vector3(0f,.48f,0f) },
                new[] { new Vector2(.27f,.27f), new Vector2(.26f,.26f), new Vector2(.24f,.24f), new Vector2(.27f,.26f), new Vector2(.24f,.24f) });
            fabric.Loft(new[] { new Vector3(0f,.44f,-.22f), new Vector3(0f,.56f,-.23f), new Vector3(0f,.9f,-.25f), new Vector3(0f,1.00f,-.24f), new Vector3(0f,1.04f,-.24f) },
                new[] { new Vector2(.23f,.048f), new Vector2(.24f,.045f), new Vector2(.245f,.045f), new Vector2(.21f,.045f), new Vector2(.14f,.025f) });
            Mesh body = fabric.Finish(); body.name = "Funda de banquete · asiento y respaldo curvo";
            AssetDatabase.CreateAsset(body, Root + "/SillaBanqueteFunda.asset");
            Transform root = Group("SillaBanqueteXV");
            G.MeshObject("Funda blanca moldeada", root, body, G.White);
            foreach(float x in new[]{-.21f,.21f}) foreach(float z in new[]{-.21f,.21f})
                Cylinder("Pie de silla bajo funda",root,new Vector3(x,.035f,z),new Vector3(.04f,.035f,.04f),G.Gold);
            Box("Lazo rosa de respaldo", root, new Vector3(0f,.67f,-.275f), new Vector3(.49f,.12f,.025f), G.Rose, false);
            foreach (float side in new[] {-1f,1f})
            {
                GameObject loop = Shape(PrimitiveType.Sphere,"Moño de satén",root,new Vector3(side*.12f,.68f,-.31f),new Vector3(.25f,.13f,.07f),G.Rose);
                loop.transform.localRotation = Quaternion.Euler(0f,0f,side*22f);
            }
            BoxCollider collider = root.gameObject.AddComponent<BoxCollider>();
            collider.center = Vector3.up * .52f; collider.size = ChairSize;
            PrefabUtility.SaveAsPrefabAsset(root.gameObject, ChairPath);
            UnityEngine.Object.DestroyImmediate(root.gameObject);
            TableMesh();
        }

        internal static Mesh TableMesh()
        {
            string path = Root + "/MantelRedondo.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;
            var builder = new MoldedMeshBuilder();
            Vector2[] profile = { new Vector2(1.10f,.1f), new Vector2(1.06f,.2f), new Vector2(1.05f,.64f), new Vector2(1.07f,.73f), new Vector2(1.02f,.76f), new Vector2(0f,.76f) };
            const int sides = 48;
            var rings = new int[profile.Length,sides];
            for (int row=0;row<profile.Length;row++)
            for (int side=0;side<sides;side++)
            {
                float angle=side*Mathf.PI*2f/sides;
                float pleat=row<3 ? .018f*Mathf.Sin(angle*12f)*(3-row)/3f : 0f;
                float radius=profile[row].x+pleat;
                rings[row,side]=builder.Vertex(new Vector3(Mathf.Cos(angle)*radius,profile[row].y,Mathf.Sin(angle)*radius));
            }
            for(int row=0;row<profile.Length-1;row++)
            for(int side=0;side<sides;side++)
            {
                int next=(side+1)%sides;
                builder.Quad(rings[row,side],rings[row+1,side],rings[row+1,next],rings[row,next]);
            }
            Mesh mesh=builder.Finish(); mesh.name="Mantel redondo con caída y pliegues";
            AssetDatabase.CreateAsset(mesh,path); return mesh;
        }

        internal static GameObject Chair(Transform parent, string name, Vector3 position, float yaw, bool solid = true)
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ChairPath);
            if (prefab==null) throw new InvalidOperationException("Falta SillaBanqueteXV.prefab.");
            GameObject chair=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            chair.name=name; chair.transform.SetParent(parent,false); chair.transform.localPosition=position;
            chair.transform.localRotation=Quaternion.Euler(0f,yaw,0f);
            if(!solid) UnityEngine.Object.DestroyImmediate(chair.GetComponent<Collider>());
            return chair;
        }

        internal static Mesh CarBody()
        {
            string path=Root+"/CarroceriaSalon.asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(mesh!=null) return mesh;
            var builder=new MoldedMeshBuilder();
            builder.Loft(new[]{new Vector3(0f,.57f,-2f),new Vector3(0f,.61f,-1.75f),new Vector3(0f,.66f,-.9f),new Vector3(0f,.66f,.9f),new Vector3(0f,.61f,1.75f),new Vector3(0f,.57f,2f)},
                new[]{new Vector2(.65f,.17f),new Vector2(.85f,.23f),new Vector2(.87f,.28f),new Vector2(.87f,.28f),new Vector2(.84f,.22f),new Vector2(.65f,.17f)});
            mesh=builder.Finish(); mesh.name="Carrocería de automóvil estilizado"; AssetDatabase.CreateAsset(mesh,path); return mesh;
        }

        internal static Mesh CarCabin()
        {
            string path=Root+"/CristalesAutomovil.asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(mesh!=null) return mesh;
            var builder=new MoldedMeshBuilder();
            Vector3[] points={new Vector3(-.74f,.86f,-1.03f),new Vector3(.74f,.86f,-1.03f),new Vector3(.74f,.86f,1f),new Vector3(-.74f,.86f,1f),
                new Vector3(-.62f,1.48f,-.57f),new Vector3(.62f,1.48f,-.57f),new Vector3(.62f,1.48f,.6f),new Vector3(-.62f,1.48f,.6f)};
            int[] v=System.Array.ConvertAll(points,builder.Vertex);
            builder.Quad(v[0],v[4],v[5],v[1]); builder.Quad(v[3],v[2],v[6],v[7]); builder.Quad(v[0],v[3],v[7],v[4]);
            builder.Quad(v[1],v[5],v[6],v[2]); builder.Quad(v[4],v[7],v[6],v[5]); builder.Quad(v[0],v[1],v[2],v[3]);
            mesh=builder.Finish(); mesh.name="Parabrisas y cristales inclinados"; AssetDatabase.CreateAsset(mesh,path); return mesh;
        }

        internal static Mesh Curtain()
        {
            string path=Root+"/CortinaPlegada.asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(mesh!=null) return mesh;
            var builder=new MoldedMeshBuilder(); var bottom=new int[17]; var top=new int[17];
            for(int index=0;index<=16;index++)
            {
                float x=-.32f+index*.04f; float depth=Mathf.Cos(index*Mathf.PI*.5f)*.065f;
                bottom[index]=builder.Vertex(new Vector3(x,.025f*(1f+Mathf.Cos(index*Mathf.PI*.25f)),depth));
                top[index]=builder.Vertex(new Vector3(x,3.2f,depth));
            }
            for(int index=0;index<16;index++) builder.Quad(bottom[index],top[index],top[index+1],bottom[index+1]);
            mesh=builder.Finish(); mesh.name="Tela de fondo con pliegues"; AssetDatabase.CreateAsset(mesh,path); return mesh;
        }
    }
}
