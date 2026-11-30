using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class QuintaSceneTests
    {
        [SetUp]
        public void Open() { EditorSceneManager.OpenScene(QuintaRevisionGenerator.ScenePath); Physics.SyncTransforms(); }

        [Test]
        public void RevisionKeepsEveryObjectiveIdentifierAndUsesAnIndependentMission()
        {
            string[] trash=Object.FindObjectsByType<TrashPickup>().Select(item=>item.name).OrderBy(item=>item).ToArray();
            string[] stains=Object.FindObjectsByType<CleanableStain>().Select(item=>item.Identifier).OrderBy(item=>item).ToArray();
            string[] chairs=Object.FindObjectsByType<CarryableFurniture>().Select(item=>item.Identifier).OrderBy(item=>item).ToArray();
            string[] extras=Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include).Select(item=>item.Identifier).OrderBy(item=>item).ToArray();
            Assert.That(trash,Has.Length.EqualTo(28)); Assert.That(stains,Has.Length.EqualTo(12)); Assert.That(chairs,Has.Length.EqualTo(24)); Assert.That(extras,Has.Length.EqualTo(5));
            MissionDefinition data=Object.FindAnyObjectByType<MissionManager>().Definition;
            Assert.That(data.ScenePath,Is.EqualTo(QuintaRevisionGenerator.ScenePath)); Assert.That(data.TheoreticalPayment,Is.EqualTo(850));
            Assert.That(data.CategoryWeights,Is.EqualTo(new Vector3(.4f,.4f,.2f)));
            Transform ground=Object.FindObjectsByType<Transform>().Single(item=>item.name=="Suelo jugable 24 x 22");
            Assert.That(ground.localScale.x*ground.localScale.z,Is.EqualTo(528f));
            Assert.That(528f/(13.6f*12f),Is.GreaterThan(3f));
            EditorSceneManager.OpenScene(CarnitaSceneGenerator.ScenePath);
            CollectionAssert.AreEqual(trash,Object.FindObjectsByType<TrashPickup>().Select(item=>item.name).OrderBy(item=>item));
            CollectionAssert.AreEqual(stains,Object.FindObjectsByType<CleanableStain>().Select(item=>item.Identifier).OrderBy(item=>item));
            CollectionAssert.IsSubsetOf(Object.FindObjectsByType<CarryableFurniture>().Select(item=>item.Identifier).ToArray(),chairs);
            CollectionAssert.AreEqual(extras,Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include).Select(item=>item.Identifier).OrderBy(item=>item));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Definition,Is.Not.SameAs(data));
        }

        [Test]
        public void AllGoalsAndFiveZonesRemainConnectedBeforeAndAfterPlacingChairs()
        {
            Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include).gameObject.SetActive(true);
            Physics.SyncTransforms(); VerifyAccess();
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
            {
                Vector3 position = chair.Destination.position;
                if (chair.Stack != null) position = chair.Stack.transform.TransformPoint(chair.Stack.SlotOffset * chair.Stack.Members.ToList().IndexOf(chair));
                chair.transform.SetPositionAndRotation(position,chair.Destination.rotation);
            }
            Physics.SyncTransforms(); VerifyAccess(false);
        }

        [Test]
        public void ExteriorGroundSkyAndNeighborhoodPreventAnExposedLevelEdge()
        {
            Transform terrain=Object.FindObjectsByType<Transform>().Single(item=>item.name=="Terreno continuo 400 m");
            Camera camera=Object.FindAnyObjectByType<FirstPersonController>().GetComponentInChildren<Camera>();
            Assert.That(terrain.GetComponent<Collider>().bounds.extents.x,Is.GreaterThan(camera.farClipPlane+12f));
            Assert.That(terrain.GetComponent<Collider>().bounds.extents.z,Is.GreaterThan(camera.farClipPlane+11f));
            Assert.That(RenderSettings.skybox,Is.Not.Null); Assert.That(RenderSettings.sun,Is.Not.Null);
            Assert.That(RenderSettings.fogEndDistance,Is.LessThan(camera.farClipPlane));
            Assert.That(Object.FindObjectsByType<Transform>().Count(item=>item.name=="Fachada vecina"),Is.GreaterThanOrEqualTo(15));
            foreach(Vector3 position in new[]{new Vector3(0f,20f,-16f),new Vector3(20f,20f,0f),new Vector3(-20f,20f,0f),
                new Vector3(0f,20f,30f),new Vector3(-40f,20f,-35f),new Vector3(40f,20f,35f)})
                Assert.That(Physics.Raycast(position,Vector3.down,80f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore),Is.True,position.ToString());
            Assert.That(Object.FindObjectsByType<Transform>().Any(item=>item.name=="Tinaco doméstico"),Is.True);
            Assert.That(Object.FindObjectsByType<Transform>().Any(item=>item.name=="Lavadero de concreto"),Is.True);
        }

        [Test]
        public void OpeningRevisionPreservesScenesMetadataAndHistoricalDefinitions()
        {
            var paths=Directory.GetFiles("Assets/_Project/Scenes","*.unity").SelectMany(item=>new[]{item,item+".meta"})
                .Concat(new[]{CarnitaSceneGenerator.DefinitionPath,CarnitaSceneGenerator.DefinitionPath+".meta"}).ToDictionary(item=>item,File.ReadAllBytes);
            QuintaRevisionGenerator.CreateOrOpen();
            foreach(var item in paths) CollectionAssert.AreEqual(item.Value,File.ReadAllBytes(item.Key),item.Key);
        }

        private static void VerifyAccess(bool includeFurniture = true)
        {
            List<Vector3> reached=Reachable();
            IEnumerable<Component> goals=Object.FindObjectsByType<TrashPickup>().Cast<Component>().Concat(Object.FindObjectsByType<CleanableStain>())
                .Concat(includeFurniture ? Object.FindObjectsByType<CarryableFurniture>() : System.Array.Empty<CarryableFurniture>()).Concat(Object.FindObjectsByType<BonusPickup>());
            foreach(Component goal in goals)
                Assert.That(reached.Any(foot=>Visible(foot,goal)),Is.True,"Objetivo inaccesible: "+goal.name);
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>().Where(item => includeFurniture || item.Stack == null))
                Assert.That(reached.Any(foot=>Vector3.Distance(foot,chair.Destination.position)>.76f && Vector3.Distance(foot,chair.Destination.position)<.99f &&
                    (!Physics.Linecast(foot+Vector3.up*1.62f,chair.Destination.position+Vector3.up*.55f,out RaycastHit hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || hit.collider.transform.IsChildOf(chair.transform))),
                    Is.True,"Destino sin acceso: "+chair.Identifier);
            foreach(Vector3 point in new[]{new Vector3(6.3f,.035f,-8.4f),new Vector3(-3.5f,.035f,-6f),new Vector3(-2f,.035f,-.7f),
                new Vector3(-3.2f,.035f,5.4f),new Vector3(6.9f,.035f,5.1f),new Vector3(6.9f,.035f,1.5f)})
                Assert.That(reached.Any(foot=>Vector3.Distance(foot,point)<.4f),Is.True,"Zona sin conexión: "+point);
        }

        private static bool Visible(Vector3 foot,Component target)
        {
            if(target is CleanableStain stain)
            {
                for(int x=0;x<5;x++) for(int y=0;y<5;y++)
                {
                    Vector3 point=stain.transform.TransformPoint(new Vector3(-.42f+x*.21f,-.42f+y*.21f,0f)); Vector3 direction=point-foot-Vector3.up*1.62f;
                    if(direction.magnitude<=2.5f && Physics.Raycast(foot+Vector3.up*1.62f,direction.normalized,out RaycastHit contact,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&contact.collider.transform.IsChildOf(stain.transform)) return true;
                }
                return false;
            }
            Vector3 origin=foot+Vector3.up*1.62f; Vector3 delta=target.GetComponent<Collider>().bounds.center-origin;
            return delta.magnitude<=2.5f && Physics.Raycast(origin,delta.normalized,out RaycastHit hit,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.collider.transform.IsChildOf(target.transform);
        }

        private static List<Vector3> Reachable()
        {
            const int width=77,depth=71; const float step=.3f;
            var free=new bool[width,depth]; var seen=new bool[width,depth]; var buffer=new Collider[64];
            Transform player=Object.FindAnyObjectByType<FirstPersonController>().transform;
            Vector3 Position(int x,int z)=>new Vector3(-11.4f+x*step,.035f,-10.5f+z*step);
            for(int x=0;x<width;x++)
            for(int z=0;z<depth;z++)
            {
                Vector3 foot=Position(x,z); int count=Physics.OverlapCapsuleNonAlloc(foot+Vector3.up*.3f,foot+Vector3.up*1.5f,.3f,buffer,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                free[x,z]=count<buffer.Length;
                for(int i=0;i<count;i++) if(!buffer[i].transform.IsChildOf(player)) free[x,z]=false;
            }
            var start=new Vector2Int(Mathf.RoundToInt((player.position.x+11.4f)/step),Mathf.RoundToInt((player.position.z+10.5f)/step));
            Assert.That(free[start.x,start.y],Is.True,"Entrada bloqueada");
            var queue=new Queue<Vector2Int>(); var result=new List<Vector3>(); queue.Enqueue(start); seen[start.x,start.y]=true;
            Vector2Int[] directions={Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
            while(queue.Count>0)
            {
                Vector2Int p=queue.Dequeue(); result.Add(Position(p.x,p.y));
                foreach(Vector2Int direction in directions)
                {
                    Vector2Int next=p+direction;
                    if(next.x<0 || next.y<0 || next.x>=width || next.y>=depth || seen[next.x,next.y] || !free[next.x,next.y]) continue;
                    seen[next.x,next.y]=true; queue.Enqueue(next);
                }
            }
            return result;
        }
    }
}
