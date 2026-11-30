using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class XvCompleteCleanupBuilder
    {
        public const string RootName="Todo el desorden es ordenable · XV";
        public const int TrashTotal=143,StainTotal=19,FurnitureTotal=88;
        [MenuItem("Aqui No Paso Nada/Hito 4C.5/Convertir todo el desorden en objetivos")]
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
            Transform world=scene.GetRootGameObjects().Single(item=>item.name=="Salón Los XV · recinto y colonia").transform;
            bool changed=Create(world); if(!changed) return false;
            EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo guardar la limpieza completa.");
            AssetDatabase.SaveAssets(); return true;
        }
        internal static bool Create(Transform world)
        {
            Scene scene=world.gameObject.scene;
            bool fitted=FitRoundTables(world); if(scene.GetRootGameObjects().Any(item=>item.name==RootName)) return fitted;
            Transform dressing=world.Find(XvChaosDressing.RootName); if(dressing==null) throw new InvalidOperationException("Primero se requiere el dressing del salón.");
            Transform stageTable=dressing.Cast<Transform>().Single(item=>item.name=="Mesa redonda adicional 4");
            Vector3 tablePosition=stageTable.localPosition; tablePosition.z=5.8f; stageTable.localPosition=tablePosition;
            Transform root=new GameObject(RootName).transform;
            ConvertChairs(world,root); ConvertTrash(world,dressing,root); ConvertSoot(dressing,root); RebuildStaticWorld(world);
            DescribeContract(); Physics.SyncTransforms(); return true;
        }
        private static bool FitRoundTables(Transform world)
        {
            bool changed=false;
            Vector3[] sizes={new Vector3(1.48f,.76f,1.48f),new Vector3(2.12f,.76f,1.1f),new Vector3(1.1f,.76f,2.12f)};
            foreach(Transform table in world.GetComponentsInChildren<Transform>(true).Where(item=>item.name.StartsWith("Mesa redonda de banquete ") || item.name.StartsWith("Mesa redonda adicional ")))
            {
                BoxCollider[] colliders=table.GetComponents<BoxCollider>();
                if(colliders.Length==3 && Enumerable.Range(0,3).All(index=>colliders[index].size==sizes[index] && colliders[index].center==Vector3.up*.38f)) continue;
                if(colliders.Length!=1 && colliders.Length!=3) throw new InvalidOperationException("La mesa requiere su collider original o tres cajas ajustadas.");
                for(int index=0;index<3;index++)
                {
                    BoxCollider collider=index<colliders.Length?colliders[index]:table.gameObject.AddComponent<BoxCollider>();
                    collider.center=Vector3.up*.38f; collider.size=sizes[index];
                }
                changed=true;
            }
            return changed;
        }
        private static void ConvertChairs(Transform world,Transform root)
        {
            FurnitureCarryController carrier=Object.FindAnyObjectByType<FurnitureCarryController>(); FurnitureCounter counter=Object.FindAnyObjectByType<FurnitureCounter>();
            var all=counter.Items.ToList();
            Transform[] originals=world.GetComponentsInChildren<Transform>(true).Where(item=>item.name=="Silla con funda y moño" || item.name=="Silla decorativa desacomodada" || item.name=="Silla decorativa caída").ToArray();
            GameObject prefab=XvOrderableChairAssets.Get(); Material markerMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/MissionH3/DestinoSillas.mat");
            int fallen=0;
            foreach(Transform original in originals)
            {
                bool onFloor=original.name=="Silla decorativa caída"; Vector3 destination; Quaternion rotation;
                if(onFloor)
                {
                    destination=new Vector3(17f+fallen*.9f,.012f,13.7f); fallen++; rotation=Quaternion.Euler(0f,180f,0f);
                }
                else
                {
                    Vector3 direction=new Vector3(original.localPosition.x,0f,original.localPosition.z).normalized;
                    destination=original.parent.TransformPoint(direction*1.66f); destination.y=.012f;
                    rotation=original.parent.rotation*Quaternion.LookRotation(-direction);
                }
                int number=all.Count+1;
                GameObject marker=(GameObject)PrefabUtility.InstantiatePrefab(prefab); marker.name="Destino XV "+number; marker.transform.SetParent(root,false);
                marker.transform.SetPositionAndRotation(destination,rotation); Object.DestroyImmediate(marker.GetComponent<BoxCollider>());
                foreach(Renderer renderer in marker.GetComponentsInChildren<Renderer>()) { renderer.sharedMaterial=markerMaterial; renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=false; renderer.gameObject.layer=2; }
                marker.layer=2; marker.SetActive(false);
                GameObject chair=(GameObject)PrefabUtility.InstantiatePrefab(prefab); chair.SetActive(false); chair.name=onFloor?"Silla caída acomodable "+number:"Silla de banquete acomodable "+number;
                chair.transform.SetParent(root,false); chair.transform.SetPositionAndRotation(original.position,original.rotation); chair.transform.localScale=original.lossyScale;
                CarryableFurniture target=chair.AddComponent<CarryableFurniture>(); target.Configure($"xv-silla-{number:00}",carrier,marker.transform,marker);
                var settings=new SerializedObject(target); settings.FindProperty("displayName").stringValue="silla de banquete"; settings.FindProperty("placementSize").vector3Value=new Vector3(.6f,1.09f,.62f); settings.ApplyModifiedPropertiesWithoutUndo();
                all.Add(target); Object.DestroyImmediate(original.gameObject); chair.SetActive(true);
            }
            if(all.Count!=FurnitureTotal || fallen!=8) throw new InvalidOperationException("La conversión requiere 88 sillas, incluidas ocho caídas.");
            counter.Configure(all.ToArray());
        }
        private static void ConvertTrash(Transform world,Transform dressing,Transform root)
        {
            TrashCounter counter=Object.FindAnyObjectByType<TrashCounter>();
            var all=Object.FindObjectsByType<TrashPickup>().ToList();
            foreach(Transform table in dressing.Cast<Transform>().Where(item=>item.name.StartsWith("Mesa redonda adicional")).ToArray())
            {
                Transform[] plates=table.Cast<Transform>().Where(item=>item.name=="Plato con pastel abandonado").ToArray();
                Transform[] cakes=table.Cast<Transform>().Where(item=>item.name=="Rebanada de pastel").ToArray();
                Transform[] cups=table.Cast<Transform>().Where(item=>item.name=="Vaso tumbado en mesa").ToArray();
                for(int index=0;index<plates.Length;index++) all.Add(Pickup(root,new[]{plates[index],cakes[index],cups[index]},counter,"plato, vaso y restos de pastel",all.Count+1));
            }
            foreach(Transform table in world.GetComponentsInChildren<Transform>(true).Where(item=>item.name.StartsWith("Mesa redonda de banquete ")).ToArray())
            {
                Transform[] plates=table.Cast<Transform>().Where(item=>item.name=="Plato de banquete").ToArray();
                Transform[] cups=table.Cast<Transform>().Where(item=>item.name=="Copa de invitados").ToArray();
                for(int index=0;index<plates.Length;index++) all.Add(Pickup(root,new[]{plates[index],cups[index]},counter,"vajilla y vaso usados",all.Count+1));
            }
            Transform[] boxes=dressing.Cast<Transform>().Where(item=>item.name=="Caja vacía de proveedor").ToArray();
            Transform[] flaps=dressing.Cast<Transform>().Where(item=>item.name=="Solapa de cartón abierta").ToArray();
            Transform[] bags=dressing.Cast<Transform>().Where(item=>item.name=="Bolsa de adornos desmontados").ToArray();
            for(int pile=0;pile<5;pile++) all.Add(Pickup(root,boxes.Skip(pile*3).Take(3).Concat(flaps.Skip(pile*3).Take(3)).Concat(bags.Skip(pile*5).Take(5)).ToArray(),counter,"cajas y bolsas de adornos",all.Count+1));
            foreach(Transform ribbon in dressing.Cast<Transform>().Where(item=>item.name=="Listón arrancado de pared").ToArray()) all.Add(Pickup(root,new[]{ribbon},counter,"listón arrancado",all.Count+1));
            foreach(Transform sign in dressing.Cast<Transform>().Where(item=>item.name=="Rayón de invitados" || item.name=="Daño permanente de cocina").ToArray())
            {
                if(sign.name=="Daño permanente de cocina") sign.GetComponent<TMP_Text>().text="EL TÍO NO SABE\nAPAGAR LA PARRILLA";
                all.Add(Pickup(root,new[]{sign},counter,"cartel improvisado",all.Count+1));
            }
            if(all.Count!=TrashTotal) throw new InvalidOperationException("Se requieren 143 grupos recogibles."); counter.Configure(all.ToArray());
        }
        private static TrashPickup Pickup(Transform root,Transform[] parts,TrashCounter counter,string title,int number)
        {
            Canvas.ForceUpdateCanvases();
            foreach(TMP_Text text in parts.SelectMany(item=>item.GetComponentsInChildren<TMP_Text>())) text.ForceMeshUpdate();
            Renderer[] renderers=parts.SelectMany(item=>item.GetComponentsInChildren<Renderer>(true)).ToArray();
            Bounds bounds=renderers[0].bounds; foreach(Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            var group=new GameObject($"xv-residuo-{number:00} · {title}"); group.SetActive(false); group.transform.SetParent(root,false);
            group.transform.position=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            foreach(Transform part in parts) part.SetParent(group.transform,true);
            foreach(MeshRenderer renderer in renderers.OfType<MeshRenderer>()) renderer.enabled=true;
            BoxCollider collider=group.AddComponent<BoxCollider>(); collider.center=bounds.center-group.transform.position; collider.size=Vector3.Max(bounds.size,new Vector3(.045f,.045f,.045f));
            TrashPickup pickup=group.AddComponent<TrashPickup>(); pickup.Configure(counter,title); group.SetActive(true); return pickup;
        }
        private static void ConvertSoot(Transform dressing,Transform root)
        {
            foreach(Transform mark in dressing.Cast<Transform>().Where(item=>item.name=="Daño chamuscado de pared").ToArray()) Object.DestroyImmediate(mark.gameObject);
            StainCounter counter=Object.FindAnyObjectByType<StainCounter>(); var all=counter.Items.ToList();
            Material material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LosXV/GrasaCaosXV.mat");
            CleanableStain soot=CleaningSceneGenerator.CreateStain("xv-mancha-19",StainSurface.Furniture,ToolKind.Sponge,new Vector3(15.83f,1.45f,8.1f),new Vector2(1.35f,1.1f),material,139);
            soot.name="XV · Hollín limpiable de cocina"; soot.transform.SetParent(root,true); soot.transform.rotation=Quaternion.Euler(0f,90f,0f); all.Add(soot);
            if(all.Count!=StainTotal) throw new InvalidOperationException("Se requieren 19 manchas."); counter.Configure(all.ToArray());
        }
        private static void RebuildStaticWorld(Transform world)
        {
            foreach(MeshFilter batch in world.GetComponentsInChildren<MeshFilter>(true).Where(item=>item.name.StartsWith("Geometría agrupada") || item.name.StartsWith("Caos agrupado")).ToArray()) Object.DestroyImmediate(batch.gameObject);
            foreach(MeshRenderer renderer in world.GetComponentsInChildren<MeshRenderer>(true))
                if(renderer.shadowCastingMode!=ShadowCastingMode.Off && renderer.GetComponent<TMP_Text>()==null) renderer.enabled=true;
            EnvironmentMeshBaker.Bake(world,"Assets/_Project/Art/LosXV/EntornoAgrupado");
        }
        private static void DescribeContract()
        {
            ContractDefinition contract=AssetDatabase.LoadAssetAtPath<ContractDefinition>("Assets/_Project/ScriptableObjects/Campaign/Contrato03.asset");
            var settings=new SerializedObject(contract); settings.FindProperty("description").stringValue="Una fiesta fuera de control: 143 grupos de residuos y vajilla usada, 19 manchas y 88 sillas por acomodar. Todo el desorden se recoge, se limpia o se devuelve a su lugar.";
            settings.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
