#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class SinRastroPreviewTests
    {
        [Explicit("Genera las miniaturas desde las escenas oficiales sin guardar cambios en ellas.")]
        [UnityTest] public IEnumerator RenderOfficialContractPreviews()
        {
            for(int index=1;index<=3;index++) Assert.That(File.Exists("Assets/_Project/Resources/UI/SinRastro/Contrato0"+index+".png"),Is.False,"Las miniaturas existentes se conservan; generar solo en una copia aislada sin miniaturas.");
            var inputs=new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            string folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","SinRastroPreview-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"company.json"); File.WriteAllText(path,"{\"version\":2,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            CampaignSession.SavePathOverride=path; EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            CampaignSession session=CampaignSession.Current; session.EnterApp();
            string output="Assets/_Project/Resources/UI/SinRastro"; Directory.CreateDirectory(output);
            for(int index=0;index<3;index++)
            {
                Assert.That(session.StartContract("contrato-0"+(index+1)),Is.True); yield return null; yield return null;
                var player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false;
                player.GetComponent<AquiNoPasoNada.Tools.ToolInventory>().SetPresentationVisible(false);
                Camera camera=player.GetComponentInChildren<Camera>();
                camera.transform.position=index==0?new Vector3(.5f,1.7f,-2.4f):index==1?new Vector3(6f,2.3f,-7f):new Vector3(0f,2.3f,-10f);
                camera.transform.LookAt(index==0?new Vector3(-1f,1.2f,2f):index==1?new Vector3(-2f,1f,3f):new Vector3(0f,1.4f,5f)); camera.fieldOfView=68f;
                foreach(Canvas canvas in Object.FindObjectsByType<Canvas>()) canvas.enabled=false;
                var target=new RenderTexture(1536,384,24); target.Create(); camera.targetTexture=target; camera.aspect=4f; camera.Render();
                RenderTexture old=RenderTexture.active; RenderTexture.active=target; var texture=new Texture2D(1536,384,TextureFormat.RGB24,false); texture.ReadPixels(new Rect(0,0,1536,384),0,0); texture.Apply();
                string asset=output+"/Contrato0"+(index+1)+".png"; File.WriteAllBytes(asset,texture.EncodeToPNG()); Object.Destroy(texture); RenderTexture.active=old; camera.targetTexture=null; target.Release(); Object.Destroy(target);
                AssetDatabase.ImportAsset(asset); var importer=(TextureImporter)AssetImporter.GetAtPath(asset); importer.textureType=TextureImporterType.Default; importer.mipmapEnabled=false; importer.textureCompression=TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
            Object.Destroy(session.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("PreviewCleanup")); yield return SceneManager.UnloadSceneAsync(active); yield return null; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(folder).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(folder,true);
        }
    }
}
#endif
