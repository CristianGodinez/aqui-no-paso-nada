#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator GroupedPickupStackAndShadowInTheOfficialScene()
        {
            if(contract=="contrato-03")
            {
                Assert.That(player.GetComponent<TrashChainPickup>().Maximum,Is.EqualTo(3));
                var interactor=player.GetComponent<PlayerInteractor>(); bool found=false;
                foreach(TrashPickup primary in mission.Trash.Items.OrderByDescending(item=>mission.Trash.Items.Count(other=>Vector3.Distance(item.transform.position,other.transform.position)<1.1f)))
                {
                    AimTrash(primary); Vector3 origin=camera.transform.position;
                    int others=mission.Trash.Items.Count(item=>item!=primary && item.CanInteract && Vector3.Distance(item.transform.position,primary.transform.position)<=1.2f && item.GetComponentsInChildren<Collider>().Any(collider=>
                    {
                        Vector3 delta=collider.bounds.center-origin;
                        return collider.enabled && delta.magnitude<=3.3f && Vector3.Dot(camera.transform.forward,delta)>0f && Physics.Raycast(origin,delta.normalized,out RaycastHit hit,3.3f) && hit.collider.GetComponentInParent<TrashPickup>()==item;
                    }));
                    if(others<2) continue;
                    int before=mission.Trash.Collected; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
                    Assert.That(mission.Trash.Collected-before,Is.EqualTo(3));
                    Assert.That(polish.Pickup.LastCount,Is.EqualTo(3));
                    Assert.That(polish.Pickup.Confirmations,Is.EqualTo(1)); Assert.That(polish.Motion.PickupPulses,Is.EqualTo(1)); Capture("08_CadenaTresGrupos"); found=true; break;
                }
                Assert.That(found,Is.True,"Debe existir una recogida triple con grupos reales del salón.");
            }
            if(contract=="contrato-02")
            {
                FurnitureStack stack=Object.FindObjectsByType<FurnitureStack>().OrderBy(item=>item.Identifier).First();
                foreach(CarryableFurniture chair in stack.Members.Reverse())
                {
                    Assert.That(chair.Interact(),Is.True); ApproachDestination(chair); yield return null;
                    inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(chair.IsPlaced,Is.True);
                }
                Assert.That(stack.Placed,Is.EqualTo(5)); Assert.That(mission.Furniture.Placed,Is.EqualTo(5));
                Assert.That(Object.FindAnyObjectByType<FurniturePlacementFeedback>().Confirmations,Is.EqualTo(5)); Capture("08_PilaCincoSillas");
            }
            Vector3 stand=Vector3.zero; bool space=false;
            for(int x=-3;x<=3 && !space;x++) for(int z=-5;z<=1 && !space;z++)
            {
                Vector3 probe=new Vector3(x,.035f,z); if(!Free(probe)) continue;
                if(!Physics.Raycast(probe+Vector3.up*.1f,Vector3.down,.3f)) continue;
                stand=probe; space=true;
            }
            Assert.That(space,Is.True); Teleport(stand);
            Light sun=Object.FindObjectsByType<Light>().First(item=>item.type==LightType.Directional);
            Vector3 direction=Vector3.ProjectOnPlane(sun.transform.forward,Vector3.up).normalized;
            player.transform.rotation=Quaternion.LookRotation(direction); camera.transform.LookAt(stand+direction*1.8f);
            yield return null; Capture("09_SombraDePie");
            yield return CaptureConnectedShadow("12_SombraContinuaDePie");
            player.enabled=true; player.Configure(player.CameraPivot,mission.Activity); inputs.Press(keyboard.leftCtrlKey); yield return new WaitForSeconds(.5f);
            player.enabled=false; camera.transform.LookAt(stand+direction*.8f);
            Capture("10_SombraAgachado"); Assert.That(player.IsCrouching,Is.True);
            yield return CaptureConnectedShadow("13_SombraContinuaAgachado");
            Assert.That(Vector3.Angle(player.GetComponent<PlayerShadow>().Body.transform.up,Vector3.up),Is.LessThan(.01f));
            inputs.Release(keyboard.leftCtrlKey); player.enabled=false;
        }
    }
}
#endif
