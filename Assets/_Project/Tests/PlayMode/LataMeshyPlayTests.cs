#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class LataMeshyPlayTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/RecipientesYMesas/";
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        private Camera camera;
        private string folder;
        [UnitySetUp] public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","LataMeshy-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); Directory.CreateDirectory(Evidence);
            string path=Path.Combine(folder,"company.json"); File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            CampaignSession.SavePathOverride=path;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp();
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("LataMeshyCleanup")); yield return SceneManager.UnloadSceneAsync(old); yield return null; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(folder).StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Directory.Exists(folder)) Directory.Delete(folder,true);
        }
        private IEnumerator Enter(string id)
        {
            Assert.That(session.StartContract(id),Is.True,session.LastError); yield return null; yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured());
            camera=player.GetComponentInChildren<Camera>(); camera.aspect=16f/9f; player.GetComponent<PlayerInteractor>().Configure(camera,mission.Activity);
            Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
        }
        [UnityTest] public IEnumerator QuintaThenOtherContractsKeepCansPickupHighlightAndSavedAbsence()
        {
            var results=new List<Result>();
            foreach(string id in new[]{"contrato-02","contrato-01","contrato-03"})
            {
                yield return Enter(id);
                TrashPickup[] cans=Cans(); int expected=id=="contrato-03"?16:id=="contrato-02"?10:8;
                Assert.That(cans.Length,Is.EqualTo(expected)); Assert.That(mission.Trash.Total,Is.EqualTo(id=="contrato-01"?16:id=="contrato-02"?28:143));
                Assert.That(Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name.StartsWith("Lata ") || item.name=="Banda de lata" || item.name=="Anilla de lata" || item.name=="Vaso rojo").All(item=>!item.enabled),Is.True);
                Assert.That(cans.All(item=>item.Prompt.Contains("lata")),Is.True);
                TrashPickup first=cans.OrderByDescending(item=>item.transform.position.y).First(item=>Vector3.Dot(item.transform.Find("LataModeloEspecial_Visual").up,Vector3.up)>.9f);
                AimAt(first,.95f); yield return null; float normalDistance=Vector3.Distance(camera.transform.position,VisualBounds(first).center); Capture(id+"_01_DistanciaRecogida.png");
                player.enabled=true; player.Configure(player.CameraPivot,mission.Activity); inputs.Press(keyboard.leftCtrlKey); yield return new WaitForSeconds(.65f);
                Assert.That(player.IsCrouching,Is.True); player.enabled=false; inputs.Release(keyboard.leftCtrlKey);
                AimAt(first,.45f); yield return null; float nearDistance=Vector3.Distance(camera.transform.position,VisualBounds(first).center); Capture(id+"_02_Cerca.png");
                string collectedId=first.Identifier,signature=session.ActiveMission.World.Signature;
                yield return Pick(first); Assert.That(mission.Trash.Collected,Is.EqualTo(1)); Assert.That(session.SaveCurrentMission(),Is.True,session.LastError);
                Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
                yield return Enter(id);
                var restored=Cans().Single(item=>item.Identifier==collectedId);
                Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(signature)); Assert.That(restored.IsCollected,Is.True); Assert.That(restored.gameObject.activeSelf,Is.False);
                Assert.That(restored.GetComponentsInChildren<Renderer>(true).Any(item=>item.enabled && item.gameObject.activeInHierarchy),Is.False); Assert.That(mission.Trash.Collected,Is.EqualTo(1));
                var pending=Cans().First(item=>!item.IsCollected && Mathf.Abs(Vector3.Dot(item.transform.Find("LataModeloEspecial_Visual").up,Vector3.up))<.1f);
                AimAt(pending,.75f); yield return null; Capture(id+"_03_Acostada.png");
                inputs.Press(keyboard.rKey); yield return null; inputs.Release(keyboard.rKey); yield return null;
                var highlighter=mission.GetComponent<ObjectiveHighlighter>(); Assert.That(highlighter.IsHighlighting,Is.True);
                Assert.That(highlighter.Targets.Single(item=>item.Objective.HighlightRoot==pending.transform).IsPending,Is.True);
                Assert.That(highlighter.Targets.Single(item=>item.Objective.HighlightRoot==restored.transform).IsPending,Is.False);
                Capture(id+"_04_ResaltadaR.png"); highlighter.enabled=false;
                var bottle=mission.Trash.Items.First(item=>item.transform.Find("LaDesvelada_Visual")!=null && !item.IsCollected);
                AimAt(bottle,.95f,"LaDesvelada_Visual"); yield return null; Capture(id+"_05_BotellaMasGrande.png");
                int bottleBefore=mission.Trash.Collected; yield return Pick(bottle); Assert.That(mission.Trash.Collected,Is.EqualTo(bottleBefore+1));
                foreach(var can in Cans().Where(item=>!item.IsCollected))
                {
                    int before=mission.Trash.Collected; AimAt(can,.95f); yield return null; yield return Pick(can); Assert.That(mission.Trash.Collected,Is.EqualTo(before+1));
                }
                Assert.That(mission.Trash.Collected,Is.EqualTo(expected+1)); Assert.That(Cans().All(item=>item.IsCollected && !item.gameObject.activeSelf),Is.True);
                results.Add(new Result{contract=id,cans=expected,normalDistance=normalDistance,nearDistance=nearDistance,fov=camera.fieldOfView,signature=signature,savedCan=collectedId,restoredAbsent=true,highlightPending=true,pickedAll=true});
                File.WriteAllText(Evidence+"PlayReview.json",JsonUtility.ToJson(new Review{contracts=results.ToArray()},true));
                Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            }
        }
        private TrashPickup[] Cans()=>mission.Trash.Items.Where(item=>item.transform.Find("LataModeloEspecial_Visual")!=null).ToArray();
        [UnityTest] public IEnumerator InspectLabelSides()
        {
            yield return Enter("contrato-02");
            var can=Cans().OrderByDescending(item=>item.transform.position.y).First(item=>Vector3.Dot(item.transform.Find("LataModeloEspecial_Visual").up,Vector3.up)>.9f);
            AimAt(can,.95f); player.enabled=true; player.Configure(player.CameraPivot,mission.Activity); inputs.Press(keyboard.leftCtrlKey); yield return new WaitForSeconds(.65f); player.enabled=false; inputs.Release(keyboard.leftCtrlKey); AimAt(can,.45f);
            Transform model=can.transform.Find("LataModeloEspecial_Visual").GetChild(0); Quaternion original=model.localRotation;
            try { for(int side=0;side<4;side++) { model.localRotation=Quaternion.AngleAxis(side*90f,Vector3.up)*original; yield return null; Capture("Orientacion_"+(side*90)+".png"); } }
            finally { model.localRotation=original; }
        }
        private IEnumerator Pick(TrashPickup can)
        {
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(can.IsCollected,Is.True,can.name); Assert.That(can.gameObject.activeSelf,Is.False);
            Assert.That(can.GetComponentsInChildren<Renderer>(true).Any(item=>item.enabled && item.gameObject.activeInHierarchy),Is.False);
        }
        private void AimAt(TrashPickup can,float minimum,string modelName="LataModeloEspecial_Visual")
        {
            Vector3 center=VisualBounds(can,modelName).center,preferred=can.transform.Find(modelName).forward; preferred=Vector3.ProjectOnPlane(preferred,Vector3.up).normalized;
            if(preferred.sqrMagnitude<.1f) preferred=can.transform.forward;
            var offsets=Enumerable.Range(0,14).SelectMany(ring=>Enumerable.Range(0,32).Select(angle=>new Vector3(Mathf.Sin(angle*Mathf.PI/16f),0f,Mathf.Cos(angle*Mathf.PI/16f))*(minimum+ring*.16f))).OrderBy(offset=>offset.sqrMagnitude).ThenByDescending(offset=>Vector3.Dot(offset.normalized,preferred));
            foreach(Vector3 offset in offsets)
            {
                Vector3 point=can.transform.position+offset;
                float[] floors=Physics.RaycastAll(point+Vector3.up*3f,Vector3.down,5f).Where(hit=>hit.normal.y>.9f && hit.point.y<=Mathf.Min(can.transform.position.y+.05f,.55f) && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.collider.GetComponentInParent<CleanableStain>()==null && !hit.collider.transform.IsChildOf(player.transform)).Select(hit=>hit.point.y).OrderBy(value=>value).ToArray();
                foreach(float floor in floors)
                {
                point.y=floor+.035f;
                if(Physics.OverlapCapsule(point+Vector3.up*.31f,point+Vector3.up*1.49f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(item=>!item.transform.IsChildOf(player.transform))) continue;
                var character=player.GetComponent<CharacterController>(); character.enabled=false; player.transform.position=point; character.enabled=true; camera.transform.LookAt(center); Physics.SyncTransforms();
                if(Physics.Raycast(camera.transform.position,camera.transform.forward,out RaycastHit hit,2.5f) && hit.collider.GetComponentInParent<TrashPickup>()==can) return;
                }
            }
            Assert.Fail("No hay una vista de recogida accesible: "+can.name);
        }
        private static Bounds VisualBounds(TrashPickup can,string modelName="LataModeloEspecial_Visual")
        {
            Renderer[] parts=can.transform.Find(modelName).GetComponentsInChildren<Renderer>(); Bounds result=parts[0].bounds; foreach(var part in parts.Skip(1)) result.Encapsulate(part.bounds); return result;
        }
        private void Capture(string name)
        {
            var target=new RenderTexture(1920,1080,24); target.Create(); RenderTexture old=camera.targetTexture,active=RenderTexture.active;
            var canvases=Object.FindObjectsByType<Canvas>(); var modes=canvases.Select(item=>item.renderMode).ToArray(); var cameras=canvases.Select(item=>item.worldCamera).ToArray(); var distances=canvases.Select(item=>item.planeDistance).ToArray();
            var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
            var hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado"); bool released=hint!=null && hint.gameObject.activeSelf;
            try
            {
                if(released) hint.gameObject.SetActive(false);
                foreach(var canvas in canvases) { canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; }
                camera.targetTexture=target; Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target; image.ReadPixels(new Rect(0f,0f,1920f,1080f),0,0); image.Apply(); File.WriteAllBytes(Evidence+name,image.EncodeToPNG());
            }
            finally
            {
                for(int index=0;index<canvases.Length;index++) { canvases[index].renderMode=modes[index]; canvases[index].worldCamera=cameras[index]; canvases[index].planeDistance=distances[index]; }
                camera.targetTexture=old; RenderTexture.active=active; target.Release(); Object.Destroy(target); Object.Destroy(image);
                if(released) hint.gameObject.SetActive(true);
            }
        }
        [Serializable] private sealed class Review { public Result[] contracts; }
        [Serializable] private sealed class Result { public string contract,signature,savedCan; public int cans; public float normalDistance,nearDistance,fov; public bool restoredAbsent,highlightPending,pickedAll; }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
