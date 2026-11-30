using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.XvGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class XvObjectivesBuilder
    {
        internal static readonly string[] BonusIds={"tiara","zapato","usb-fotografo","microfono","ramo"};
        internal static readonly string[] BonusNames={"Tiara de Valentina","Zapato perdido","USB del fotógrafo","Micrófono del maestro de ceremonias","Ramo extraviado"};

        internal static void LinkConfetti(Transform world,TrashPickup[] pickups)
        {
            Transform confetti=world.Find("ZONA 03 · Pista de baile/Confeti vinculado a residuos");
            var groups=new Transform[8];
            for(int index=0;index<groups.Length;index++) groups[index]=Group("Confeti recogible de pista",pickups[20+index].transform);
            int current=0;
            while(confetti.childCount>0) confetti.GetChild(0).SetParent(groups[current++%8],true);
            for(int index=0;index<groups.Length;index++)
                EnvironmentMeshBaker.Bake(groups[index],XvFurnitureAssets.Root+"/Confeti/Grupo"+(index+1));
            Object.DestroyImmediate(confetti.gameObject);
        }

        internal static TrashPickup[] Trash(TrashCounter counter)
        {
            Vector3[] positions={
                new Vector3(-8.2f,.825f,-10.25f),new Vector3(-5.8f,.825f,-10.65f),new Vector3(5.4f,.825f,-10.3f),new Vector3(-2f,.025f,-11f),new Vector3(2.4f,.025f,-9.7f),new Vector3(7.8f,.025f,-9.8f),
                new Vector3(-11.65f,.78f,-5.3f),new Vector3(-10.35f,.78f,-4.8f),new Vector3(-5.9f,.78f,-5.2f),new Vector3(-5f,.78f,-5f),new Vector3(-11.7f,.78f,.85f),new Vector3(-10.4f,.78f,1.1f),new Vector3(-11.7f,.78f,6.8f),new Vector3(-10.4f,.78f,7.2f),new Vector3(9.4f,.78f,-5.25f),new Vector3(10.65f,.78f,-4.8f),new Vector3(5.4f,.78f,1.3f),new Vector3(6.6f,.78f,1.7f),new Vector3(-8f,.025f,-1.8f),new Vector3(8.3f,.025f,-3f),
                new Vector3(-2f,.03f,0f),new Vector3(-.6f,.03f,-1f),new Vector3(1.2f,.03f,-.5f),new Vector3(2.7f,.03f,1f),new Vector3(-2.8f,.03f,3.5f),new Vector3(0f,.03f,4.8f),new Vector3(2.5f,.03f,4f),new Vector3(-1f,.03f,5.6f),
                new Vector3(-4.8f,.475f,9.3f),new Vector3(-1.6f,1.255f,11.1f),new Vector3(0f,.475f,9.3f),new Vector3(2f,.475f,10.2f),new Vector3(3.5f,.475f,12f),
                new Vector3(12.1f,.985f,10.2f),new Vector3(14f,.985f,10.2f),new Vector3(11.9f,.925f,12.2f),new Vector3(11.2f,.945f,4.1f),new Vector3(14.2f,.945f,4f),new Vector3(14.8f,.025f,6f),
                new Vector3(20.5f,.825f,-3f),new Vector3(20.8f,.825f,6.1f),new Vector3(18.7f,.025f,-5f)
            };
            string[] names={"botella","lata","lata","plato sucio","restos de comida"};
            Transform root=Group("42 residuos obligatorios · XV");
            var result=new TrashPickup[positions.Length];
            for(int index=0;index<result.Length;index++)
            {
                int kind=index%5;
                bool fallen=index==18 || index==27;
                string title=fallen?"globo y listón caído":names[kind];
                Transform item=Group($"xv-residuo-{index+1:00} · {title}",root);
                item.gameObject.SetActive(false); item.position=positions[index]; item.localRotation=Quaternion.Euler(0f,index*41f,0f);
                Vector3 size;
                if(fallen)
                {
                    Shape(PrimitiveType.Sphere,"Globo caído",item,new Vector3(0f,.15f,0f),new Vector3(.22f,.3f,.22f),G.Rose);
                    QuintaGeometry.Beam("Listón caído",item,new Vector3(0f,.025f,0f),new Vector3(.25f,.025f,.1f),.018f,G.Gold);
                    size=new Vector3(.4f,.32f,.4f);
                }
                else size=CarnitaPropBuilder.Trash(item,kind);
                BoxCollider collider=item.gameObject.AddComponent<BoxCollider>(); collider.center=Vector3.up*size.y*.5f; collider.size=size;
                result[index]=item.gameObject.AddComponent<TrashPickup>(); result[index].Configure(counter,title); item.gameObject.SetActive(true);
            }
            return result;
        }

        internal static CleanableStain[] Stains()
        {
            Vector3[] surfaces={new Vector3(5.2f,.826f,-10.5f),new Vector3(-11f,.778f,-5.5f),new Vector3(-5.5f,.778f,-5.5f),new Vector3(10f,.778f,-5.5f),new Vector3(-3.5f,1.258f,10.8f),new Vector3(11.8f,.928f,4.1f),new Vector3(13.2f,.928f,4.1f),new Vector3(21.5f,.826f,-3f),new Vector3(20.7f,.826f,6f)};
            Vector3[] floors={new Vector3(-3f,.018f,-11.4f),new Vector3(-8f,.018f,-5f),new Vector3(-8f,.018f,4.6f),new Vector3(-2.5f,.029f,1.2f),new Vector3(1.8f,.029f,0f),new Vector3(0f,.029f,3.5f),new Vector3(2.7f,.029f,5.1f),new Vector3(.2f,.465f,10f),new Vector3(12f,.018f,7.4f)};
            var result=new CleanableStain[18]; Transform root=Group("18 manchas · nueve superficies y nueve suelos");
            for(int index=0;index<result.Length;index++)
            {
                bool floor=index>=9;
                Vector2 size=floor?new Vector2(1.1f,.9f):index==4?new Vector2(.6f,.5f):new Vector2(.72f,.52f);
                Material material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/"+(floor?"ManchaSuelo":"ManchaMesa")+".mat");
                result[index]=CleaningSceneGenerator.CreateStain($"xv-mancha-{index+1:00}",floor?StainSurface.Floor:StainSurface.Furniture,
                    floor?ToolKind.Mop:ToolKind.Sponge,floor?floors[index-9]:surfaces[index],size,material,index+100);
                result[index].name=$"XV · {(floor?"Derrame de suelo":"Crema y bebida en superficie")} {index+1:00}";
                result[index].transform.SetParent(root,true);
            }
            return result;
        }

        internal static CarryableFurniture[] Chairs(FurnitureCarryController carrier)
        {
            Vector3[] starts={new Vector3(-3.5f,.012f,-8f),new Vector3(3.5f,.012f,-7f),new Vector3(-7f,.012f,2.4f),new Vector3(4.8f,.012f,6.5f),new Vector3(18f,.012f,-2f),new Vector3(19.5f,.012f,4.5f)};
            Transform root=Group("6 sillas de banquete y sus destinos");
            var result=new CarryableFurniture[6];
            Material marker=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/MissionH3/DestinoSillas.mat");
            for(int index=0;index<result.Length;index++)
            {
                Vector2 center=XvFurnitureAssets.TableCenters[index];
                GameObject target=XvFurnitureAssets.Chair(root,"Destino XV "+(index+1),new Vector3(center.x,.012f,center.y+1.66f),180f,false);
                foreach(Renderer renderer in target.GetComponentsInChildren<Renderer>())
                {
                    renderer.sharedMaterial=marker; renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=false;
                    renderer.gameObject.layer=2;
                }
                target.layer=2; target.SetActive(false);
                GameObject chair=XvFurnitureAssets.Chair(root,"Silla de banquete transportable "+(index+1),starts[index],index*57f-28f);
                chair.SetActive(false);
                result[index]=chair.AddComponent<CarryableFurniture>();
                result[index].Configure($"xv-silla-{index+1:00}",carrier,target.transform,target);
                var settings=new SerializedObject(result[index]); settings.FindProperty("displayName").stringValue="silla de banquete";
                settings.FindProperty("placementSize").vector3Value=new Vector3(.6f,1.09f,.62f); settings.ApplyModifiedPropertiesWithoutUndo();
                chair.SetActive(true);
            }
            return result;
        }

        internal static void Bonuses(BonusObjectives tracker)
        {
            Vector3[] positions={new Vector3(-7.9f,.825f,-10.25f),new Vector3(-3.4f,.465f,10.15f),new Vector3(6.1f,.985f,10.05f),new Vector3(5.9f,.985f,10.55f),new Vector3(21.4f,.825f,5.65f)};
            var items=new BonusPickup[5];
            for(int index=0;index<5;index++)
            {
                Transform item=Group("Extra XV · "+BonusNames[index],tracker.transform); item.position=positions[index];
                Vector3 size=BonusModel(item,index);
                BoxCollider collider=item.gameObject.AddComponent<BoxCollider>(); collider.size=size; collider.center=Vector3.up*size.y*.5f;
                items[index]=item.gameObject.AddComponent<BonusPickup>(); items[index].Configure(BonusIds[index],BonusNames[index],tracker);
            }
            tracker.Configure(items); tracker.name="Objetos perdidos de los XV"; tracker.gameObject.SetActive(false);
        }

        private static Vector3 BonusModel(Transform root,int kind)
        {
            if(kind==0)
            {
                Cylinder("Diadema dorada",root,new Vector3(0f,.025f,0f),new Vector3(.27f,.025f,.27f),G.Gold);
                for(int index=0;index<7;index++)
                {
                    float angle=(index*22f-66f)*Mathf.Deg2Rad;
                    Vector3 foot=new Vector3(Mathf.Sin(angle)*.13f,.04f,Mathf.Cos(angle)*.13f);
                    Vector3 tip=foot+Vector3.up*(.06f+.06f*(1f-Mathf.Abs(index-3)/3f));
                    QuintaGeometry.Beam("Punta de tiara",root,foot,tip,.018f,G.Gold);
                    Shape(PrimitiveType.Sphere,"Piedra rosa",root,tip,Vector3.one*.035f,G.Rose);
                }
                return new Vector3(.3f,.19f,.3f);
            }
            if(kind==1)
            {
                Shape(PrimitiveType.Sphere,"Zapato de fiesta",root,new Vector3(0f,.075f,.025f),new Vector3(.12f,.09f,.28f),G.Rose);
                Cylinder("Tacón",root,new Vector3(0f,.04f,-.08f),new Vector3(.025f,.04f,.025f),G.Gold);
                Shape(PrimitiveType.Sphere,"Hueco del zapato",root,new Vector3(0f,.12f,-.035f),new Vector3(.075f,.015f,.1f),G.Dark);
                return new Vector3(.16f,.14f,.32f);
            }
            if(kind==2)
            {
                Box("Memoria USB",root,new Vector3(0f,.016f,0f),new Vector3(.12f,.032f,.06f),G.Dark,false);
                Box("Conector USB",root,new Vector3(.08f,.016f,0f),new Vector3(.04f,.021f,.045f),G.Steel,false);
                return new Vector3(.22f,.04f,.09f);
            }
            if(kind==3)
            {
                GameObject handle=Cylinder("Mango de micrófono",root,new Vector3(0f,.05f,-.025f),new Vector3(.045f,.13f,.045f),G.Dark);
                handle.transform.localRotation=Quaternion.Euler(90f,0f,0f);
                Shape(PrimitiveType.Sphere,"Cabezal de micrófono",root,new Vector3(0f,.055f,.15f),new Vector3(.095f,.095f,.12f),G.Steel);
                return new Vector3(.13f,.12f,.43f);
            }
            for(int index=0;index<6;index++)
            {
                float angle=index*Mathf.PI/3f;
                Vector3 point=new Vector3(Mathf.Cos(angle)*.13f,.28f,Mathf.Sin(angle)*.13f);
                QuintaGeometry.Beam("Tallo del ramo",root,new Vector3(0f,.015f,0f),point,.02f,QuintaGeometry.Leaves);
                Shape(PrimitiveType.Sphere,"Flor del ramo",root,point,Vector3.one*.16f,index%2==0?G.Rose:G.White);
            }
            return new Vector3(.45f,.39f,.45f);
        }
    }
}
