#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class ColoniaReviewTests
    {
        private const string PropsEvidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PropsRevision/";
        [UnityTest] public IEnumerator RevisedPropsKeepPreviousCheckpointsAndCanBeCollectedAtTheirVisiblePositions()
        {
            Directory.CreateDirectory(PropsEvidence); evidenceFolder=PropsEvidence; SetGameViewSize(1080); yield return null; yield return null;
            foreach(string contract in new[]{"contrato-02","contrato-01","contrato-03"})
            {
                var before=JsonUtility.FromJson<Before>(File.ReadAllText(Work+contract+"_Before.json")); string profile=CloneProfile(before.profile); yield return Enter(profile,contract);
                Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(before.signature)); Assert.That(mission.Stains.Items.Single(item=>item.Identifier==before.stain).CaptureCheckpoint().density,Is.EqualTo(before.mask));
                Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==before.furniture).IsPlaced,Is.True); Assert.That(mission.Trash.Items.Single(item=>item.Identifier==before.collected).IsCollected,Is.True);
                foreach(View view in before.views)
                {
                    var capsule=player.GetComponent<CharacterController>(); capsule.enabled=false; player.transform.SetPositionAndRotation(view.foot,view.body); capsule.enabled=true; camera.transform.SetPositionAndRotation(view.position,view.rotation); camera.fieldOfView=view.fov; yield return null; Capture(view.name+".png",1080);
                }
                var bags=mission.Trash.Items.Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).ToArray(); Assert.That(bags.Select(item=>item.Identifier),Is.EquivalentTo(before.snacks));
                TrashPickup pending=bags.First(item=>!item.IsCollected); AimTrash(pending); yield return null; Capture(contract+"_DoritosCerca.png",1080);
                ScreenCapture.CaptureScreenshot(PropsEvidence+contract+"_GameView_Doritos.png"); yield return null; yield return null;
                inputs.Press(keyboard.rKey); yield return null; inputs.Release(keyboard.rKey); yield return null;
                Assert.That(mission.GetComponent<ObjectiveHighlighter>().Targets.Single(item=>item.Objective.HighlightRoot==pending.transform).IsPending,Is.True); Capture(contract+"_DoritosR.png",1080);
                foreach(TrashPickup bag in bags.Where(item=>!item.IsCollected))
                {
                    AimTrash(bag); yield return null; int count=mission.Trash.Collected; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
                    Assert.That(bag.IsCollected,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(count+1)); Assert.That(bag.gameObject.activeSelf,Is.False); Assert.That(bag.Interact(),Is.False);
                }
                yield return new WaitForSeconds(3.2f);
                foreach(string name in new[]{"LataModeloEspecial_Visual","LaDesvelada_Visual"})
                {
                    TrashPickup item=mission.Trash.Items.First(value=>!value.IsCollected&&value.transform.Find(name)!=null); Transform model=item.transform.Find(name); Vector3 point=model.GetComponentInChildren<Renderer>().bounds.center;
                    Aim(item.transform,point,hit=>hit.collider.GetComponentInParent<TrashPickup>()==item); yield return null; Capture(contract+"_"+name+".png",1080);
                    int count=mission.Trash.Collected; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(item.IsCollected,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(count+1));
                }
                if(contract=="contrato-03")
                {
                    var plate=mission.Trash.Items.First(item=>!item.IsCollected&&item.transform.Find("Vajilla_Visual/Rebanada con capas")!=null);
                    Transform visual=plate.transform.Find("Vajilla_Visual"); Vector3 point=visual.GetComponentsInChildren<Renderer>().First().bounds.center;
                    Aim(plate.transform,point,hit=>hit.collider.GetComponentInParent<TrashPickup>()==plate); yield return null; Capture("Salon_VajillaPastel.png",1080);
                    ScreenCapture.CaptureScreenshot(PropsEvidence+"Salon_GameView_Vajilla.png"); yield return null; yield return null;
                    int count=mission.Trash.Collected; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(plate.IsCollected,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(count+1)); Assert.That(visual.gameObject.activeInHierarchy,Is.False);
                }
                inputs.Press(keyboard.digit2Key); yield return null; inputs.Release(keyboard.digit2Key); yield return null;
                var stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Sponge&&!item.IsCompleted); AimStain(stain); yield return null; float progress=stain.Progress;
                inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.07f); inputs.Release(mouse.leftButton); yield return null; Assert.That(stain.Progress,Is.GreaterThan(progress)); string stainId=stain.Identifier; var density=stain.CaptureCheckpoint().density;
                string[] collected=mission.Trash.Items.Where(item=>item.IsCollected).Select(item=>item.Identifier).ToArray(); Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null; Object.Destroy(session.gameObject); yield return null;
                yield return Enter(profile,contract); Assert.That(mission.Stains.Items.Single(item=>item.Identifier==stainId).CaptureCheckpoint().density,Is.EqualTo(density)); Assert.That(mission.Trash.Items.Where(item=>collected.Contains(item.Identifier)).All(item=>item.IsCollected&&!item.gameObject.activeSelf),Is.True);
                File.AppendAllText(PropsEvidence+"Review.txt",contract+": checkpoint anterior compatible, tres bolsas sobre mesas, R/E, latas/caguamas grandes, vajilla, máscara parcial y ausencia guardada.\n");
                Object.Destroy(session.gameObject); yield return null;
            }
        }
        [UnityTest] public IEnumerator BagChainUsesTheMovedVisualPositionAndOneConfirmation()
        {
            string profile=NewProfile(); File.WriteAllText(profile,File.ReadAllText(profile).Replace("\"esponja-reforzada\"","\"esponja-reforzada\",\"bolsa-reforzada\",\"bolsa-grande\",\"bolsa-industrial\"")); yield return Enter(profile,"contrato-01");
            var bags=mission.Trash.Items.Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).ToArray();
            var pair=bags.SelectMany(first=>bags.Where(second=>second!=first).Select(second=>new{first,second,distance=Vector3.Distance(first.InteractionPosition,second.InteractionPosition)})).OrderBy(item=>item.distance).First();
            var chain=player.GetComponent<TrashChainPickup>(); Assert.That(chain,Is.Not.Null); Assert.That(chain.Maximum,Is.EqualTo(3)); Assert.That(pair.distance,Is.LessThan(chain.Radius));
            AimTrash(pair.first); yield return null; int events=0,total=0; chain.Collected+=count=>{events++;total=count;};
            var previous=mission.Trash.Items.Where(item=>item.IsCollected).Select(item=>item.Identifier).ToArray(); Vector3 primary=pair.first.InteractionPosition;
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(events,Is.EqualTo(1)); Assert.That(total,Is.InRange(2,3)); Assert.That(pair.first.IsCollected,Is.True);
            foreach(var item in mission.Trash.Items.Where(item=>item.IsCollected&&!previous.Contains(item.Identifier)&&item!=pair.first)) Assert.That(Vector3.Distance(primary,item.InteractionPosition),Is.LessThanOrEqualTo(chain.Radius));
        }
    }
}
#endif
