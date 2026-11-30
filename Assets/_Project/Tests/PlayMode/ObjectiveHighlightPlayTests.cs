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
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class ObjectiveHighlightPlayTests
    {
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private string directory,path;
        private CampaignSession session;
        private FirstPersonController player;
        private ObjectiveHighlighter highlight;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory); path=Path.Combine(directory,"campaign.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\",\"trapeador-profesional\"]}");
            CampaignSession.SavePathOverride=path; EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; yield return null; session=CampaignSession.Current; session.EnterApp(); Assert.That(session.SaveFilePath,Is.EqualTo(path));
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("HighlightCleanup")); yield return SceneManager.UnloadSceneAsync(active);
            yield return null; inputs.TearDown(); string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }
        [UnityTest]
        public IEnumerator RWorksInEveryContractWithoutDecorationsOrSaveChanges()
        {
            int[,] counts={{16,7,2,3},{28,12,24,5},{143,19,88,5}};
            for(int level=0;level<3;level++)
            {
                yield return Enter("contrato-0"+(level+1));
                byte[] saved=File.ReadAllBytes(path); MissionProgress progress=Object.FindAnyObjectByType<MissionManager>().Progress;
                for(int kind=0;kind<4;kind++) Assert.That(highlight.Remaining((HighlightKind)kind),Is.EqualTo(counts[level,kind]));
                Assert.That(Object.FindObjectsByType<ObjectiveHighlighter>(),Has.Length.EqualTo(1));
                Assert.That(highlight.Targets.All(item=>item.Objective is TrashPickup || item.Objective is CleanableStain || item.Objective is CarryableFurniture || item.Objective is BonusPickup),Is.True);
                inputs.Press(keyboard.rKey); yield return null; inputs.Release(keyboard.rKey); yield return null;
                Assert.That(highlight.IsHighlighting,Is.True); Assert.That(Object.FindAnyObjectByType<ObjectiveHighlightHud>().Text.ToLowerInvariant(),Does.Contain("resaltado"));
                CollectionAssert.AreEqual(saved,File.ReadAllBytes(path)); Assert.That(Object.FindAnyObjectByType<MissionManager>().Progress.Fraction,Is.EqualTo(progress.Fraction));
                Assert.That(session.Progress.Balance,Is.EqualTo(1000));
                Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            }
        }
        [UnityTest]
        public IEnumerator CompletedTargetsDisappearImmediatelyAndPartialStainsKeepTheirMask()
        {
            yield return Enter("contrato-03"); Assert.That(highlight.TryHighlight(),Is.True);
            TrashPickup trash=Object.FindObjectsByType<TrashPickup>().First(item=>item.transform.Find("Grupo de restos recogibles")!=null); var trashView=highlighterView(trash);
            Assert.That(trashView.IsPending,Is.True); Assert.That(trash.Interact(),Is.True); Assert.That(trashView.IsPending,Is.False);
            Assert.That(trash.transform.Find("Grupo de restos recogibles").gameObject.activeInHierarchy,Is.False);
            CleanableStain stain=Object.FindAnyObjectByType<CleanableStain>(); var stainView=highlighterView(stain);
            Texture2D mask=stain.RuntimeMask; Material material=stain.GetComponent<Renderer>().sharedMaterial;
            var tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Prueba local",1f,.12f);
            Assert.That(stain.TryClean(tool,Vector2.one*.5f,.1f),Is.True); Assert.That(stainView.IsPending,Is.True); Assert.That(stain.Progress,Is.LessThan(1f));
            Assert.That(stainView.Objective.HighlightMask,Is.SameAs(mask)); Assert.That(stain.GetComponent<Renderer>().sharedMaterial,Is.SameAs(material));
            tool.Configure(stain.RequiredTool,"Completar estado de prueba",1f,10f); stain.TryClean(tool,Vector2.one*.5f,100f); Object.Destroy(tool);
            Assert.That(stainView.IsPending,Is.False);
            BonusPickup extra=Object.FindAnyObjectByType<BonusPickup>(); var extraView=highlighterView(extra);
            Assert.That(extra.Interact(),Is.True); Assert.That(extraView.IsPending,Is.False);
            CarryableFurniture chair=Object.FindObjectsByType<CarryableFurniture>().First(); var chairView=highlighterView(chair);
            Assert.That(chair.Interact(),Is.True); Assert.That(chairView.IsPending,Is.True); Place(chair);
            Assert.That(chair.IsPlaced,Is.True); Assert.That(chairView.IsPending,Is.False);
            Assert.That(highlight.Remaining(HighlightKind.Trash),Is.EqualTo(142)); Assert.That(highlight.Remaining(HighlightKind.Stain),Is.EqualTo(18));
            Assert.That(highlight.Remaining(HighlightKind.Furniture),Is.EqualTo(87)); Assert.That(highlight.Remaining(HighlightKind.Extra),Is.EqualTo(4));
        }
        [UnityTest]
        public IEnumerator DurationCooldownAndBlockedControlsAreEnforced()
        {
            yield return Enter("contrato-01"); PlayerActivityState activity=player.GetComponent<PlayerActivityState>();
            activity.SetGameplayBlocked(true); Assert.That(highlight.TryHighlight(),Is.False); activity.SetGameplayBlocked(false);
            Assert.That(highlight.TryHighlight(),Is.True); Assert.That(highlight.TryHighlight(),Is.False);
            yield return new WaitForSecondsRealtime(3.1f); Assert.That(highlight.IsHighlighting,Is.False); Assert.That(highlight.TryHighlight(),Is.False);
            Assert.That(Object.FindAnyObjectByType<ObjectiveHighlightHud>().Text,Does.Contain("Disponible en"));
            yield return new WaitForSecondsRealtime(highlight.CooldownRemaining+.1f); Assert.That(highlight.TryHighlight(),Is.True);
            activity.SetGameplayBlocked(true); Assert.That(highlight.TryHighlight(),Is.False);
        }
        [UnityTest]
        public IEnumerator FewRemainingHudAndCompletionStillUseActualMissionState()
        {
            yield return Enter("contrato-03");
            foreach(TrashPickup trash in Object.FindObjectsByType<TrashPickup>().Skip(2)) Assert.That(trash.Interact(),Is.True);
            foreach(BonusPickup extra in Object.FindObjectsByType<BonusPickup>().Skip(1)) Assert.That(extra.Interact(),Is.True);
            inputs.Press(keyboard.tabKey); yield return null; inputs.Release(keyboard.tabKey); yield return new WaitForSecondsRealtime(.25f);
            string text=Object.FindAnyObjectByType<MissionHud>().transform.Find("Panel de objetivos/Detalles del resaltado").GetComponent<TMPro.TMP_Text>().text;
            Assert.That(text,Does.Contain("Faltan 2 residuos")); Assert.That(text,Does.Contain("Falta 1 extra"));
            Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            var reloaded=new CampaignProgress(session.Catalog,new AquiNoPasoNada.Saving.JsonCampaignStore(path));
            Assert.That(reloaded.Balance,Is.EqualTo(1000)); Assert.That(reloaded.IsCompleted("contrato-03"),Is.False);
        }
        private ObjectiveHighlightView highlighterView(Component item)=>highlight.Targets.Single(view=>view.Objective.HighlightRoot==item.transform);
        private IEnumerator Enter(string contract)
        {
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false; player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured());
            highlight=Object.FindAnyObjectByType<ObjectiveHighlighter>(); Assert.That(highlight,Is.Not.Null); Assert.That(highlight.Targets.Count,Is.GreaterThan(0));
        }
        private void Place(CarryableFurniture chair)
        {
            for(int x=-5;x<=5;x++) for(int z=-5;z<=5;z++)
            {
                Vector3 point=chair.Destination.position+new Vector3(x*.18f,.023f,z*.18f); float distance=Vector3.Distance(point,chair.Destination.position);
                if(distance<.78f || distance>.98f || Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f).Any(item=>!item.transform.IsChildOf(player.transform))) continue;
                CharacterController controller=player.GetComponent<CharacterController>(); controller.enabled=false; player.transform.position=point; controller.enabled=true; Physics.SyncTransforms();
                player.GetComponentInChildren<Camera>().transform.LookAt(chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent()) return;
            }
            Assert.Fail("No se pudo colocar la silla.");
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
