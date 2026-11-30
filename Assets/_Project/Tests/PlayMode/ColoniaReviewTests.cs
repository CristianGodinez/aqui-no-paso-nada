#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.Saving;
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
    public sealed partial class ColoniaReviewTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/ColoniaHud/";
        private const string Work="C:/Proyectos/AquiNoPasoNada/Logs/ColoniaHud/";
        private string evidenceFolder=Evidence;
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private Mouse mouse;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        private Camera camera;
        [UnitySetUp] public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); mouse=InputSystem.AddDevice<Mouse>();
            Directory.CreateDirectory(Evidence); Directory.CreateDirectory(Work); Time.timeScale=1f; yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("ColoniaReviewCleanup-"+Guid.NewGuid().ToString("N"))); yield return SceneManager.UnloadSceneAsync(old); yield return null; inputs.TearDown();
        }
        private IEnumerator Enter(string profile,string contract)
        {
            CampaignSession.SavePathOverride=profile; EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True,session.LastError); yield return null; yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured()); camera=player.GetComponentInChildren<Camera>(); camera.aspect=16f/9f;
            Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
            Object.FindAnyObjectByType<CleaningHud>().SetCursorHintVisible(false);
        }
        private static string NewProfile()
        {
            string folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Colonia-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); string path=Path.Combine(folder,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\"]}"); return path;
        }
        [Explicit("Captura anterior a la revisión visual, con perfiles temporales persistidos para comprobar compatibilidad.")]
        [UnityTest] public IEnumerator RecordBeforeColoniaArt()
        {
            foreach(string contract in new[]{"contrato-02","contrato-01","contrato-03"})
            {
                string manifest=Work+contract+"_Before.json"; if(File.Exists(manifest)) continue;
                string profile=NewProfile(); yield return Enter(profile,contract);
                Assert.That(GameObject.Find("Dirección visual de colonia"),Is.Null,"La captura anterior no se puede recrear después de instalar el arte.");
                var data=new Before{contract=contract,profile=profile,signature=session.ActiveMission.World.Signature};
                var views=new List<View>(); views.Add(RecordView(contract+"_Entrada",contract));
                if(contract=="contrato-02")
                {
                    SetFoot(new Vector3(6.4f,.035f,6.2f)); camera.transform.LookAt(new Vector3(11.8f,1.3f,5.4f)); yield return null;
                    views.Add(RecordView(contract+"_Barda",contract));
                }
                data.views=views.ToArray();
                var type=Type.GetType("AquiNoPasoNada.Editor.ColoniaAssetPipeline, AquiNoPasoNada.Editor");
                TrashPickup[] snacks=(TrashPickup[])type.GetMethod("Snacks").Invoke(null,null); Assert.That(snacks.Length,Is.EqualTo(3));
                data.snacks=snacks.Select(item=>item.Identifier).ToArray(); Assert.That(snacks[0].Interact(),Is.True); data.collected=snacks[0].Identifier;
                CleanableStain stain=mission.Stains.Items[0]; var tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Prueba de máscara",1f,.12f);
                for(int pass=0;pass<6;pass++) stain.TryClean(tool,new Vector2(.24f,.71f),.08f); Object.Destroy(tool);
                Assert.That(stain.Progress,Is.GreaterThan(0f).And.LessThan(1f)); data.stain=stain.Identifier; data.mask=stain.CaptureCheckpoint().density;
                CarryableFurniture chair=mission.Furniture.Items[0]; Assert.That(chair.Interact(),Is.True); Place(chair); data.furniture=chair.Identifier;
                Assert.That(session.SaveCurrentMission(),Is.True,session.LastError); File.WriteAllText(manifest,JsonUtility.ToJson(data,true));
                Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
                Object.Destroy(session.gameObject); yield return null;
            }
        }
        private View RecordView(string name,string contract)
        {
            Capture(name+"_Antes.png",1080);
            return new View{name=name,contract=contract,foot=player.transform.position,body=player.transform.rotation,position=camera.transform.position,rotation=camera.transform.rotation,fov=camera.fieldOfView};
        }
        private void SetFoot(Vector3 preferred)
        {
            Vector3 point=Enumerable.Range(-4,9).SelectMany(x=>Enumerable.Range(-4,9).Select(z=>preferred+new Vector3(x*.16f,0f,z*.16f))).OrderBy(value=>(value-preferred).sqrMagnitude).First(Free);
            var capsule=player.GetComponent<CharacterController>(); capsule.enabled=false; player.transform.position=point; capsule.enabled=true; Physics.SyncTransforms();
        }
        private bool Free(Vector3 point)=>!Physics.OverlapCapsule(point+Vector3.up*.31f,point+Vector3.up*1.49f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(item=>!item.transform.IsChildOf(player.transform));
        private void Place(CarryableFurniture chair)
        {
            Vector3 target=chair.Destination.position;
            foreach(Vector3 offset in Enumerable.Range(0,32).Select(index=>new Vector3(Mathf.Sin(index*Mathf.PI/16f),0f,Mathf.Cos(index*Mathf.PI/16f))*1.2f))
            {
                Vector3 point=target+offset; point.y=.035f; if(!Free(point)) continue; SetFoot(point); camera.transform.LookAt(target+Vector3.up*.45f);
                if(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent()) return;
            }
            Assert.Fail("No se pudo colocar "+chair.Identifier);
        }
        private void Capture(string name,int height)
        {
            int width=height*16/9; var target=new RenderTexture(width,height,24); target.Create(); RenderTexture previous=camera.targetTexture,active=RenderTexture.active;
            Canvas[] canvases=Object.FindObjectsByType<Canvas>(); var modes=canvases.Select(item=>item.renderMode).ToArray(); var cameras=canvases.Select(item=>item.worldCamera).ToArray();
            var hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado"); bool released=hint!=null && hint.gameObject.activeSelf;
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try
            {
                if(released) hint.gameObject.SetActive(false);
                foreach(Canvas canvas in canvases) { canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; }
                camera.targetTexture=target; Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target; image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply(); File.WriteAllBytes(evidenceFolder+name,image.EncodeToPNG());
            }
            finally
            {
                for(int index=0;index<canvases.Length;index++) { canvases[index].renderMode=modes[index]; canvases[index].worldCamera=cameras[index]; }
                if(released) hint.gameObject.SetActive(true); camera.targetTexture=previous; RenderTexture.active=active; target.Release(); Object.Destroy(target); Object.Destroy(image);
            }
        }
        [Serializable] private sealed class Before { public string contract,profile,signature,collected,stain,furniture; public string[] snacks; public float[] mask; public View[] views; }
        [Serializable] private sealed class View { public string name,contract; public Vector3 foot,position; public Quaternion body,rotation; public float fov; }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
