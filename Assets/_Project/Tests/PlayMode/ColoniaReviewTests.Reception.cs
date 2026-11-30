#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class ColoniaReviewTests
    {
        [Explicit("Reconstruye solo la comparación de recepción desde la copia original; no modifica escenas oficiales ni assets compartidos.")]
        [Order(2)] [UnityTest] public IEnumerator CaptureOriginalReception()
        {
            Assert.That(File.Exists(Work+"ReceptionView.json"),Is.True); var view=JsonUtility.FromJson<View>(File.ReadAllText(Work+"ReceptionView.json"));
            string temporary="Assets/_Project/Tests/PlayMode/ReceptionBefore_"+Guid.NewGuid().ToString("N")+".unity"; var meshes=new List<Mesh>();
            try
            {
                File.Copy(Work+"OriginalScenes/Hito4C_LosXVDeLaDestruccion.unity",temporary); UnityEditor.AssetDatabase.ImportAsset(temporary,UnityEditor.ImportAssetOptions.ForceSynchronousImport);
                CampaignSession.SavePathOverride=NewProfile(); EditorSceneManager.LoadSceneInPlayMode(temporary,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
                mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; camera=player.GetComponentInChildren<Camera>();
                Transform world=SceneManager.GetActiveScene().GetRootGameObjects().Single(item=>item.name.Contains("recinto y colonia")).transform;
                foreach(string name in new[]{"DoradoChampan","LosetaSalon","MarfilSalon","RosaPared"})
                {
                    MeshRenderer batch=world.GetComponentsInChildren<MeshRenderer>().Single(item=>item.name=="Geometría agrupada · "+name); Material material=batch.sharedMaterial;
                    var sources=world.GetComponentsInChildren<MeshRenderer>(true).Where(item=>item.sharedMaterial==material&&!item.name.StartsWith("Geometría agrupada")&&!item.name.StartsWith("Huella")&&item.GetComponent<TMPro.TMP_Text>()==null&&item.GetComponent<MeshFilter>()!=null&&item.shadowCastingMode!=ShadowCastingMode.Off);
                    var mesh=new Mesh{indexFormat=IndexFormat.UInt32}; mesh.CombineMeshes(sources.Select(item=>new CombineInstance{mesh=item.GetComponent<MeshFilter>().sharedMesh,transform=world.worldToLocalMatrix*item.transform.localToWorldMatrix}).ToArray(),true,true); mesh.RecalculateBounds(); meshes.Add(mesh); batch.GetComponent<MeshFilter>().sharedMesh=mesh;
                }
                Assert.That(GameObject.Find("Dirección visual de colonia"),Is.Null); Assert.That(Free(view.foot),Is.True);
                var capsule=player.GetComponent<CharacterController>(); capsule.enabled=false; player.transform.SetPositionAndRotation(view.foot,view.body); capsule.enabled=true;
                camera.transform.SetPositionAndRotation(view.position,view.rotation); camera.fieldOfView=view.fov; Object.FindAnyObjectByType<CleaningHud>().SetCursorHintVisible(false); yield return null;
                Capture("Salon_RecepcionHaciaPista_Antes.png",1080);
                Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("OriginalReceptionCleanup")); yield return SceneManager.UnloadSceneAsync(old);
            }
            finally
            {
                foreach(Mesh mesh in meshes) Object.Destroy(mesh); UnityEditor.AssetDatabase.DeleteAsset(temporary);
            }
        }
    }
}
#endif
