#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    [TestFixture("contrato-01")]
    [TestFixture("contrato-02")]
    [TestFixture("contrato-03")]
    public sealed class MissionCheckpointTests
    {
        private readonly string contract;
        private string directory;
        private InputTestFixture inputs;
        private CampaignSession session;
        private MissionManager mission;
        private BonusObjectives bonuses;
        private FirstPersonController player;
        private FurnitureCarryController carry;
        private MissionCheckpointWorld world;
        private CheckpointRepository repository;
        private Vector3 spawn;
        public MissionCheckpointTests(string id)=>contract=id;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
            string path=Path.Combine(directory,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\",\"trapeador-profesional\"]}");
            CampaignSession.SavePathOverride=path;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            Prepare(); repository=new CheckpointRepository(path,session.Progress.ProfileId);
        }
        private void Prepare()
        {
            mission=Object.FindAnyObjectByType<MissionManager>(); bonuses=Object.FindAnyObjectByType<BonusObjectives>();
            player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false; player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured());
            carry=player.GetComponent<FurnitureCarryController>(); spawn=player.transform.position; world=session.ActiveMission!=null?session.ActiveMission.World:new MissionCheckpointWorld(mission,bonuses);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(carry!=null) carry.Cancel(); if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("CheckpointCleanup")); yield return SceneManager.UnloadSceneAsync(active); yield return null;
            inputs.TearDown(); string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory,true);
        }
        [UnityTest]
        public IEnumerator ExactWorldSurvivesUnloadIncludingPartialMasksExtrasAndDroppedFurniture()
        {
            int collected=contract=="contrato-03"?70:3; foreach(TrashPickup trash in mission.Trash.Items.Take(collected)) Assert.That(trash.Interact(),Is.True);
            CleanableStain partial=mission.Stains.Items[0]; ToolDefinition tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(partial.RequiredTool,"Prueba parcial",1f,.12f);
            for(int frame=0;frame<8;frame++) partial.TryClean(tool,new Vector2(.24f,.71f),.08f); Object.Destroy(tool);
            int finished=contract=="contrato-03"?12:1;
            foreach(CleanableStain stain in mission.Stains.Items.Skip(1).Take(finished))
            {
                ToolDefinition full=ScriptableObject.CreateInstance<ToolDefinition>(); full.Configure(stain.RequiredTool,"Preparación de máscara terminada",1f,20f);
                Assert.That(stain.TryClean(full,Vector2.one*.5f,100f),Is.True); Object.Destroy(full);
            }
            Assert.That(partial.Progress,Is.GreaterThan(0f).And.LessThan(1f));
            int arranged=contract=="contrato-03"?35:1;
            foreach(CarryableFurniture chair in mission.Furniture.Items.Take(arranged)) { Assert.That(chair.Interact(),Is.True); Place(chair); }
            Teleport(spawn); CarryableFurniture dropped=mission.Furniture.Items[arranged]; Assert.That(dropped.Interact(),Is.True);
            Assert.That(carry.TryDropCurrent(),Is.True); yield return new WaitForSeconds(.5f); dropped.GetComponent<Rigidbody>().Sleep();
            Assert.That(bonuses.Items[0].Interact(),Is.True); player.GetComponent<ToolInventory>().Select(ToolKind.Mop); yield return null;
            byte[] mask=partial.RuntimeMask.GetRawTextureData<byte>().ToArray(); float progress=partial.Progress;
            MissionCheckpoint checkpoint=world.Capture(contract); var watch=System.Diagnostics.Stopwatch.StartNew();
            Assert.That(repository.TrySave(checkpoint,out string error),Is.True,error); watch.Stop(); TestContext.WriteLine("Checkpoint completo en ms: "+watch.Elapsed.TotalMilliseconds);
            yield return Reload(); CheckpointLoad loaded=repository.Load(contract); Assert.That(loaded.HasProgress,Is.True);
            Assert.That(world.Restore(loaded.Data,contract,out error),Is.True,error);
            Assert.That(mission.Trash.Collected,Is.EqualTo(collected)); Assert.That(mission.Trash.Items.Count(item=>!item.gameObject.activeSelf),Is.EqualTo(collected));
            Assert.That(mission.Stains.Cleaned,Is.EqualTo(finished)); Assert.That(mission.Furniture.Placed,Is.EqualTo(arranged)); Assert.That(bonuses.Collected,Is.EqualTo(1));
            CleanableStain restored=mission.Stains.Items.Single(item=>item.Identifier==partial.Identifier);
            CollectionAssert.AreEqual(mask,restored.RuntimeMask.GetRawTextureData<byte>().ToArray()); Assert.That(restored.Progress,Is.EqualTo(progress).Within(.000001f));
            FurnitureCheckpoint savedDrop=checkpoint.furniture.Single(item=>item.id==dropped.Identifier);
            CarryableFurniture restoredDrop=mission.Furniture.Items.Single(item=>item.Identifier==savedDrop.id);
            Assert.That(restoredDrop.GetComponent<Rigidbody>().isKinematic,Is.False); Assert.That(Vector3.Distance(restoredDrop.GetComponent<Rigidbody>().position,savedDrop.position),Is.LessThan(.001f));
            Assert.That(player.GetComponent<ToolInventory>().Selected.Kind,Is.EqualTo(ToolKind.Mop)); Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True);
            Assert.That(mission.IsCompleted,Is.False); Assert.That(Object.FindObjectsByType<ObjectiveHighlighter>()[0].Remaining(HighlightKind.Trash),Is.EqualTo(mission.Trash.Total-collected));
        }
        [UnityTest]
        public IEnumerator CarriedFurnitureAndPartialStackRestoreWithoutDoubleCounting()
        {
            FurnitureStack stack=Object.FindObjectsByType<FurnitureStack>().FirstOrDefault(); CarryableFurniture held;
            if(stack!=null)
            {
                foreach(CarryableFurniture chair in stack.Members.Take(2)) { Assert.That(chair.Interact(),Is.True); Place(chair); }
                held=stack.Members[2];
            }
            else { CarryableFurniture first=mission.Furniture.Items[0]; Assert.That(first.Interact(),Is.True); Place(first); held=mission.Furniture.Items[1]; }
            int arranged=mission.Furniture.Placed; string id=held.Identifier; Vector3 scale=held.transform.localScale;
            player.GetComponent<ToolInventory>().Select(ToolKind.Sponge); Assert.That(held.Interact(),Is.True);
            MissionCheckpoint checkpoint=world.Capture(contract); Assert.That(repository.TrySave(checkpoint,out string error),Is.True,error);
            yield return Reload(); Assert.That(world.Restore(repository.Load(contract).Data,contract,out error),Is.True,error);
            Assert.That(carry.Current.Identifier,Is.EqualTo(id)); Assert.That(carry.Current.GetComponentsInChildren<Collider>().All(item=>!item.enabled),Is.True);
            Assert.That(mission.Furniture.Placed,Is.EqualTo(arranged)); Assert.That(player.GetComponent<ToolInventory>().Selected.Kind,Is.EqualTo(ToolKind.Sponge));
            if(carry.Current.Stack!=null) Assert.That(carry.Current.Stack.Placed,Is.EqualTo(2));
            Assert.That(carry.Current.transform.localScale.x,Is.EqualTo(scale.x*(contract=="contrato-02"?.82f:contract=="contrato-03"?.78f:.42f)).Within(.0001f));
            Place(carry.Current); Assert.That(mission.Furniture.Placed,Is.EqualTo(arranged+1));
        }
        [UnityTest]
        public IEnumerator IncompatibleCheckpointDoesNotTouchWorldOrCollectedObjects()
        {
            MissionCheckpoint checkpoint=world.Capture(contract); checkpoint.signature="escena-distinta";
            Assert.That(world.Restore(checkpoint,contract,out string error),Is.False); Assert.That(error,Is.Not.Empty);
            Assert.That(mission.Trash.Collected,Is.Zero); Assert.That(mission.Furniture.Placed,Is.Zero); Assert.That(mission.Stains.Cleaned,Is.Zero);
            yield return null;
        }
        private IEnumerator Reload()
        {
            Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; Prepare();
        }
        private void Place(CarryableFurniture chair)
        {
            Vector3 target=chair.Destination.position;
            for(int x=-5;x<=5;x++) for(int z=-5;z<=5;z++)
            {
                Vector3 point=target+new Vector3(x*.18f,0f,z*.18f);
                float floor=Physics.RaycastAll(point+Vector3.up*2.5f,Vector3.down,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    .Where(hit=>hit.normal.y>.9f && hit.point.y<=target.y+.2f && hit.collider.GetComponentInParent<CarryableFurniture>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && !hit.collider.transform.IsChildOf(player.transform))
                    .Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f;
                if(Vector3.Distance(point,target)<.75f || Vector3.Distance(point,target)>.99f || Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f).Any(item=>!item.transform.IsChildOf(player.transform))) continue;
                Teleport(point); player.GetComponentInChildren<Camera>().transform.LookAt(target+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if(carry.TryPlaceCurrent()) return;
            }
            Assert.Fail("No se pudo preparar la silla "+chair.Identifier);
        }
        private void Teleport(Vector3 point)
        {
            CharacterController character=player.GetComponent<CharacterController>(); character.enabled=false; player.transform.position=point; character.enabled=true; Physics.SyncTransforms();
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
