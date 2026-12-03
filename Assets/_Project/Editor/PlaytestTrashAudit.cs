using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class PlaytestTrashAudit
    {
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PlaytestFixes/";
        [Serializable] public sealed class Entry
        {
            public string id,name;
            public Vector3 root,visible,approach,aim;
            public int renderers,colliders;
            public bool accessible;
        }
        [Serializable] public sealed class Report { public Entry[] items; }
        public static void InspectForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); Physics.SyncTransforms();
                var report=new Report{items=Object.FindObjectsByType<TrashPickup>().OrderBy(item=>item.Identifier).Select(Inspect).ToArray()};
                Directory.CreateDirectory(Evidence); File.WriteAllText(Evidence+"TrashAudit.json",JsonUtility.ToJson(report,true));
                foreach(Entry item in report.items.Where(item=>!item.accessible||item.renderers==0)) Debug.Log(item.id+" · "+item.name+" · visible="+item.renderers+" · accesible="+item.accessible+" · "+item.root);
                EditorApplication.Exit(0);
            }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        public static Entry Inspect(TrashPickup item)
        {
            Renderer[] parts=item.GetComponentsInChildren<Renderer>().Where(value=>value.enabled&&value.gameObject.activeInHierarchy).ToArray();
            Collider[] bodies=item.GetComponentsInChildren<Collider>().Where(value=>value.enabled&&value.gameObject.activeInHierarchy).ToArray();
            var result=new Entry{id=item.Identifier,name=item.name,root=item.transform.position,renderers=parts.Length,colliders=bodies.Length,visible=parts.Length>0?parts[0].bounds.center:item.transform.position};
            Vector3[] points=bodies.Select(body=>body.bounds.center).Concat(parts.Select(part=>part.bounds.center)).Append(item.InteractionPosition).ToArray();
            foreach(Vector3 target in points) for(int ring=0;ring<4;ring++) for(int angle=0;angle<32;angle++)
            {
                Vector3 foot=target+Quaternion.Euler(0f,angle*11.25f,0f)*Vector3.forward*(.65f+ring*.4f);
                RaycastHit[] floors=Physics.RaycastAll(new Vector3(foot.x,3.5f,foot.z),Vector3.down,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    .Where(hit=>hit.normal.y>.95f&&hit.point.y<.65f&&hit.collider.GetComponentInParent<TrashPickup>()==null).ToArray();
                foreach(var floor in floors)
                {
                    foot.y=floor.point.y+.035f;
                    if(Physics.CheckCapsule(foot+Vector3.up*.32f,foot+Vector3.up*1.48f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) continue;
                    Vector3 eye=foot+Vector3.up*1.6f,delta=target-eye;
                    if(delta.magnitude>2.5f) continue;
                    if(!Physics.Raycast(eye,delta.normalized,out RaycastHit hit,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.collider.GetComponentInParent<TrashPickup>()!=item) continue;
                    result.accessible=true; result.approach=foot; result.aim=target; return result;
                }
            }
            return result;
        }
    }
}
