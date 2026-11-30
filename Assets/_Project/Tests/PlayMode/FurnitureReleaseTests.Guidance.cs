#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor;
using TMPro;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class FurnitureReleaseTests
    {
        [UnityTest]
        public IEnumerator EveryFurnitureObjectiveGetsAWalkableGuidanceRouteFromTheLevelEntrance()
        {
            var missing=new List<string>(); var items=Object.FindAnyObjectByType<FurnitureCounter>().Items;
            double maximumMilliseconds=0d; int maximumNodes=0;
            foreach(CarryableFurniture item in items)
            {
                var timer=System.Diagnostics.Stopwatch.StartNew();
                Assert.That(item.Interact(),Is.True,item.Identifier);
                timer.Stop(); maximumMilliseconds=System.Math.Max(maximumMilliseconds,timer.Elapsed.TotalMilliseconds); maximumNodes=System.Math.Max(maximumNodes,carry.Guidance.SearchNodes);
                if(!carry.Guidance.IsVisible) missing.Add(item.Identifier+" (nodos: "+carry.Guidance.SearchNodes+")");
                carry.Cancel();
            }
            Directory.CreateDirectory("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/UsabilityRevision");
            File.WriteAllText("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/UsabilityRevision/"+Path.GetFileNameWithoutExtension(scenePath)+"_TodasLasRutas.txt",
                "Muebles: "+items.Count+"; rutas ausentes: "+missing.Count+"; máximo de nodos: "+maximumNodes+"; máximo de cálculo y recogida: "+maximumMilliseconds.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+" ms");
            Assert.That(missing,Is.Empty,"Destinos sin rastro desde la entrada: "+string.Join(", ",missing));
            yield return null;
        }

        [UnityTest]
        public IEnumerator DestinationTurnsRedAndGreenWithTheActualPlacementDecision()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f); yield return null;
            Assert.That(carry.ReadyToPlace,Is.True); AssertColor(item,carry.HandlingSettings.ValidDestinationColor);
            var prompt=(TMP_Text)new SerializedObject(Object.FindAnyObjectByType<CleaningHud>()).FindProperty("promptLabel").objectReferenceValue;
            Assert.That(prompt.text,Does.Contain("[E] Colocar"));
            GameObject blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position=item.Destination.position+Vector3.up*.5f; blocker.transform.localScale=Vector3.one*.35f;
            Physics.SyncTransforms(); yield return null;
            Assert.That(carry.ReadyToPlace,Is.False); AssertColor(item,carry.HandlingSettings.InvalidDestinationColor);
            Assert.That(prompt.text,Does.Contain("Destino ocupado"));
            CaptureUsability("DestinoRojo");
            blocker.transform.position+=Vector3.up*10f; Physics.SyncTransforms(); yield return null;
            Assert.That(carry.ReadyToPlace,Is.True); AssertColor(item,carry.HandlingSettings.ValidDestinationColor);
            Object.Destroy(blocker);
            camera.transform.rotation=Quaternion.LookRotation(-camera.transform.forward); yield return null;
            Assert.That(carry.ReadyToPlace,Is.False); AssertColor(item,carry.HandlingSettings.InvalidDestinationColor);
            AimAtDestination(item); yield return null; yield return PressE(); Assert.That(item.IsPlaced,Is.True); Assert.That(carry.Guidance.IsVisible,Is.False);
            if(scenePath.Contains("RevisionQuinta"))
            {
                Teleport(new Vector3(-3.9f,.035f,3.2f)); camera.transform.LookAt(new Vector3(-3.9f,.011f,4.55f)); yield return null;
                CaptureUsability("UnionDePisos");
            }
            if(scenePath.Contains("LosXV"))
            {
                Teleport(new Vector3(-4.5f,.035f,-7f)); camera.transform.LookAt(new Vector3(-4.5f,1.2f,-11.85f)); yield return null;
                CaptureUsability("SinPanelBienvenida");
                Teleport(new Vector3(8.5f,.035f,-7f)); camera.transform.LookAt(new Vector3(8.5f,1.2f,-11.96f)); yield return null;
                CaptureUsability("SinPanelRecepcion");
            }
        }

        [UnityTest]
        public IEnumerator BlueTrailAppearsOnPickupAndHidesOnPauseDropAndPlacement()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Vector3 initialPosition=player.transform.position; Quaternion initialLook=camera.transform.rotation;
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f); yield return null;
            yield return new WaitForSeconds(.4f);
            Assert.That(carry.Guidance.IsVisible,Is.True,"Debe existir una ruta sobre el suelo junto a un destino accesible.");
            Assert.That(carry.Guidance.Points.Count,Is.GreaterThanOrEqualTo(2));
            Assert.That(carry.Guidance.SearchNodes,Is.LessThanOrEqualTo(5000));
            player.GetComponent<PlayerActivityState>().SetPaused(true); yield return null;
            Assert.That(carry.Guidance.IsVisible,Is.False); Assert.That(carry.ReadyToPlace,Is.False);
            player.GetComponent<PlayerActivityState>().SetPaused(false); yield return null;
            Assert.That(carry.Guidance.IsVisible,Is.True); Assert.That(carry.ReadyToPlace,Is.True);
            camera.transform.LookAt(carry.Guidance.Points[Mathf.Min(1,carry.Guidance.Points.Count-1)]);
            CaptureUsability("Rastro");
            AimAtDestination(item); yield return null; CaptureUsability("DestinoVerde");
            Teleport(initialPosition); camera.transform.rotation=initialLook; yield return null;
            Assert.That(carry.TryDropCurrent(),Is.True); yield return null; Assert.That(carry.Guidance.IsVisible,Is.False);
            Assert.That(carry.RestoreCarried(item),Is.True); FindRangedPlacement(item,2.49f); yield return null;
            Assert.That(carry.Guidance.IsVisible,Is.True);
            yield return PressE(); Assert.That(item.IsPlaced,Is.True); Assert.That(carry.Guidance.IsVisible,Is.False);
        }

        private static void AssertColor(CarryableFurniture item,Color expected)
        {
            var block=new MaterialPropertyBlock();
            foreach(Renderer renderer in item.MarkerTransform.GetComponentsInChildren<Renderer>())
            {
                renderer.GetPropertyBlock(block); Color actual=block.GetColor("_BaseColor");
                Assert.That(Vector4.Distance(actual,expected),Is.LessThan(.001f));
            }
        }

        private void CaptureUsability(string label)
        {
            const string folder="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/UsabilityRevision/"; Directory.CreateDirectory(folder);
            var target=new RenderTexture(1280,720,24); target.Create(); var prior=camera.targetTexture; var active=RenderTexture.active;
            camera.aspect=16f/9f; camera.targetTexture=target; camera.Render(); RenderTexture.active=target;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0f,0f,1280,720),0,0); image.Apply();
            File.WriteAllBytes(folder+Path.GetFileNameWithoutExtension(scenePath)+"_"+label+".png",image.EncodeToPNG());
            camera.targetTexture=prior; RenderTexture.active=active; target.Release(); Object.Destroy(target); Object.Destroy(image);
        }
    }
}
#endif
