using UnityEngine;
using UnityEngine.Rendering;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.XvGeometry;
using Q = AquiNoPasoNada.Editor.QuintaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class XvWorldBuilder
    {
        internal static Transform Create()
        {
            Transform root=Group("Salón Los XV · recinto y colonia");
            NeighborhoodBuilder.Create(root,new Bounds(new Vector3(4f,3f,-5f),new Vector3(48f,6f,40f)));
            Exterior(Group("Fachada y estacionamiento",root));
            Architecture(Group("Arquitectura del salón 32 x 27",root));
            Reception(Group("ZONA 01 · Recepción",root));
            Banquet(Group("ZONA 02 · Banquetes",root));
            Dance(Group("ZONA 03 · Pista de baile",root));
            Stage(Group("ZONA 04 · Escenario principal",root));
            Kitchen(Group("ZONA 05 · Cocina y servicio",root));
            Garden(Group("ZONA 06 · Jardín",root));
            XvFloorCorrection.PrepareGeometry(root);
            return root;
        }

        private static void Exterior(Transform root)
        {
            Box("Base continua del recinto",root,new Vector3(3.5f,-.15f,-4.5f),new Vector3(43f,.3f,39f),Q.Concrete);
            foreach(float side in new[]{-18f,25f}) Box("Barda perimetral",root,new Vector3(side,1.3f,-4.5f),new Vector3(.25f,2.6f,39f),G.Ivory);
            Box("Barda posterior",root,new Vector3(3.5f,1.3f,15f),new Vector3(43f,2.6f,.25f),G.Ivory);
            Box("Murete de acceso",root,new Vector3(3.5f,.4f,-24f),new Vector3(43f,.8f,.25f),G.PaleRose);
            for(int index=0;index<85;index++)
                Box("Reja de fachada exterior",root,new Vector3(-17.5f+index*.5f,1.45f,-24f),new Vector3(.035f,1.3f,.055f),G.Gold,false);
            GameObject boundary=Box("Límite de propiedad · portón",root,new Vector3(3.5f,1.4f,-24f),new Vector3(43f,2.8f,.12f),G.Gold);
            boundary.GetComponent<Renderer>().enabled=false;
            for(int index=0;index<7;index++)
                Box("Cajón de estacionamiento",root,new Vector3(-15f+index*4.3f,.012f,-20f),new Vector3(.07f,.015f,5.5f),G.White,false);
            Car(root,new Vector3(-10f,0f,-20f),G.PaleRose);
            Car(root,new Vector3(9f,0f,-20f),G.Dark);
            Box("Andador de bienvenida",root,new Vector3(0f,.012f,-18.2f),new Vector3(4f,.02f,9.5f),G.Tile,false);
            foreach(float side in new[]{-1f,1f})
            {
                Q.Pot(root,new Vector3(side*3.6f,0f,-15.5f));
                Q.Tree(root,new Vector3(side*14.5f,0f,-16.5f),4.5f);
                Cylinder("Columna de marquesina",root,new Vector3(side*3f,1.9f,-15.8f),new Vector3(.32f,1.9f,.32f),G.Ivory,true);
            }
            Box("Marquesina de acceso",root,new Vector3(0f,3.9f,-14.9f),new Vector3(7f,.22f,3.8f),G.Ivory,false);
            Box("Cenefa rosa de fachada",root,new Vector3(0f,4.25f,-13.7f),new Vector3(15f,1.4f,.25f),G.Rose,false);
            G.Sign(root,"Nombre exterior del salón","SALÓN LAS BUGAMBILIAS",new Vector3(0f,4.35f,-13.9f),new Vector2(13f,1f),6f);
            G.Sign(root,"Dirección del recinto","EVENTOS · XV AÑOS · 124",new Vector3(0f,3.92f,-16.9f),new Vector2(6f,.55f),2.6f);
        }

        private static void Car(Transform root,Vector3 position,Material paint)
        {
            Transform car=Group("Automóvil de invitados",root); car.localPosition=position;
            G.MeshObject("Carrocería de automóvil",car,XvFurnitureAssets.CarBody(),paint);
            G.MeshObject("Parabrisas inclinado",car,XvFurnitureAssets.CarCabin(),G.Glass);
            Box("Techo de automóvil",car,new Vector3(0f,1.50f,.015f),new Vector3(1.29f,.045f,1.23f),paint,false);
            foreach(float side in new[]{-1f,1f})
            {
                QuintaGeometry.Beam("Pilar de ventanilla",car,new Vector3(side*.745f,.87f,0f),new Vector3(side*.63f,1.5f,0f),.06f,paint);
                Shape(PrimitiveType.Sphere,"Faro delantero",car,new Vector3(side*.53f,.6f,-2f),new Vector3(.28f,.13f,.08f),G.White);
                Shape(PrimitiveType.Sphere,"Calavera trasera",car,new Vector3(side*.53f,.6f,2f),new Vector3(.28f,.13f,.08f),G.Rose);
            }
            Box("Parrilla frontal",car,new Vector3(0f,.5f,-2.04f),new Vector3(.65f,.15f,.04f),G.Dark,false);
            foreach(float x in new[]{-.84f,.84f}) foreach(float z in new[]{-1.2f,1.2f})
            {
                GameObject wheel=Cylinder("Rueda",car,new Vector3(x,.3f,z),new Vector3(.6f,.12f,.6f),G.Dark);
                wheel.transform.localRotation=Quaternion.Euler(0f,0f,90f);
                GameObject rim=Cylinder("Rin de rueda",car,new Vector3(Mathf.Sign(x)*.97f,.3f,z),new Vector3(.32f,.015f,.32f),G.Steel);
                rim.transform.localRotation=Quaternion.Euler(0f,0f,90f);
            }
            BoxCollider collider=car.gameObject.AddComponent<BoxCollider>(); collider.center=new Vector3(0f,.8f,0f); collider.size=new Vector3(1.8f,1.6f,4.1f);
        }

        private static void Architecture(Transform root)
        {
            Box("Suelo principal 32 x 27",root,new Vector3(0f,-.12f,0f),new Vector3(32f,.24f,27f),G.Tile);
            for(int x=-15;x<16;x+=2) Box("Junta de loseta",root,new Vector3(x,.008f,0f),new Vector3(.014f,.008f,27f),G.Ivory,false);
            for(int z=-13;z<14;z+=2) Box("Junta de loseta",root,new Vector3(0f,.008f,z),new Vector3(32f,.008f,.014f),G.Ivory,false);
            Box("Muro norte",root,new Vector3(0f,3.1f,13.5f),new Vector3(32f,6.2f,.24f),G.PaleRose);
            foreach(float x in new[]{-9f,9f})
            {
                Box("Fachada de acceso",root,new Vector3(x,1.6f,-13.5f),new Vector3(14f,3.2f,.25f),G.Ivory);
                Box("Cornisa de fachada",root,new Vector3(x,4.7f,-13.5f),new Vector3(14f,3f,.25f),G.PaleRose);
                Box("Ventanal frontal",root,new Vector3(x,2f,-13.66f),new Vector3(3.6f,1.6f,.035f),G.Glass,false);
            }
            Box("Dintel de puerta doble",root,new Vector3(0f,4.8f,-13.5f),new Vector3(4f,2.8f,.28f),G.Ivory);
            foreach(float side in new[]{-1f,1f})
            {
                Transform door=Group("Puerta doble abierta",root); door.localPosition=new Vector3(side*2f,0f,-13.5f); door.localRotation=Quaternion.Euler(0f,side*105f,0f);
                Box("Hoja de acceso",door,new Vector3(-side*.95f,1.65f,0f),new Vector3(1.9f,3.3f,.1f),G.Gold,false);
                Box("Cristal de acceso",door,new Vector3(-side*.95f,1.7f,-.065f),new Vector3(1.62f,2.8f,.025f),G.Glass,false);
            }
            Box("Muro oeste bajo ventanas",root,new Vector3(-16f,.6f,0f),new Vector3(.25f,1.2f,27f),G.Ivory);
            Box("Muro oeste superior",root,new Vector3(-16f,4.8f,0f),new Vector3(.25f,2.8f,27f),G.Ivory);
            for(int z=-12;z<=12;z+=6)
            {
                Box("Columna de ventanales",root,new Vector3(-16f,2.3f,z),new Vector3(.38f,2.2f,.34f),G.Gold);
                Box("Protección de ventana",root,new Vector3(-16f,2.2f,z+2.8f),new Vector3(.08f,.035f,5.3f),G.Gold,false);
            }
            Wall(root,16f,-13.5f,-8f); Wall(root,16f,-4.5f,0f); Wall(root,16f,3.5f,13.5f);
            foreach(float z in new[]{-6.25f,1.75f})
            {
                Box("Dintel de salida al jardín",root,new Vector3(16f,4.8f,z),new Vector3(.3f,2.8f,3.5f),G.Ivory);
                G.Flowers(root,new Vector3(15.6f,0f,z-1.8f),1.2f);
            }
            GameObject roof=Box("Techo alto del salón",root,new Vector3(0f,6.25f,0f),new Vector3(32.4f,.18f,27.4f),G.Ivory,false);
            roof.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
            for(int z=-10;z<=10;z+=5)
                Box("Viga ornamental",root,new Vector3(0f,5.9f,z),new Vector3(32f,.2f,.22f),G.Gold,false);
            foreach(Vector2 point in new[]{new Vector2(-10f,-5f),new Vector2(-10f,4f),new Vector2(0f,-5f),new Vector2(0f,4f),new Vector2(10f,-5f),new Vector2(10f,5f)})
                Chandelier(root,new Vector3(point.x,4.9f,point.y));
        }

        private static void Wall(Transform root,float x,float from,float to)
        {
            Box("Muro este con salidas",root,new Vector3(x,3.1f,(from+to)*.5f),new Vector3(.25f,6.2f,to-from),G.Ivory);
        }

        private static void Chandelier(Transform root,Vector3 position)
        {
            Cylinder("Aro de candelabro",root,position,new Vector3(1.1f,.035f,1.1f),G.Gold);
            QuintaGeometry.Beam("Suspensión",root,position,position+Vector3.up*1.2f,.04f,G.Gold);
            for(int index=0;index<6;index++)
            {
                float a=index*Mathf.PI/3f;
                Shape(PrimitiveType.Sphere,"Lámpara cálida",root,position+new Vector3(Mathf.Cos(a)*.48f,-.12f,Mathf.Sin(a)*.48f),Vector3.one*.16f,G.Light);
            }
            Transform lamp=Group("Luz funcional del salón",root); lamp.localPosition=position+Vector3.down*.8f;
            Light light=lamp.gameObject.AddComponent<Light>(); light.type=LightType.Point; light.range=11f; light.intensity=7f; light.color=new Color(1f,.85f,.72f); light.shadows=LightShadows.None;
        }

        private static void Reception(Transform root)
        {
            Box("Cartel de bienvenida",root,new Vector3(-4.5f,1.75f,-11.85f),new Vector3(2.1f,1.8f,.06f),G.White,false);
            G.Sign(root,"Bienvenida de XV","MIS XV\nVALENTINA",new Vector3(-4.5f,1.75f,-11.9f),new Vector2(2f,1.7f),3.5f);
            foreach(float side in new[]{-1f,1f})
                QuintaGeometry.Beam("Caballete de bienvenida",root,new Vector3(-4.5f+side*.75f,0f,-11.4f),new Vector3(-4.5f+side*.75f,1.2f,-11.85f),.05f,G.Gold);
            Q.FoldingTable(root,"Mesa de regalos",new Vector3(-7f,.77f,-10.6f),new Vector2(3.2f,1.2f),G.White);
            for(int index=0;index<5;index++)
            {
                Vector3 point=new Vector3(-8f+index*.5f,1f,-10.7f);
                Box("Regalo envuelto",root,point,new Vector3(.4f,.4f,.4f),index%2==0?G.Rose:G.Gold,false);
                Box("Listón de regalo",root,point+Vector3.forward*.21f,new Vector3(.045f,.42f,.015f),G.White,false);
            }
            Q.FoldingTable(root,"Recepción y libro de invitados",new Vector3(6f,.77f,-10.5f),new Vector2(2.6f,1.1f),G.White);
            Box("Libro de recuerdos",root,new Vector3(5.8f,.84f,-10.5f),new Vector3(.45f,.035f,.32f),G.Rose,false);
            G.Flowers(root,new Vector3(7f,.825f,-10.5f));
            G.BalloonArch(root,new Vector3(-3.8f,0f,-9.8f),1.2f);
            Box("Cartel de recepción",root,new Vector3(8.5f,1.8f,-11.96f),new Vector3(3.6f,1.2f,.06f),G.White,false);
            foreach(float side in new[]{-1f,1f})
                QuintaGeometry.Beam("Caballete de recepción",root,new Vector3(8.5f+side*1.25f,0f,-11.6f),new Vector3(8.5f+side*1.25f,1.3f,-11.96f),.05f,G.Gold);
            G.Sign(root,"Nota de organizadora","MARISOL DICE:\nEL DEPÓSITO NO SE DEVUELVE SOLO",new Vector3(8.5f,1.8f,-12f),new Vector2(3.5f,1.1f),2.2f);
        }

        private static void Banquet(Transform root)
        {
            for(int table=0;table<XvFurnitureAssets.TableCenters.Length;table++)
            {
                Vector2 center=XvFurnitureAssets.TableCenters[table];
                Transform group=Group("Mesa redonda de banquete "+(table+1),root); group.localPosition=new Vector3(center.x,0f,center.y);
                G.MeshObject("Mantel redondo con caída",group,XvFurnitureAssets.TableMesh(),table%2==0?G.White:G.Rose);
                BoxCollider collider=group.gameObject.AddComponent<BoxCollider>(); collider.center=Vector3.up*.38f; collider.size=new Vector3(2.12f,.76f,2.12f);
                G.Flowers(group,Vector3.up*.765f);
                for(int seat=0;seat<8;seat++)
                {
                    float angle=seat*Mathf.PI/4f;
                    Vector3 direction=new Vector3(Mathf.Sin(angle),0f,Mathf.Cos(angle));
                    if(!(seat==0 && table<6))
                        XvFurnitureAssets.Chair(group,"Silla con funda y moño",direction*1.66f,angle*Mathf.Rad2Deg+180f);
                    Vector3 place=direction*.78f+Vector3.up*.775f;
                    Cylinder("Plato de banquete",group,place,new Vector3(.29f,.008f,.29f),G.Ivory);
                    Cylinder("Copa de invitados",group,place+new Vector3(.15f,.09f,.11f),new Vector3(.085f,.09f,.085f),G.Glass);
                }
            }
        }

        private static void Dance(Transform root)
        {
            Box("Pista central 8 x 8",root,new Vector3(0f,.013f,2f),new Vector3(8f,.02f,8f),G.Dance,false);
            foreach(float side in new[]{-1f,1f})
            {
                Box("Cenefa de pista",root,new Vector3(side*3.95f,.028f,2f),new Vector3(.08f,.01f,8f),G.Gold,false);
                Box("Cenefa de pista",root,new Vector3(0f,.028f,2f+side*3.95f),new Vector3(8f,.01f,.08f),G.Gold,false);
            }
            Transform confettiRoot=Group("Confeti vinculado a residuos",root);
            for(int index=0;index<65;index++)
            {
                float x=-3.5f+(index*17%67)*.105f; float z=-1.5f+(index*23%61)*.115f;
                GameObject confetti=Box("Confeti de fiesta",confettiRoot,new Vector3(x,.027f,z),new Vector3(.075f,.004f,.035f),index%2==0?G.Rose:G.Gold,false);
                confetti.transform.localRotation=Quaternion.Euler(0f,index*37f,0f);
            }
            Q.FoldingTable(root,"Cabina de DJ",new Vector3(6f,.92f,10.3f),new Vector2(3f,1.1f),G.Dark);
            foreach(float side in new[]{-1f,1f})
            {
                Cylinder("Plato de tornamesa",root,new Vector3(6f+side*.72f,1.0f,10.3f),new Vector3(.52f,.025f,.52f),G.Steel);
                Box("Bocina profesional",root,new Vector3(6f+side*2.1f,1f,10.6f),new Vector3(.65f,2f,.65f),G.Dark);
                for(int cone=0;cone<2;cone++) Shape(PrimitiveType.Sphere,"Cono de bocina",root,new Vector3(6f+side*2.1f,.55f+cone*.8f,10.25f),new Vector3(.45f,.45f,.06f),G.Steel);
            }
            Box("Placa del DJ",root,new Vector3(6f,2.3f,13.08f),new Vector3(3.7f,1.35f,.06f),G.Dark,false);
            G.Sign(root,"Rótulo de pista","PISTA DE BAILE\nAQUÍ MURIÓ LA ELEGANCIA",new Vector3(6f,2.3f,13.03f),new Vector2(3.5f,1.2f),2.2f);
        }

        private static void Stage(Transform root)
        {
            Box("Tarima principal",root,new Vector3(-.5f,.225f,10.9f),new Vector3(11f,.45f,4.8f),G.Wood);
            for(int step=0;step<3;step++) Box("Escalón de escenario",root,new Vector3(2.6f,.075f+step*.075f,7.25f+step*.5f),new Vector3(1.8f,.15f+step*.15f,.5f),G.Ivory);
            float angle=Mathf.Atan2(.45f,3f)*Mathf.Rad2Deg;
            GameObject ramp=Box("Rampa de escenario",root,new Vector3(-.7f,.225f-.05f*Mathf.Cos(angle*Mathf.Deg2Rad),7f+.05f*Mathf.Sin(angle*Mathf.Deg2Rad)),
                new Vector3(3f,.1f,Mathf.Sqrt(9f+.45f*.45f)),G.Ivory);
            ramp.transform.localRotation=Quaternion.Euler(-angle,0f,0f);
            Box("Fondo de escenario",root,new Vector3(-.5f,2.1f,13.25f),new Vector3(11f,3.3f,.1f),G.Rose,false);
            for(int index=0;index<12;index++)
                G.MeshObject("Cortina con caída",root,XvFurnitureAssets.Curtain(),G.White).transform.localPosition=new Vector3(-5.5f+index*.9f,.5f,13.05f);
            G.Sign(root,"Letras grandes XV","XV",new Vector3(-.5f,2.9f,12.86f),new Vector2(6f,2.8f),24f);
            G.Sign(root,"Nombre de la quinceañera","VALENTINA",new Vector3(-.5f,1.65f,12.83f),new Vector2(5f,.7f),5f);
            Q.FoldingTable(root,"Mesa del pastel",new Vector3(-2.6f,1.2f,11.1f),new Vector2(2.5f,1.2f),G.White);
            for(int tier=0;tier<3;tier++)
                Cylinder("Pastel de tres pisos",root,new Vector3(-2.6f,1.4f+tier*.3f,11.1f),new Vector3(.95f-tier*.23f,.15f,.95f-tier*.23f),tier%2==0?G.White:G.Rose);
            G.Flowers(root,new Vector3(-5f,.46f,10f),1.8f); G.Flowers(root,new Vector3(4f,.46f,10f),1.8f);
            G.BalloonArch(root,new Vector3(2f,.45f,11.6f),1.25f);
            Box("Cartel del pastel",root,new Vector3(-2.6f,1.1f,10.49f),new Vector3(1.4f,.36f,.035f),G.Ivory,false);
            G.Sign(root,"Aviso del pastel","ZAPATO NO INCLUIDO",new Vector3(-2.6f,1.1f,10.46f),new Vector2(1.35f,.33f),1.05f);
        }

        private static void Kitchen(Transform root)
        {
            Box("División de cocina",root,new Vector3(8.8f,1.7f,10.6f),new Vector3(.18f,3.4f,5.8f),G.Ivory);
            Box("División de cocina baja",root,new Vector3(8.8f,1.7f,4.5f),new Vector3(.18f,3.4f,1.2f),G.Ivory);
            Box("Dintel de servicio",root,new Vector3(8.8f,3.2f,6.3f),new Vector3(.22f,.4f,2.4f),G.PaleRose);
            Box("Barra de pase",root,new Vector3(12.3f,.46f,4.1f),new Vector3(4.4f,.92f,.85f),G.Steel);
            Q.FoldingTable(root,"Preparación de cocina",new Vector3(13.4f,.92f,10.4f),new Vector2(4f,1.1f),G.Steel);
            Box("Mueble de fregadero",root,new Vector3(13.4f,.45f,12.5f),new Vector3(3.8f,.9f,1f),G.Steel);
            Box("Cubeta del fregadero",root,new Vector3(13.1f,.91f,12.5f),new Vector3(.75f,.025f,.65f),G.Dark,false);
            QuintaGeometry.Beam("Grifo",root,new Vector3(13.1f,.92f,12.8f),new Vector3(13.1f,1.3f,12.8f),.055f,G.Steel);
            QuintaGeometry.Beam("Salida del grifo",root,new Vector3(13.1f,1.3f,12.8f),new Vector3(13.1f,1.3f,12.5f),.055f,G.Steel);
            for(int index=0;index<3;index++) Box("Charola de cocina",root,new Vector3(12.1f+index*.95f,.985f,10.4f),new Vector3(.75f,.025f,.56f),G.Ivory,false);
            Box("Refrigerador de servicio",root,new Vector3(10f,1.1f,12.7f),new Vector3(1f,2.2f,.9f),G.White);
            Box("Separación del congelador",root,new Vector3(10f,1.55f,12.24f),new Vector3(.96f,.018f,.02f),G.Dark,false);
            foreach(float height in new[]{1.23f,1.82f}) Box("Manija de refrigerador",root,new Vector3(10.32f,height,12.20f),new Vector3(.045f,.24f,.045f),G.Steel,false);
            Cylinder("Sartén de servicio",root,new Vector3(14.8f,.992f,10.45f),new Vector3(.3f,.018f,.3f),G.Dark);
            QuintaGeometry.Beam("Mango de sartén",root,new Vector3(14.9f,.995f,10.45f),new Vector3(15.2f,.995f,10.45f),.04f,G.Dark);
            Shape(PrimitiveType.Sphere,"Cuchara de servir",root,new Vector3(13.8f,.985f,10.7f),new Vector3(.1f,.015f,.15f),G.Steel);
            QuintaGeometry.Beam("Mango de cuchara",root,new Vector3(13.8f,.985f,10.72f),new Vector3(13.8f,.985f,10.95f),.018f,G.Steel);
            Box("Repisa de almacenamiento",root,new Vector3(15.7f,1.6f,10.5f),new Vector3(.45f,.06f,3f),G.Steel,false);
            for(int index=0;index<3;index++) Cylinder("Recipiente de cocina",root,new Vector3(15.7f,1.78f,9.6f+index*.8f),new Vector3(.24f,.15f,.24f),G.Ivory);
            Cylinder("Contenedor de cocina",root,new Vector3(15f,.4f,7.6f),new Vector3(.7f,.4f,.7f),G.Dark,true);
            GameObject plaque=Box("Placa de cocina",root,new Vector3(8.73f,2.7f,6.3f),new Vector3(2.5f,.7f,.05f),G.Dark,false);
            plaque.transform.localRotation=Quaternion.Euler(0f,90f,0f);
            G.Sign(root,"Señal de cocina","COCINA · SERVICIO",new Vector3(8.65f,2.7f,6.3f),new Vector2(2.3f,.6f),2.5f,new Vector3(0f,90f,0f));
        }

        private static void Garden(Transform root)
        {
            Box("Piso de terraza jardín",root,new Vector3(20f,.006f,1f),new Vector3(8f,.012f,24f),G.Tile,false);
            for(int index=0;index<3;index++)
            {
                Q.Tree(root,new Vector3(23.5f,0f,-6f+index*7f),3.7f);
                Box("Jardinera perimetral",root,new Vector3(23.5f,.2f,-6f+index*7f),new Vector3(1.6f,.4f,2.4f),G.Ivory);
            }
            Q.FoldingTable(root,"Mesa auxiliar de jardín",new Vector3(21.3f,.77f,-3f),new Vector2(2.8f,1.1f),G.White);
            Q.FoldingTable(root,"Mesa de recuerdos",new Vector3(21.2f,.77f,6f),new Vector2(2.8f,1.1f),G.White);
            G.Flowers(root,new Vector3(22f,.825f,6f));
            for(int index=0;index<3;index++)
            {
                float z=-6f+index*6f;
                Box("Viga de pérgola",root,new Vector3(20.25f,3.2f,z),new Vector3(8.5f,.15f,.16f),G.Wood,false);
                Cylinder("Poste de pérgola",root,new Vector3(24.5f,1.6f,z),new Vector3(.15f,1.6f,.15f),G.Wood,true);
                for(int bulb=0;bulb<8;bulb++) Shape(PrimitiveType.Sphere,"Guirnalda de jardín",root,new Vector3(16.5f+bulb*.95f,3.04f,z),Vector3.one*.1f,G.Light);
            }
            G.Sign(root,"Nombre del jardín","JARDÍN DE LOS RECUERDOS\nY DE LO QUE NADIE RECUERDA",new Vector3(20f,2f,14.8f),new Vector2(5f,1.3f),2.5f);
        }
    }
}
