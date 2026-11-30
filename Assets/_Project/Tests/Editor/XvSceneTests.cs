using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class XvSceneTests
    {
        [SetUp]
        public void Setup() { EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); Physics.SyncTransforms(); }

        [Test]
        public void ExactTargetsAndBanquetModelsBelongToTheOfficialThirdContract()
        {
            Assert.That(Object.FindObjectsByType<TrashPickup>(),Has.Length.EqualTo(143));
            CleanableStain[] stains=Object.FindObjectsByType<CleanableStain>();
            Assert.That(stains,Has.Length.EqualTo(19));
            Assert.That(stains.Count(item=>item.RequiredTool==ToolKind.Sponge),Is.EqualTo(10));
            Assert.That(stains.Count(item=>item.RequiredTool==ToolKind.Mop),Is.EqualTo(9));
            Assert.That(stains.Select(item=>item.Identifier).Distinct().Count(),Is.EqualTo(19));
            CarryableFurniture[] chairs=Object.FindObjectsByType<CarryableFurniture>();
            Assert.That(chairs,Has.Length.EqualTo(88));
            Assert.That(chairs.Select(item=>item.Identifier).Distinct().Count(),Is.EqualTo(88));
            Assert.That(Object.FindObjectsByType<FurnitureStack>(),Is.Empty);
            foreach(CarryableFurniture chair in chairs)
            {
                string prefab=int.Parse(chair.Identifier.Substring("xv-silla-".Length))<=6?"SillaBanqueteXV.prefab":"SillaBanqueteXV_Acomodable.prefab";
                Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(chair),Is.EqualTo("Assets/_Project/Prefabs/Furniture/"+prefab));
                Assert.That(chair.GetComponentsInChildren<Collider>(),Has.Length.EqualTo(1));
                Assert.That(chair.GetComponent<Collider>(),Is.TypeOf<BoxCollider>());
                Assert.That(chair.Destination.gameObject.activeSelf,Is.False);
            }
            Assert.That(Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include),Has.Length.EqualTo(5));
            Transform[] confetti=Object.FindObjectsByType<Transform>().Where(item=>item.name=="Confeti de fiesta").ToArray();
            Assert.That(confetti,Has.Length.EqualTo(65));
            Assert.That(confetti.All(item=>item.GetComponentInParent<TrashPickup>()!=null),Is.True);
            MissionDefinition mission=Object.FindAnyObjectByType<MissionManager>().Definition;
            Assert.That(mission.Identifier,Is.EqualTo("contrato-03"));
            Assert.That(mission.ScenePath,Is.EqualTo(XvSceneGenerator.ScenePath));
            Assert.That(mission.CategoryWeights,Is.EqualTo(new Vector3(.4f,.4f,.2f)));
            Assert.That(mission.TheoreticalPayment,Is.EqualTo(1600));
            Assert.That(AssetDatabase.GetDependencies(XvSceneGenerator.ScenePath).Any(item=>item.Contains("/Models/Sillas/Meshy/") || item.Contains("SillaMonobloque")),Is.False);
        }

        [Test]
        public void FullSizeHallHasSixConnectedZonesAndContinuousExterior()
        {
            Transform[] transforms=Object.FindObjectsByType<Transform>();
            Transform floor=transforms.Single(item=>item.name=="Suelo principal 32 x 27");
            Assert.That(floor.localScale,Is.EqualTo(new Vector3(32f,.24f,27f)));
            Assert.That(transforms.Count(item=>item.name.StartsWith("ZONA ")),Is.EqualTo(6));
            Assert.That(transforms.Count(item=>item.name=="Fachada vecina"),Is.GreaterThanOrEqualTo(20));
            Assert.That(transforms.Count(item=>item.name.StartsWith("Mesa redonda de banquete ")),Is.EqualTo(6));
            Assert.That(RenderSettings.skybox,Is.Not.Null);
            Assert.That(RenderSettings.fog,Is.True);
            Transform terrain=transforms.Single(item=>item.name=="Terreno continuo 400 m");
            Camera camera=Object.FindAnyObjectByType<FirstPersonController>().GetComponentInChildren<Camera>();
            Assert.That(terrain.localScale.x*.5f,Is.GreaterThan(25f+camera.farClipPlane));
            Assert.That(RenderSettings.fogEndDistance,Is.LessThan(camera.farClipPlane));
            VerifyAccess();
        }

        [Test]
        public void AllTargetsRemainReachableAfterEveryChairIsPutInItsPlace()
        {
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                chair.transform.SetPositionAndRotation(chair.Destination.position,chair.Destination.rotation);
            Physics.SyncTransforms(); VerifyAccess(false);
        }

        [Test]
        public void OpeningGeneratorAgainDoesNotOverwriteExistingSceneOrFurniture()
        {
            string[] paths={XvSceneGenerator.ScenePath,XvSceneGenerator.ScenePath+".meta",XvSceneGenerator.DefinitionPath,"Assets/_Project/Prefabs/Furniture/SillaBanqueteXV.prefab"};
            var before=paths.ToDictionary(item=>item,File.ReadAllBytes);
            XvSceneGenerator.CreateOrOpen();
            foreach(var entry in before) CollectionAssert.AreEqual(entry.Value,File.ReadAllBytes(entry.Key),entry.Key);
        }

        private static void VerifyAccess(bool includeFurniture=true)
        {
            Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include).gameObject.SetActive(true);
            Physics.SyncTransforms(); List<Vector3> reached=Reachable();
            IEnumerable<Component> goals=Object.FindObjectsByType<TrashPickup>().Cast<Component>().Concat(Object.FindObjectsByType<CleanableStain>())
                .Concat(Object.FindObjectsByType<BonusPickup>()).Concat(includeFurniture?Object.FindObjectsByType<CarryableFurniture>():System.Array.Empty<CarryableFurniture>());
            foreach(Component goal in goals)
                Assert.That(reached.Any(foot=>Visible(foot,goal)),Is.True,"Objetivo inaccesible: "+goal.name+" "+goal.transform.position);
            if(includeFurniture)
                foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                {
                    Collider[] colliders=chair.GetComponentsInChildren<Collider>(); bool[] states=colliders.Select(item=>item.enabled).ToArray();
                    foreach(Collider collider in colliders) collider.enabled=false; Physics.SyncTransforms();
                    bool reachable=CanApproachDestination(reached,chair) || CanApproachDestination(Reachable(),chair);
                    for(int index=0;index<colliders.Length;index++) colliders[index].enabled=states[index]; Physics.SyncTransforms();
                    Assert.That(reachable,Is.True,"Destino sin aproximación al transportar: "+chair.Identifier);
                }
            foreach(Vector3 zone in new[]{new Vector3(0f,0f,-11f),new Vector3(-7.8f,0f,-.5f),new Vector3(0f,0f,2f),new Vector3(.8f,.45f,9.4f),new Vector3(12f,0f,7f),new Vector3(18f,0f,1.5f)})
                Assert.That(reached.Any(foot=>Vector3.Distance(foot,zone)<.65f),Is.True,"Zona desconectada: "+zone);
        }

        private static bool CanApproachDestination(List<Vector3> reached,CarryableFurniture chair)=>reached.Any(foot=>Vector3.Distance(foot,chair.Destination.position)>.78f && Vector3.Distance(foot,chair.Destination.position)<.99f &&
            !Physics.Linecast(foot+Vector3.up*1.62f,chair.Destination.position+Vector3.up*.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore));

        private static bool Visible(Vector3 foot,Component goal)
        {
            Vector3 origin=foot+Vector3.up*1.62f;
            Vector3 delta=goal.GetComponent<Collider>().bounds.center-origin;
            return delta.magnitude<=2.5f && Physics.Raycast(origin,delta.normalized,out RaycastHit hit,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.collider.transform.IsChildOf(goal.transform);
        }

        private static List<Vector3> Reachable()
        {
            const float step=.4f; const int width=106,depth=97;
            var free=new bool[width,depth]; var seen=new bool[width,depth]; var points=new Vector3[width,depth];
            Transform player=Object.FindAnyObjectByType<FirstPersonController>().transform;
            var hits=new RaycastHit[64]; var obstacles=new Collider[64];
            for(int x=0;x<width;x++) for(int z=0;z<depth;z++)
            {
                Vector3 point=new Vector3(-17.4f+x*step,0f,-23.4f+z*step);
                int count=Physics.RaycastNonAlloc(point+Vector3.up*2f,Vector3.down,hits,3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                float floor=float.NegativeInfinity;
                for(int hit=0;hit<count;hit++)
                {
                    string name=hits[hit].collider.name;
                    if(hits[hit].normal.y>.9f && (name=="Suelo principal 32 x 27" || name=="Base continua del recinto" || name=="Tarima principal" || name=="Escalón de escenario" || name=="Rampa de escenario"))
                        floor=Mathf.Max(floor,hits[hit].point.y);
                }
                if(float.IsNegativeInfinity(floor)) continue;
                point.y=floor+.035f; points[x,z]=point;
                count=Physics.OverlapCapsuleNonAlloc(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f,obstacles,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                free[x,z]=count<obstacles.Length;
                for(int index=0;index<count;index++) if(!obstacles[index].transform.IsChildOf(player)) free[x,z]=false;
            }
            var start=new Vector2Int(Mathf.RoundToInt((player.position.x+17.4f)/step),Mathf.RoundToInt((player.position.z+23.4f)/step));
            Assert.That(free[start.x,start.y],Is.True,"Acceso exterior bloqueado");
            var queue=new Queue<Vector2Int>(); var result=new List<Vector3>(); queue.Enqueue(start); seen[start.x,start.y]=true;
            Vector2Int[] directions={Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
            while(queue.Count>0)
            {
                Vector2Int current=queue.Dequeue(); result.Add(points[current.x,current.y]);
                foreach(Vector2Int direction in directions)
                {
                    Vector2Int next=current+direction;
                    if(next.x<0 || next.y<0 || next.x>=width || next.y>=depth || seen[next.x,next.y] || !free[next.x,next.y] || Mathf.Abs(points[current.x,current.y].y-points[next.x,next.y].y)>.251f) continue;
                    seen[next.x,next.y]=true; queue.Enqueue(next);
                }
            }
            return result;
        }
    }
}
