using System;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class PartyTablewareLayout
    {
        private sealed class Item
        {
            internal TrashPickup pickup;
            internal Transform visual,plate,cup,cake,table;
            internal Vector3 original;
            internal System.Random random;
        }
        internal static void Apply()
        {
            Transform[] tables=UnityEngine.Object.FindObjectsByType<Transform>().Where(value=>value.name.StartsWith("Mesa redonda de banquete ")||value.name.StartsWith("Mesa redonda adicional ")).ToArray();
            var items=UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include).Where(value=>value.transform.Find("Vajilla_Visual")!=null).OrderBy(value=>value.Identifier).Select(value=>
            {
                Transform visual=value.transform.Find("Vajilla_Visual"),original=value.GetComponentsInChildren<Transform>(true).First(part=>part.name=="Plato con pastel abandonado"||part.name=="Plato de banquete");
                return new Item{pickup=value,visual=visual,plate=visual.Find("Plato con borde y cavidad"),cup=visual.Find("Vaso hueco de plástico"),cake=visual.Find("Rebanada con capas"),original=original.position,table=tables.OrderBy(table=>Flat(table.position-original.position).sqrMagnitude).First(),random=new System.Random(Seed(value.Identifier))};
            }).ToArray();
            var obstacles=UnityEngine.Object.FindObjectsByType<TrashPickup>().Where(value=>!items.Any(item=>item.pickup==value)).SelectMany(value=>value.GetComponentsInChildren<Renderer>()).Where(value=>value.enabled).Select(value=>value.bounds).ToArray();
            foreach(var group in items.GroupBy(item=>item.table)) Arrange(group.Key,group.ToArray(),obstacles);
            Physics.SyncTransforms();
        }
        private static void Arrange(Transform table,Item[] items,Bounds[] obstacles)
        {
            float surface=table.GetComponents<Collider>().Max(value=>value.bounds.max.y); Vector2 center=Flat(table.position); var plates=new List<Vector2>(); var cups=new List<Bounds>();
            Bounds[] occupied=obstacles.Where(value=>value.max.y>surface+.015f&&value.min.y<surface+.28f).ToArray();
            bool planned=false;
            for(int restart=0;restart<80&&!planned;restart++)
            {
                plates.Clear();
                foreach(Item item in items)
                {
                    Vector2 old=Flat(item.original)-center; float angle=Mathf.Atan2(old.y,old.x); bool found=false;
                    for(int attempt=0;attempt<250;attempt++)
                    {
                        float yaw=attempt<40?angle+Range(item.random,-.24f,.24f):Range(item.random,0f,Mathf.PI*2f),radius=Range(item.random,.73f,.83f);
                        Vector2 point=center+new Vector2(Mathf.Cos(yaw),Mathf.Sin(yaw))*radius;
                        if(plates.Any(other=>Vector2.Distance(other,point)<PartyTablewareAssets.PlateDiameter+.01f)||occupied.Any(bounds=>CircleBox(point,.20f,bounds))) continue;
                        plates.Add(point); found=true; break;
                    }
                    if(!found) break;
                }
                planned=plates.Count==items.Length;
            }
            if(!planned) throw new InvalidOperationException("No hay sitio para los platos de "+table.name);
            for(int slot=0;slot<items.Length;slot++)
            {
                Item item=items[slot]; Vector2 point=plates[slot];
                Vector3 scale=item.pickup.transform.lossyScale; item.visual.localScale=new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
                item.visual.SetPositionAndRotation(new Vector3(point.x,surface+.003f,point.y),Quaternion.Euler(0f,Range(item.random,0f,360f),0f));
                item.plate.localPosition=Vector3.zero; item.plate.localRotation=Quaternion.identity; item.plate.localScale=Vector3.one*(PartyTablewareAssets.PlateDiameter/.284f);
                if(item.cake!=null)
                {
                    item.cake.localPosition=new Vector3(Range(item.random,-.045f,-.025f),.011f,Range(item.random,-.045f,-.018f)); item.cake.localRotation=Quaternion.Euler(0f,Range(item.random,-150f,150f),0f);
                }
            }
            foreach(int index in Enumerable.Range(0,items.Length).OrderByDescending(value=>(value*3+Seed(table.name)%8)%8>=3))
            {
                Item item=items[index]; bool fallen=(index*3+Seed(table.name)%8)%8>=3; float tilt=fallen?Range(item.random,82f,88f):0f;
                item.cup.localScale=Vector3.one*(PartyTablewareAssets.CupHeight/.122f); item.cup.rotation=Quaternion.Euler(0f,Range(item.random,0f,360f),tilt);
                Bounds initial=RecipientesCampanaRevision.VisualBounds(item.cup.gameObject); bool found=false;
                for(int attempt=0;attempt<1600;attempt++)
                {
                    if(attempt%100==0) { item.cup.rotation=Quaternion.Euler(0f,Range(item.random,0f,360f),tilt); initial=RecipientesCampanaRevision.VisualBounds(item.cup.gameObject); }
                    float angle=Range(item.random,0f,Mathf.PI*2f),radius=Range(item.random,.27f,attempt<800?.47f:.70f); Vector2 point=Flat(item.visual.position)+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
                    var bounds=new Bounds(new Vector3(point.x,surface+.004f+initial.extents.y,point.y),initial.size);
                    if(!InsideTable(bounds,center)||plates.Any(plate=>CircleBox(plate,.20f,bounds))||cups.Any(other=>Overlap(other,bounds))||occupied.Any(other=>Overlap(other,bounds))) continue;
                    item.cup.position+=new Vector3(point.x-initial.center.x,surface+.004f-initial.min.y,point.y-initial.center.z); cups.Add(bounds); found=true; break;
                }
                if(!found) throw new InvalidOperationException("No hay sitio para el vaso de "+item.pickup.Identifier);
                Transform anchor=item.visual.Find("Punto de interacción"); if(anchor==null) { anchor=new GameObject("Punto de interacción").transform; anchor.SetParent(item.visual,false); }
                anchor.position=item.plate.GetComponent<Renderer>().bounds.center;
                var data=new SerializedObject(item.pickup); data.FindProperty("interactionAnchor").objectReferenceValue=anchor; data.ApplyModifiedPropertiesWithoutUndo();
                foreach(Transform part in new[]{item.visual,item.plate,item.cup,item.cake}) if(part!=null) PrefabUtility.RecordPrefabInstancePropertyModifications(part);
                PartyPropRevision.FitCollider(item.pickup,item.visual);
            }
        }
        internal static void FitColliders(TrashPickup pickup,Transform visual)
        {
            Transform plate=visual.Find("Plato con borde y cavidad"),cake=visual.Find("Rebanada con capas"),cup=visual.Find("Vaso hueco de plástico");
            Vector3[] points=new[]{plate,cake}.Where(part=>part!=null).SelectMany(part=>part.GetComponent<MeshFilter>().sharedMesh.vertices.Select(vertex=>pickup.transform.InverseTransformPoint(part.TransformPoint(vertex)))).ToArray();
            Bounds bounds=new Bounds(points[0],Vector3.zero); foreach(Vector3 point in points.Skip(1)) bounds.Encapsulate(point);
            BoxCollider original=pickup.GetComponent<BoxCollider>(); original.center=bounds.center; original.size=Vector3.Max(bounds.size,new Vector3(.045f,.035f,.045f)); PrefabUtility.RecordPrefabInstancePropertyModifications(original);
            var capsule=cup.GetComponent<CapsuleCollider>();
            if(capsule==null) { capsule=cup.gameObject.AddComponent<CapsuleCollider>(); }
            capsule.direction=1; capsule.center=Vector3.up*.061f; capsule.height=.122f; capsule.radius=.0335f; capsule.enabled=true; PrefabUtility.RecordPrefabInstancePropertyModifications(capsule);
        }
        private static bool InsideTable(Bounds box,Vector2 center)
        {
            foreach(float x in new[]{box.min.x,box.max.x}) foreach(float z in new[]{box.min.z,box.max.z}) if(Vector2.Distance(new Vector2(x,z),center)>1.035f) return false; return true;
        }
        private static bool CircleBox(Vector2 point,float radius,Bounds box)
        {
            Vector2 near=new Vector2(Mathf.Clamp(point.x,box.min.x,box.max.x),Mathf.Clamp(point.y,box.min.z,box.max.z)); return Vector2.Distance(point,near)<radius+.008f;
        }
        private static bool Overlap(Bounds first,Bounds second)=>first.min.x<second.max.x+.008f&&first.max.x>second.min.x-.008f&&first.min.z<second.max.z+.008f&&first.max.z>second.min.z-.008f;
        private static Vector2 Flat(Vector3 point)=>new Vector2(point.x,point.z);
        private static float Range(System.Random random,float min,float max)=>min+(max-min)*(float)random.NextDouble();
        private static int Seed(string value) { uint hash=2166136261; foreach(char c in value) hash=(hash^c)*16777619; return (int)(hash&0x7fffffff); }
    }
}
