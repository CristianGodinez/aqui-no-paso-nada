using System;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static partial class PartyPropRevision
    {
        private static void PlaceSnacks(TrashPickup[] bags)
        {
            if(bags.Length==0) return;
            bool apartment=SceneManager.GetActiveScene().name==ColoniaAssetPipeline.Scenes[0],quinta=SceneManager.GetActiveScene().name==ColoniaAssetPipeline.Scenes[1];
            string[] names=apartment?new[]{"Mesa de centro","Mesa comedor"}:quinta?new[]{"Mesa plegable principal","Mesa plegable de invitados","Mesa de bebidas de terraza · cubierta"}:new[]{"Mesa redonda de banquete 1","Mesa redonda de banquete 2","Mesa redonda de banquete 3"};
            Transform[] tables=names.Select(name=>UnityEngine.Object.FindObjectsByType<Transform>().Single(item=>item.name==name)).ToArray(); var reserved=new List<Bounds>();
            var obstacles=UnityEngine.Object.FindObjectsByType<TrashPickup>().Where(item=>!bags.Contains(item)).SelectMany(item=>item.GetComponentsInChildren<Renderer>()).Where(item=>item.enabled).Select(item=>item.bounds)
                .Concat(UnityEngine.Object.FindObjectsByType<Campaign.BonusPickup>(FindObjectsInactive.Include).SelectMany(item=>item.GetComponentsInChildren<Renderer>(true)).Where(item=>item.enabled).Select(item=>item.bounds))
                .Concat(apartment?Enumerable.Empty<Bounds>():UnityEngine.Object.FindObjectsByType<CleanableStain>().Select(item=>new Bounds(item.GetComponent<Renderer>().bounds.center,new Vector3(.03f,.025f,.03f)))).ToArray();
            for(int index=0;index<bags.Length;index++)
            {
                TrashPickup bag=bags[index]; Transform visual=bag.transform.Find("BolsaPapas_Visual");
                visual.rotation=Quaternion.Euler(-90f,index==2?180f:0f,0f); Bounds initial=RecipientesCampanaRevision.VisualBounds(visual.gameObject); bool placed=false;
                foreach(Transform table in tables.Skip(index%tables.Length).Concat(tables.Take(index%tables.Length)))
                {
                    Collider[] supports=table.GetComponents<Collider>().Where(item=>item.enabled).ToArray(); if(supports.Length==0) continue;
                    Bounds area=supports[0].bounds; foreach(Collider collider in supports.Skip(1)) area.Encapsulate(collider.bounds);
                    foreach(Vector2 offset in Enumerable.Range(-4,9).SelectMany(x=>Enumerable.Range(-4,9).Select(z=>new Vector2(x,z))).OrderBy(value=>value.sqrMagnitude))
                    {
                        Vector3 point=area.center+new Vector3(offset.x*.13f,0f,offset.y*.13f); point.y=area.max.y+.004f;
                        var footprint=new Bounds(point+Vector3.up*initial.extents.y,initial.size+new Vector3(.045f,0f,.045f));
                        if(footprint.min.x<area.min.x+.035f||footprint.max.x>area.max.x-.035f||footprint.min.z<area.min.z+.035f||footprint.max.z>area.max.z-.035f) continue;
                        if(!Physics.RaycastAll(point+Vector3.up*.05f,Vector3.down,.15f).Any(hit=>supports.Contains(hit.collider)&&hit.normal.y>.95f)) continue;
                        if(obstacles.Any(bounds=>Intersects(footprint,bounds))||reserved.Any(bounds=>Intersects(footprint,bounds))) continue;
                        Vector3 delta=point-new Vector3(initial.center.x,initial.min.y,initial.center.z); visual.position+=delta;
                        foreach(Transform child in bag.transform) if(child.name.Contains("Confeti recogible")) child.position+=delta;
                        reserved.Add(footprint); placed=true; break;
                    }
                    if(placed) break;
                }
                if(!placed) throw new InvalidOperationException("No hay una zona de mesa libre para "+bag.name);
                Transform anchor=visual.Find("Punto de interacción"); if(anchor==null) { anchor=new GameObject("Punto de interacción").transform; anchor.SetParent(visual,false); }
                anchor.position=RecipientesCampanaRevision.VisualBounds(visual.gameObject).center;
                var data=new SerializedObject(bag); data.FindProperty("interactionAnchor").objectReferenceValue=anchor; data.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual); FitCollider(bag,visual);
            }
        }
        private static bool Intersects(Bounds first,Bounds second)
        {
            if(first.min.y>second.max.y+.025f || first.max.y<second.min.y-.025f) return false;
            return first.min.x<second.max.x+.015f&&first.max.x>second.min.x-.015f&&first.min.z<second.max.z+.015f&&first.max.z>second.min.z-.015f;
        }
    }
}
