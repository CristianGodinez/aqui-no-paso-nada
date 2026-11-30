#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class ColoniaReviewTests
    {
        [UnityTest] public IEnumerator MeshyTreeAndVariedDishesPreservePreviousCheckpointsAndPartPickup()
        {
            evidenceFolder="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TreeTableware/"; Directory.CreateDirectory(evidenceFolder); SetGameViewSize(1080); yield return null; yield return null;
            foreach(string contract in new[]{"contrato-02","contrato-01","contrato-03"})
            {
                var before=JsonUtility.FromJson<Before>(File.ReadAllText(Work+contract+"_Before.json")); string profile=CloneProfile(before.profile); yield return Enter(profile,contract);
                Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(before.signature)); Assert.That(mission.Stains.Items.Single(item=>item.Identifier==before.stain).CaptureCheckpoint().density,Is.EqualTo(before.mask));
                Assert.That(mission.Trash.Items.Single(item=>item.Identifier==before.collected).IsCollected,Is.True); Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==before.furniture).IsPlaced,Is.True);
                foreach(View view in before.views)
                {
                    var controller=player.GetComponent<CharacterController>(); controller.enabled=false; player.transform.SetPositionAndRotation(view.foot,view.body); controller.enabled=true; camera.transform.SetPositionAndRotation(view.position,view.rotation); camera.fieldOfView=view.fov; yield return null; Capture(view.name+".png",1080);
                }
                Assert.That(GameObject.Find("Árboles Meshy · colonia").transform.childCount,Is.GreaterThan(0));
                if(contract=="contrato-02")
                {
                    SetFoot(new Vector3(6.5f,.035f,1.2f)); camera.transform.LookAt(new Vector3(9.6f,2.4f,.1f)); yield return null; Capture("Quinta_ArbolMeshy.png",1080);
                }
                if(contract=="contrato-03")
                {
                    foreach(string name in new[]{"Mesa redonda adicional 1","Mesa redonda de banquete 1"})
                    {
                        Transform table=GameObject.Find(name).transform; SetFoot(table.position+new Vector3(0f,.035f,-2.4f)); camera.transform.LookAt(table.position+Vector3.up*.82f); yield return null;
                        Capture(name.Contains("adicional")?"Salon_PastelDesorden.png":"Salon_ProporcionCerveza.png",1080);
                        ScreenCapture.CaptureScreenshot(evidenceFolder+(name.Contains("adicional")?"GameView_Pastel.png":"GameView_Proporciones.png")); yield return null; yield return null;
                    }
                    var goals=mission.Trash.Items.Where(item=>!item.IsCollected&&item.transform.Find("Vajilla_Visual")!=null).ToArray(); Assert.That(goals.Length,Is.EqualTo(80));
                    string[] picked=new string[3]; int index=0;
                    foreach(bool fallen in new[]{true,false})
                    {
                        var goal=goals.First(item=>!item.IsCollected&&(Mathf.Abs(Vector3.Dot(item.transform.Find("Vajilla_Visual/Vaso hueco de plástico").up,Vector3.up))<.2f)==fallen);
                        Transform cup=goal.transform.Find("Vajilla_Visual/Vaso hueco de plástico"); Aim(goal.transform,cup.GetComponent<Renderer>().bounds.center,hit=>hit.collider.GetComponentInParent<TrashPickup>()==goal); yield return null;
                        int count=mission.Trash.Collected; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(goal.IsCollected,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(count+1)); Assert.That(cup.gameObject.activeInHierarchy,Is.False); picked[index++]=goal.Identifier;
                    }
                    var plateGoal=goals.First(item=>!item.IsCollected); Transform plate=plateGoal.transform.Find("Vajilla_Visual/Plato con borde y cavidad"); Aim(plateGoal.transform,plate.GetComponent<Renderer>().bounds.center,hit=>hit.collider.GetComponentInParent<TrashPickup>()==plateGoal); yield return null;
                    inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(plateGoal.IsCollected,Is.True); picked[index]=plateGoal.Identifier;
                    Vector3[] positions=goals.Select(item=>item.transform.Find("Vajilla_Visual/Vaso hueco de plástico").position).ToArray(); Quaternion[] rotations=goals.Select(item=>item.transform.Find("Vajilla_Visual/Vaso hueco de plástico").rotation).ToArray(); string[] ids=goals.Select(item=>item.Identifier).ToArray();
                    Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null; Object.Destroy(session.gameObject); yield return null; yield return Enter(profile,contract);
                    for(int i=0;i<ids.Length;i++)
                    {
                        var goal=mission.Trash.Items.Single(item=>item.Identifier==ids[i]); Transform cup=goal.transform.Find("Vajilla_Visual/Vaso hueco de plástico");
                        Assert.That(Vector3.Distance(cup.position,positions[i]),Is.LessThan(.0001f)); Assert.That(Quaternion.Angle(cup.rotation,rotations[i]),Is.LessThan(.01f)); if(picked.Contains(ids[i])) Assert.That(goal.IsCollected&&!goal.gameObject.activeSelf,Is.True);
                    }
                }
                File.AppendAllText(evidenceFolder+"PlayReview.txt",contract+": huella anterior, máscara parcial, recogidos y mueble conservados; árboles Meshy.\n");
                Object.Destroy(session.gameObject); yield return null;
            }
        }
    }
}
#endif
