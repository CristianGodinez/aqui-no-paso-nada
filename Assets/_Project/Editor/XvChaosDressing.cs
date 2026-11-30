using System;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.XvGeometry;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class XvChaosDressing
    {
        public const string RootName="Hito 4C.5 · Caos del salón";
        [MenuItem("Aqui No Paso Nada/Hito 4C.5/Aplicar caos y preparar resaltado")]
        public static void ApplyToOfficialScene()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); ApplyToLoadedScene();
        }
        public static void ApplyForBatch()
        {
            try { EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); ApplyToLoadedScene(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static bool ApplyToLoadedScene()
        {
            Scene scene=SceneManager.GetActiveScene(); if(scene.path!=XvSceneGenerator.ScenePath) throw new InvalidOperationException("Se requiere la escena oficial del contrato 3.");
            ObjectiveHighlightAssets.Ensure();
            Transform world=scene.GetRootGameObjects().Single(item=>item.name=="Salón Los XV · recinto y colonia").transform;
            bool changed=Create(world); changed=XvCompleteCleanupBuilder.Create(world) || changed; if(!changed) return false;
            EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo guardar el redressing.");
            AssetDatabase.SaveAssets(); return true;
        }
        internal static bool Create(Transform world)
        {
            if(world.Find(RootName)!=null) return false;
            ObjectiveHighlightAssets.Ensure();
            var chairs=world.GetComponentsInChildren<Transform>(true).Where(item=>item.name=="Silla con funda y moño").ToArray();
            for(int index=0;index<chairs.Length;index++)
            {
                Vector3 direction=chairs[index].localPosition.normalized;
                chairs[index].localPosition+=direction*(.12f+(index%3)*.10f);
                chairs[index].localRotation*=Quaternion.Euler(0f,(index%2==0?1f:-1f)*(12f+index%4*7f),0f);
            }
            world.GetComponentsInChildren<MeshRenderer>(true).Single(item=>item.name=="Límite de propiedad · portón").shadowCastingMode=ShadowCastingMode.Off;
            EnvironmentMeshBaker.RebuildMaterials(world,G.White,G.Rose,G.Gold);
            Transform root=Group(RootName,world);
            Tables(root); FallenChairs(root); WallClutter(root); Damage(root);
            EnvironmentMeshBaker.Bake(root,"Assets/_Project/Art/LosXV/CaosAgrupado");
            foreach(Transform batch in root.Cast<Transform>().Where(item=>item.name.StartsWith("Geometría agrupada")).ToArray()) batch.name=batch.name.Replace("Geometría agrupada","Caos agrupado");
            ExpandTrash(world.gameObject.scene); DressStains(world.gameObject.scene); Physics.SyncTransforms(); return true;
        }
        private static void Tables(Transform root)
        {
            Vector2[] centers={new Vector2(-11f,-10f),new Vector2(11f,-9.7f),new Vector2(11f,.5f),new Vector2(-6.4f,5.8f)};
            for(int index=0;index<centers.Length;index++)
            {
                Transform table=Group("Mesa redonda adicional "+(index+1),root); table.localPosition=new Vector3(centers[index].x,0f,centers[index].y);
                G.MeshObject("Mantel desbordado",table,XvFurnitureAssets.TableMesh(),index%2==0?G.Rose:G.White);
                BoxCollider collider=table.gameObject.AddComponent<BoxCollider>(); collider.center=Vector3.up*.38f; collider.size=new Vector3(2.12f,.76f,2.12f);
                G.Flowers(table,Vector3.up*.765f);
                for(int seat=0;seat<8;seat++)
                {
                    float angle=seat*Mathf.PI/4f+index*.13f; float radius=1.52f+seat%3*.18f;
                    Vector3 direction=new Vector3(Mathf.Sin(angle),0f,Mathf.Cos(angle));
                    XvFurnitureAssets.Chair(table,"Silla decorativa desacomodada",direction*radius,angle*Mathf.Rad2Deg+180f+(seat%2==0?30f:-24f));
                    Vector3 place=direction*(.45f+seat%3*.15f)+Vector3.up*.779f;
                    Cylinder("Plato con pastel abandonado",table,place,new Vector3(.27f,.008f,.27f),G.Ivory);
                    Box("Rebanada de pastel",table,place+Vector3.up*.06f,new Vector3(.10f,.10f,.13f),seat%2==0?G.Rose:G.Gold,false);
                    GameObject cup=Cylinder("Vaso tumbado en mesa",table,place+new Vector3(.14f,.05f,.1f),new Vector3(.07f,.08f,.07f),G.Glass);
                    cup.transform.localRotation=Quaternion.Euler(80f,seat*39f,0f);
                }
            }
        }
        private static void FallenChairs(Transform root)
        {
            Vector2[] positions={new Vector2(-14f,-2.5f),new Vector2(-14f,10f),new Vector2(-8f,9.4f),new Vector2(13.5f,-6.5f),new Vector2(14f,-2.3f),new Vector2(20f,10f),new Vector2(22f,-8f),new Vector2(18.2f,11.8f)};
            for(int index=0;index<positions.Length;index++)
            {
                GameObject chair=XvFurnitureAssets.Chair(root,"Silla decorativa caída",new Vector3(positions[index].x,0f,positions[index].y),index*61f);
                chair.transform.localRotation*=Quaternion.Euler(index%2==0?88f:0f,0f,index%2==0?0f:92f);
                Renderer[] renderers=chair.GetComponentsInChildren<Renderer>(); Bounds bounds=renderers[0].bounds; foreach(Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
                chair.transform.position+=Vector3.up*(.012f-bounds.min.y);
            }
        }
        private static void WallClutter(Transform root)
        {
            foreach(Vector3 point in new[]{new Vector3(-15f,0f,-8f),new Vector3(14.8f,0f,-11.5f),new Vector3(-14.8f,0f,11.5f),new Vector3(15f,0f,11.4f),new Vector3(23f,0f,10f)})
            {
                for(int index=0;index<3;index++)
                {
                    Vector3 position=point+new Vector3(index*.29f,.20f+index%2*.24f,index%2*.18f);
                    Box("Caja vacía de proveedor",root,position,new Vector3(.54f,.4f,.46f),G.Gold,false).transform.localRotation=Quaternion.Euler(0f,index*24f,0f);
                    Box("Solapa de cartón abierta",root,position+new Vector3(.28f,.22f,0f),new Vector3(.26f,.025f,.45f),G.Ivory,false).transform.localRotation=Quaternion.Euler(0f,index*24f,32f);
                }
                for(int index=0;index<5;index++)
                    Shape(PrimitiveType.Sphere,"Bolsa de adornos desmontados",root,point+new Vector3(index*.18f,.15f,-.45f),new Vector3(.24f,.3f,.28f),index%2==0?G.Rose:G.White);
            }
            for(int index=0;index<14;index++)
            {
                GameObject streamer=Box("Listón arrancado de pared",root,new Vector3(-15.82f,1.1f+(index%4)*.25f,-7f+index*.85f),new Vector3(.025f,.42f,.07f),index%2==0?G.Rose:G.Gold,false);
                streamer.transform.localRotation=Quaternion.Euler(index*19f,0f,15f);
            }
        }
        private static void Damage(Transform root)
        {
            G.Sign(root,"Rayón de invitados","NO ERA PIROTECNIA\nERA EL TÍO",new Vector3(-12f,2.5f,13.32f),new Vector2(4.7f,1.3f),3.5f);
            G.Sign(root,"Daño permanente de cocina","AQUÍ SOBREVIVIÓ LA PARED\nLO QUEMADO NO SALE TALLANDO",new Vector3(15.78f,2.2f,11.3f),new Vector2(3.4f,.9f),1.9f,new Vector3(0f,90f,0f));
            for(int index=0;index<7;index++)
                Shape(PrimitiveType.Sphere,"Daño chamuscado de pared",root,new Vector3(15.83f,.9f+index%3*.19f,11.1f+index*.13f),new Vector3(.025f,.42f,.38f),G.Dark);
        }
        private static void ExpandTrash(Scene scene)
        {
            TrashPickup[] trash=scene.GetRootGameObjects().SelectMany(item=>item.GetComponentsInChildren<TrashPickup>()).OrderBy(item=>item.name).ToArray();
            for(int index=0;index<trash.Length;index++)
            {
                var scraps=(GameObject)PrefabUtility.InstantiatePrefab(XvDebrisAssets.Get(index%4));
                scraps.name="Grupo de restos recogibles"; scraps.transform.SetParent(trash[index].transform,false); scraps.transform.localRotation=Quaternion.Euler(0f,index*47f,0f);
            }
        }
        private static void DressStains(Scene scene)
        {
            CleanableStain[] stains=scene.GetRootGameObjects().SelectMany(item=>item.GetComponentsInChildren<CleanableStain>()).OrderBy(item=>item.Identifier).ToArray();
            Material[] colors={G.Paint("SalsaCaosXV",new Color(.48f,.10f,.035f)),G.Paint("VomitoCaosXV",new Color(.32f,.39f,.08f)),G.Paint("GrasaCaosXV",new Color(.10f,.08f,.045f))};
            Material template=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/ManchaSuelo.mat");
            for(int index=0;index<colors.Length;index++)
            {
                Color tint=colors[index].color; string name=colors[index].name;
                EditorUtility.CopySerialized(template,colors[index]); colors[index].name=name; colors[index].color=tint; EditorUtility.SetDirty(colors[index]);
            }
            for(int index=0;index<stains.Length;index++)
            {
                CleanableStain stain=stains[index]; stain.GetComponent<MeshRenderer>().sharedMaterial=colors[index%3];
                stain.name="XV · "+new[]{"Salsa y comida","Vómito de fiesta","Grasa y bebida"}[index%3]+" "+(index+1).ToString("00");
                if(stain.Surface==StainSurface.Floor) stain.transform.localScale=Vector3.Scale(stain.transform.localScale,new Vector3(1.35f,1.35f,1f));
            }
        }
    }
}
