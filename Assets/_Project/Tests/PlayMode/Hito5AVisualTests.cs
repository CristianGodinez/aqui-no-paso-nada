#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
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
    [TestFixture("contrato-01",16,7,2)]
    [TestFixture("contrato-02",28,12,24)]
    [TestFixture("contrato-03",143,19,88)]
    public sealed class Hito5AVisualTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/BotellasIconos/";
        private readonly string contract;
        private readonly int trash,stains,furniture;
        private InputTestFixture inputs;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        private Camera camera;
        private string folder;
        private RenderTexture target;
        public Hito5AVisualTests(string id,int residues,int marks,int chairs) { contract=id; trash=residues; stains=marks; furniture=chairs; }
        [UnitySetUp] public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Hito5AVisual-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); string path=Path.Combine(folder,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            CampaignSession.SavePathOverride=path; EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured()); camera=player.GetComponentInChildren<Camera>();
            Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error); target=new RenderTexture(1600,900,24); target.Create(); camera.targetTexture=target; camera.aspect=16f/9f; camera.enabled=false;
            foreach(Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) { canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; }
            Directory.CreateDirectory(Evidence); yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(camera!=null) camera.targetTexture=null; if(target!=null) { target.Release(); Object.Destroy(target); }
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("Hito5AVisualCleanup")); yield return SceneManager.UnloadSceneAsync(old); yield return null; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(folder).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(folder,true);
        }
        [UnityTest] public IEnumerator BottleScaleHighlightPickupAndPlayerWindowViews()
        {
            Assert.That(mission.Trash.Total,Is.EqualTo(trash)); Assert.That(mission.Stains.Total,Is.EqualTo(stains)); Assert.That(mission.Furniture.Total,Is.EqualTo(furniture));
            var bottles=mission.Trash.Items.Where(item=>item.transform.Find("LaDesvelada_Visual")!=null).ToArray(); Assert.That(bottles.Length,Is.EqualTo(contract=="contrato-01"?4:contract=="contrato-02"?6:9));
            Assert.That(mission.Trash.Items.Where(item=>item.name.Contains("botella")).All(item=>item.transform.Find("LaDesvelada_Visual")!=null),Is.True);
            var upright=bottles.First(item=>Vector3.Dot(item.transform.Find("LaDesvelada_Visual").up,Vector3.up)>.9f);
            var fallen=bottles.First(item=>Mathf.Abs(Vector3.Dot(item.transform.Find("LaDesvelada_Visual").up,Vector3.up))<.1f);
            foreach(var bottle in bottles)
            {
                Transform visual=bottle.transform.Find("LaDesvelada_Visual");
                MeshRenderer[] visible=visual.GetComponentsInChildren<MeshRenderer>(); Assert.That(visible.Length,Is.GreaterThan(0));
                Assert.That(visible.All(item=>item.sharedMaterial.shader.name=="Universal Render Pipeline/Lit"),Is.True);
                Assert.That(visible.All(item=>item.sharedMaterials.Any(material=>material.name.Contains("etiqueta")&&material.GetColor("_BaseColor")==Color.white)),Is.True);
                Assert.That(bottle.GetComponentsInChildren<MeshRenderer>().Where(item=>!item.transform.IsChildOf(visual) && new[]{"Cuerpo","Cuello","Etiqueta","Tapa","Botella de vidrio","Cuello de botella"}.Contains(item.name)).All(item=>!item.enabled),Is.True);
                if(Vector3.Dot(visual.up,Vector3.up)>.9f) Assert.That(Bounds(visual).size.y,Is.EqualTo(.65f).Within(.003f));
            }
            player.GetComponent<ToolInventory>().Select(ToolKind.TrashBag);
            AimAt(upright); yield return null; Capture(contract+"_01_DesveladaDePie.png",false);
            float fov=camera.fieldOfView; camera.fieldOfView=40f; Capture(contract+"_02_DesveladaDetalle.png",false); camera.fieldOfView=fov;
            AimAt(fallen); yield return null; Capture(contract+"_03_DesveladaTirada.png",false);
            camera.fieldOfView=40f; Capture(contract+"_05_DesveladaTiradaDetalle.png",false); camera.fieldOfView=fov;
            Assert.That(mission.GetComponent<ObjectiveHighlighter>().TryHighlight(),Is.True); Capture(contract+"_04_DesveladaResaltada.png",true);
            Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(),Is.True); Assert.That(fallen.IsCollected,Is.True); Assert.That(fallen.gameObject.activeSelf,Is.False);
            Assert.That(mission.Trash.Collected,Is.EqualTo(1)); Assert.That(fallen.GetComponentsInChildren<Renderer>(true).Any(item=>item.enabled&&item.gameObject.activeInHierarchy),Is.False);
            mission.GetComponent<ObjectiveHighlighter>().enabled=false;
            AimAt(bottles.OrderBy(item=>item.name).ElementAt(2)); yield return null; Capture(contract+"_06_BotellaAntesAntigua.png",true);
            camera.fieldOfView=40f; Capture(contract+"_07_BotellaSustituidaDetalle.png",false); camera.fieldOfView=fov;
            foreach(var bottle in bottles.Where(item=>!item.IsCollected))
            {
                int before=mission.Trash.Collected; AimAt(bottle); yield return null;
                Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(),Is.True,bottle.name);
                Assert.That(bottle.IsCollected,Is.True); Assert.That(bottle.gameObject.activeSelf,Is.False);
                Assert.That(mission.Trash.Collected,Is.EqualTo(before+1));
            }
            Assert.That(mission.Trash.Collected,Is.EqualTo(bottles.Length));
            if(contract=="contrato-01")
            {
                mission.GetComponent<ObjectiveHighlighter>().enabled=false;
                View(new Vector3(-1.05f,.05f,1.8f),new Vector3(-17f,2f,1.9f)); Capture("Exterior_01_VentanaSala.png",false);
                View(new Vector3(-3.65f,.57f,1.55f),new Vector3(-10.2f,-.05f,4f)); Capture("Exterior_02_DesdeSofa.png",false);
                View(new Vector3(2.45f,.05f,2.7f),new Vector3(3.6f,2.3f,15f)); Capture("Exterior_03_VentanaCocina.png",false);
                View(new Vector3(0f,.05f,-3.5f),new Vector3(-4.35f,1.95f,1.9f)); Capture("Exterior_04_DesdeAcceso.png",true);
                View(new Vector3(2.45f,1.04f,3.8f),new Vector3(2.7f,.35f,10f)); Capture("Exterior_05_DesdeCubierta.png",false);
                foreach(string name in new[]{"Pared sala","Pared fondo"}) Assert.That(Object.FindObjectsByType<Transform>().Single(item=>item.name==name).GetComponent<BoxCollider>().enabled,Is.True);
            }
            TestContext.WriteLine(contract+": "+bottles.Length+" botellas Meshy, sin piezas antiguas visibles, R, recogida de todas con E y contadores correctos.");
        }
        private void AimAt(TrashPickup bottle)
        {
            Vector3 center=Bounds(bottle.transform.Find("LaDesvelada_Visual")).center;
            Transform visual=bottle.transform.Find("LaDesvelada_Visual");
            Vector3 preferred;
            if(Mathf.Abs(Vector3.Dot(visual.up,Vector3.up))<.1f) preferred=Vector3.Cross(Vector3.up,visual.up).normalized;
            else preferred=Vector3.ProjectOnPlane(visual.forward,Vector3.up).normalized;
            var candidates=Enumerable.Range(0,3).SelectMany(ring=>Enumerable.Range(0,24).Select(angle=>new Vector3(Mathf.Sin(angle*Mathf.PI/12f),0f,Mathf.Cos(angle*Mathf.PI/12f))*(.95f+ring*.25f))).OrderByDescending(offset=>Vector3.Dot(offset.normalized,preferred)).ThenBy(offset=>offset.sqrMagnitude);
            foreach(Vector3 offset in candidates)
            {
                Vector3 point=bottle.transform.position+offset;
                float floor=Physics.RaycastAll(point+Vector3.up*3f,Vector3.down,5f).Where(hit=>hit.normal.y>.9f && hit.point.y<=bottle.transform.position.y+.05f && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.collider.GetComponentInParent<CleanableStain>()==null && !hit.collider.transform.IsChildOf(player.transform)).Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f;
                if(!Free(point)) continue;
                Teleport(point); camera.transform.LookAt(center); Physics.SyncTransforms();
                if(Physics.Raycast(camera.transform.position,camera.transform.forward,out RaycastHit hit,3f) && hit.collider.GetComponentInParent<TrashPickup>()==bottle) return;
            }
            Assert.Fail("No hay una vista accesible a "+bottle.name);
        }
        private bool Free(Vector3 point)=>!Physics.OverlapCapsule(point+Vector3.up*.31f,point+Vector3.up*1.49f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(item=>!item.transform.IsChildOf(player.transform));
        private void View(Vector3 point,Vector3 aim)
        {
            if(!Free(point))
            {
                var options=Enumerable.Range(-3,7).SelectMany(x=>Enumerable.Range(-3,7).Select(z=>point+new Vector3(x*.2f,0f,z*.2f))).OrderBy(item=>(item-point).sqrMagnitude);
                Vector3[] free=options.Where(Free).ToArray(); Assert.That(free.Length,Is.GreaterThan(0),"No hay una posición accesible junto a "+point); point=free[0];
            }
            Teleport(point); camera.transform.LookAt(aim); TestContext.WriteLine("Vista real: "+point+" hacia "+aim);
        }
        private void Teleport(Vector3 point) { CharacterController controller=player.GetComponent<CharacterController>(); controller.enabled=false; player.transform.position=point; controller.enabled=true; Physics.SyncTransforms(); }
        private static Bounds Bounds(Transform root) { var parts=root.GetComponentsInChildren<Renderer>(true); Bounds result=parts[0].bounds; foreach(Renderer part in parts.Skip(1)) result.Encapsulate(part.bounds); return result; }
        private void Capture(string name,bool hud)
        {
            Canvas[] canvases=Object.FindObjectsByType<Canvas>(); bool[] states=canvases.Select(item=>item.enabled).ToArray(); if(!hud) foreach(Canvas canvas in canvases) canvas.enabled=false;
            var hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado"); bool released=hint!=null && hint.gameObject.activeSelf; if(released) hint.gameObject.SetActive(false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture previous=RenderTexture.active; RenderTexture.active=target;
            var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0f,0f,target.width,target.height),0,0); image.Apply(); File.WriteAllBytes(Evidence+name,image.EncodeToPNG()); Object.Destroy(image); RenderTexture.active=previous;
            for(int index=0;index<canvases.Length;index++) canvases[index].enabled=states[index]; if(released) hint.gameObject.SetActive(true);
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
