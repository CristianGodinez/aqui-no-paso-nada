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
    public sealed class Hito5ACompatibilityTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Logs/Hito5A/";
        private readonly string contract;
        private InputTestFixture inputs;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        public Hito5ACompatibilityTests(string id)=>contract=id;
        private string Baseline=>Evidence+contract+"-before.json";
        [Serializable] private sealed class BaselineData
        {
            public string profile,signature,collected,pending,placed,mask;
            public float progress;
            public int trash,stains,furniture;
        }
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1f; inputs=new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene previous=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("Hito5ACleanup-"+Guid.NewGuid().ToString("N"))); yield return SceneManager.UnloadSceneAsync(previous); yield return null;
            Time.timeScale=1f; inputs.TearDown();
        }
        private IEnumerator Enter(string profile)
        {
            CampaignSession.SavePathOverride=profile;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; Assert.That(session.SaveFilePath,Is.EqualTo(profile)); session.EnterApp(); Assert.That(session.StartContract(contract),Is.True);
            yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured());
            Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
        }
        [Explicit("Ejecutar antes de integrar el arte para conservar un checkpoint anterior real.")]
        [UnityTest] public IEnumerator RecordBeforeVisualChanges()
        {
            Assert.That(File.Exists(Baseline),Is.False,"El checkpoint anterior ya existe; se conserva como evidencia y no se sobrescribe.");
            Directory.CreateDirectory(Evidence);
            string folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Hito5A-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); string profile=Path.Combine(folder,"company.json");
            File.WriteAllText(profile,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\"]}");
            yield return Enter(profile);
            Assert.That(mission.Trash.Items.Any(item=>item.transform.Find("LaDesvelada_Visual")!=null),Is.False,"La captura anterior solo es válida antes de instalar el arte.");
            TrashPickup[] bottles=mission.Trash.Items.Where(item=>item.name.ToLowerInvariant().Contains("botella")).ToArray();
            if(bottles.Length<2) bottles=mission.Trash.Items.Take(2).ToArray();
            Assert.That(bottles.Length,Is.GreaterThanOrEqualTo(2)); Assert.That(bottles[0].Interact(),Is.True);
            var stain=mission.Stains.Items[0]; var tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Pincel de prueba",1f,.12f);
            for(int pass=0;pass<8;pass++) stain.TryClean(tool,new Vector2(.24f,.71f),.08f); Object.Destroy(tool);
            Assert.That(stain.Progress,Is.GreaterThan(0f).And.LessThan(1f));
            CarryableFurniture chair=mission.Furniture.Items[0]; Assert.That(chair.Interact(),Is.True); Place(chair); yield return null;
            Assert.That(session.SaveCurrentMission(),Is.True,session.LastError);
            MissionCheckpoint saved=session.Checkpoints.Load(contract).Data;
            var data=new BaselineData{profile=profile,signature=saved.signature,collected=bottles[0].Identifier,pending=bottles[1].Identifier,placed=chair.Identifier,
                mask=saved.stains[0].mask,progress=stain.Progress,trash=mission.Trash.Total,stains=mission.Stains.Total,furniture=mission.Furniture.Total};
            File.WriteAllText(Baseline,JsonUtility.ToJson(data,true));
            TestContext.WriteLine("Checkpoint anterior: "+profile+" · huella "+saved.signature);
        }
        [UnityTest] public IEnumerator LoadCheckpointCreatedBeforeVisualChanges()
        {
            if(!File.Exists(Baseline)) Assert.Ignore("Requiere los checkpoints temporales capturados antes de instalar el arte; no se recrean después de la integración.");
            var before=JsonUtility.FromJson<BaselineData>(File.ReadAllText(Baseline));
            if(!File.Exists(before.profile)) Assert.Ignore("El perfil histórico temporal ya no existe; no se fabrica un checkpoint anterior después de cambiar el arte.");
            yield return Enter(before.profile);
            Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(before.signature));
            Assert.That(mission.Trash.Total,Is.EqualTo(before.trash)); Assert.That(mission.Stains.Total,Is.EqualTo(before.stains)); Assert.That(mission.Furniture.Total,Is.EqualTo(before.furniture));
            TrashPickup collected=mission.Trash.Items.Single(item=>item.Identifier==before.collected),pending=mission.Trash.Items.Single(item=>item.Identifier==before.pending);
            Assert.That(collected.IsCollected,Is.True); Assert.That(collected.gameObject.activeSelf,Is.False); Assert.That(collected.GetComponentsInChildren<Renderer>().Any(item=>item.enabled&&item.gameObject.activeInHierarchy),Is.False);
            Assert.That(pending.IsCollected,Is.False); Assert.That(pending.gameObject.activeSelf,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(1));
            Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==before.placed).IsPlaced,Is.True); Assert.That(mission.Furniture.Placed,Is.EqualTo(1));
            var stain=mission.Stains.Items[0]; Assert.That(stain.Progress,Is.EqualTo(before.progress).Within(.000001f));
            Assert.That(stain.CaptureCheckpoint().density,Is.EqualTo(CheckpointMaskCodec.Decode(before.mask,stain.MaskResolution)));
            Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True); Assert.That(session.Progress.Claim("contrato-01").Success,Is.False);
            var highlighter=mission.GetComponent<ObjectiveHighlighter>(); Assert.That(highlighter.TryHighlight(),Is.True);
            Assert.That(highlighter.Targets.Any(item=>item.Objective.HighlightRoot==pending.transform && item.IsPending),Is.True);
            Assert.That(highlighter.Targets.Any(item=>item.Objective.HighlightRoot==collected.transform && item.IsPending),Is.False);
            Assert.That(pending.Interact(),Is.True); Assert.That(pending.gameObject.activeSelf,Is.False); Assert.That(mission.Trash.Collected,Is.EqualTo(2));
            TestContext.WriteLine("Restaurado sin cambiar huella, máscara exacta, botella pendiente recogible y economía íntegra: "+contract);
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
                CharacterController character=player.GetComponent<CharacterController>(); character.enabled=false; player.transform.position=point; character.enabled=true; Physics.SyncTransforms();
                player.GetComponentInChildren<Camera>().transform.LookAt(target+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent()) return;
            }
            Assert.Fail("No se pudo colocar "+chair.Identifier);
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
