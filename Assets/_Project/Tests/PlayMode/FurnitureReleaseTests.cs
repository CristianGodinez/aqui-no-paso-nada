#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    [TestFixture("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity")]
    [TestFixture("Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity")]
    [TestFixture("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity")]
    public sealed partial class FurnitureReleaseTests
    {
        private readonly string scenePath;
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private FirstPersonController player;
        private FurnitureCarryController carry;
        private Camera camera;
        private string profile;
        public FurnitureReleaseTests(string path)=>scenePath=path;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            profile=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","FurnitureRelease-"+Guid.NewGuid().ToString("N")+".json");
            CampaignSession.SavePathOverride=profile;
            EditorSceneManager.LoadSceneInPlayMode(scenePath,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false; player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured());
            camera=player.GetComponentInChildren<Camera>(); carry=player.GetComponent<FurnitureCarryController>(); Assert.That(carry.enabled,Is.True);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(carry!=null) carry.Cancel(); if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("FurnitureReleaseCleanup")); yield return SceneManager.UnloadSceneAsync(active);
            yield return null; inputs.TearDown(); if(File.Exists(profile)) File.Delete(profile);
        }
        [UnityTest]
        public IEnumerator EDropUsesGravityPreservesScaleAndCanBePickedUpWithoutMomentum()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0]; Vector3 scale=item.transform.lossyScale;
            Assert.That(item.Interact(),Is.True); yield return null;
            yield return PressE(); Assert.That(carry.Current,Is.Null); Assert.That(item.IsPlaced,Is.False);
            Assert.That(Vector3.Distance(item.transform.position,player.transform.position),Is.LessThan(2.5f));
            Assert.That(Vector3.Distance(item.transform.lossyScale,scale),Is.LessThan(.001f)); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
            Rigidbody body=item.GetComponent<Rigidbody>(); Assert.That(body,Is.Not.Null); Assert.That(body.useGravity && !body.isKinematic,Is.True);
            float height=body.position.y; for(int frame=0;frame<14;frame++) yield return new WaitForFixedUpdate();
            Assert.That(body.position.y,Is.LessThan(height-.07f)); Assert.That(body.position.y,Is.GreaterThan(-.3f));
            yield return null;
            camera.transform.LookAt(item.GetComponent<Collider>().bounds.center); yield return PressE();
            Assert.That(carry.Current,Is.EqualTo(item)); Assert.That(body.isKinematic,Is.True); Assert.That(body.useGravity,Is.False);
            Vector3 local=item.transform.localPosition; for(int frame=0;frame<4;frame++) yield return new WaitForFixedUpdate();
            Assert.That(Vector3.Distance(item.transform.localPosition,local),Is.LessThan(.001f));
            FindPlacement(item); yield return null; yield return PressE(); Assert.That(item.IsPlaced,Is.True); Assert.That(body.isKinematic,Is.True);
            Assert.That(item.Interact(),Is.False); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.EqualTo(1));
        }
        [UnityTest]
        public IEnumerator EnteringDestinationNeverPlacesUntilEAndMarkerUsesAlwaysDepth()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0]; Material original=item.MarkerTransform.GetComponentInChildren<Renderer>(true).sharedMaterial;
            Assert.That(item.Interact(),Is.True); yield return null;
            foreach(Renderer renderer in item.MarkerTransform.GetComponentsInChildren<Renderer>())
            {
                Assert.That(renderer.sharedMaterial.GetInt("_ZTest"),Is.EqualTo((int)CompareFunction.Always)); Assert.That(renderer.sharedMaterial.GetInt("_ZWrite"),Is.Zero);
                Assert.That(renderer.allowOcclusionWhenDynamic,Is.False);
            }
            FindPlacement(item); yield return new WaitForSeconds(.25f); Assert.That(item.IsPlaced,Is.False); Assert.That(carry.Current,Is.EqualTo(item));
            Assert.That(carry.ReadyToPlace,Is.True); yield return PressE(); Assert.That(item.IsPlaced,Is.True); Assert.That(carry.Current,Is.Null);
            Assert.That(item.MarkerTransform.gameObject.activeSelf,Is.False); Assert.That(item.MarkerTransform.GetComponentInChildren<Renderer>(true).sharedMaterial,Is.EqualTo(original));
        }
        [UnityTest]
        public IEnumerator NoFreeDropSpaceKeepsFurnitureHeldWithoutAddingProgress()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0]; Assert.That(item.Interact(),Is.True); yield return null;
            GameObject blocker=GameObject.CreatePrimitive(PrimitiveType.Cube); blocker.transform.position=player.transform.position+Vector3.up;
            blocker.transform.localScale=new Vector3(8f,5f,8f); Physics.SyncTransforms();
            yield return PressE(); Assert.That(carry.Current,Is.EqualTo(item)); Assert.That(carry.Hint,Does.Contain("espacio seguro"));
            Assert.That(item.GetComponent<Rigidbody>(),Is.Null); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
            Object.Destroy(blocker); yield return null; yield return PressE(); Assert.That(carry.Current,Is.Null); Assert.That(item.GetComponent<Rigidbody>().isKinematic,Is.False);
        }
        [UnityTest]
        public IEnumerator FallenBelowSupportRecoversAtReleasePointAndRestartResetsPhysics()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0]; Assert.That(item.Interact(),Is.True); yield return null;
            yield return PressE(); Rigidbody body=item.GetComponent<Rigidbody>(); Vector3 point=body.position;
            body.position=point+Vector3.down*12f; yield return new WaitForFixedUpdate(); yield return null;
            Assert.That(Vector3.Distance(body.position,point),Is.LessThan(.25f)); Assert.That(item.IsPlaced,Is.False);
            Object.FindAnyObjectByType<AquiNoPasoNada.Missions.MissionSession>().Restart(); yield return null; yield return null;
            carry=Object.FindAnyObjectByType<FurnitureCarryController>(); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
            Assert.That(Object.FindObjectsByType<FurnitureDropBody>(),Is.Empty); Assert.That(Object.FindObjectsByType<Rigidbody>(),Is.Empty);
        }
        [UnityTest]
        public IEnumerator EPlacesFromThreeMetersOnlyAfterAimingAndConfirming()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null;
            FindRangedPlacement(item,2.99f); yield return new WaitForSeconds(.2f);
            Vector3 distance=item.Destination.position-player.transform.position; distance.y=0f;
            Assert.That(distance.magnitude,Is.EqualTo(2.99f).Within(.001f)); Assert.That(carry.ReadyToPlace,Is.True);
            Assert.That(item.IsPlaced,Is.False); yield return PressE();
            Assert.That(item.IsPlaced,Is.True); Assert.That(item.transform.position,Is.EqualTo(item.Destination.position));
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.EqualTo(1));
        }
        [UnityTest]
        public IEnumerator OutOfRangeOrLookingAwayCannotPlaceAndEDoesNotAdvanceProgress()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 valid=player.transform.position;
            Vector3 radial=Vector3.ProjectOnPlane(valid-item.Destination.position,Vector3.up).normalized;
            Teleport(valid+radial*.61f); AimAtDestination(item);
            Assert.That(carry.ReadyToPlace,Is.False); Assert.That(carry.TryPlaceCurrent(),Is.False);
            Teleport(valid); AimAtDestination(item); Assert.That(carry.ReadyToPlace,Is.True);
            camera.transform.rotation=Quaternion.LookRotation(-camera.transform.forward);
            Assert.That(carry.ReadyToPlace,Is.False); Assert.That(carry.TryPlaceCurrent(),Is.False);
            yield return null; yield return PressE(); Assert.That(item.IsPlaced,Is.False);
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
            if(carry.Current==null) Assert.That(item.GetComponent<Rigidbody>().useGravity,Is.True);
            else Assert.That(carry.Hint,Does.Contain("espacio seguro"));
        }
        [UnityTest]
        public IEnumerator VisibleSilhouetteBehindWallStillRequiresAnUnobstructedDestination()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f+.025f);
            GameObject wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position=(camera.transform.position+center)*.5f;
            wall.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(center-camera.transform.position,Vector3.up));
            wall.transform.localScale=new Vector3(1.2f,2.4f,.1f); Physics.SyncTransforms();
            Assert.That(carry.ReadyToPlace,Is.False); Assert.That(carry.TryPlaceCurrent(),Is.False);
            Assert.That(item.MarkerTransform.gameObject.activeSelf,Is.True);
            Assert.That(item.MarkerTransform.GetComponentInChildren<Renderer>().sharedMaterial.GetInt("_ZTest"),Is.EqualTo(8));
            Object.Destroy(wall); yield return null; Assert.That(carry.ReadyToPlace,Is.True);
            yield return PressE(); Assert.That(item.IsPlaced,Is.True);
        }
        [UnityTest]
        public IEnumerator AimingNearSilhouetteEdgeDoesNotRequireItsExactCenter()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 edge=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f)+item.Destination.right*(item.PlacementSize.x*.5f+.1f);
            camera.transform.LookAt(edge); Assert.That(carry.ReadyToPlace,Is.True);
            yield return null; yield return PressE(); Assert.That(item.IsPlaced,Is.True);
        }
        [UnityTest]
        public IEnumerator AimingAtFreeBackrestIsImmediatelyStableWhenOnlyTheCenterLineIsBlocked()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f+.025f);
            GameObject blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.name="Obstáculo junto a la línea central, fuera de la mira";
            blocker.transform.position=(camera.transform.position+center)*.5f; blocker.transform.localScale=Vector3.one*.1f;
            Vector3 visible=item.Destination.position+Vector3.up*(item.PlacementSize.y*.88f);
            camera.transform.LookAt(visible); Physics.SyncTransforms();
            Assert.That(Physics.RaycastAll(camera.transform.position,(center-camera.transform.position).normalized,Vector3.Distance(center,camera.transform.position)).Any(hit=>hit.collider.gameObject==blocker),Is.True);
            Assert.That(Physics.RaycastAll(camera.transform.position,camera.transform.forward,Vector3.Distance(visible,camera.transform.position)).Any(hit=>hit.collider.gameObject==blocker),Is.False);
            Vector3 fixedPosition=camera.transform.position; Quaternion fixedRotation=camera.transform.rotation;
            Assert.That(carry.ReadyToPlace,Is.True,"La mira está sobre un respaldo libre: no debe comprobar otra línea.");
            for(int sample=0;sample<30;sample++)
            {
                yield return new WaitForSeconds(.05f); Assert.That(carry.ReadyToPlace,Is.True);
                Assert.That(carry.Hint,Does.Contain("[E] Colocar en su destino"));
                Assert.That(camera.transform.position,Is.EqualTo(fixedPosition)); Assert.That(Quaternion.Angle(camera.transform.rotation,fixedRotation),Is.LessThan(.001f));
            }
            yield return PressE(); Assert.That(item.IsPlaced,Is.True); Object.Destroy(blocker);
        }
        [UnityTest]
        public IEnumerator RemovingAnObstacleUpdatesReadinessWithoutWaitingForThePhysicsStep()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f+.025f);
            GameObject wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position=(camera.transform.position+center)*.5f;
            wall.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(center-camera.transform.position,Vector3.up));
            wall.transform.localScale=new Vector3(1.2f,2.4f,.1f); Physics.SyncTransforms();
            Assert.That(carry.ReadyToPlace,Is.False); Vector3 position=camera.transform.position; Quaternion rotation=camera.transform.rotation;
            wall.transform.position+=Vector3.up*20f;
            Assert.That(carry.ReadyToPlace,Is.True,"El obstáculo ya se movió: no debe conservarse su pose física anterior.");
            Assert.That(camera.transform.position,Is.EqualTo(position)); Assert.That(Quaternion.Angle(camera.transform.rotation,rotation),Is.LessThan(.001f));
            yield return PressE(); Assert.That(item.IsPlaced,Is.True); Object.Destroy(wall);
        }
        [UnityTest]
        public IEnumerator SmallObstacleOnTheAimedBackrestAllowsAnotherVisiblePartOfTheDestination()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.49f);
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f+.025f);
            Vector3 visible=item.Destination.position+Vector3.up*(item.PlacementSize.y*.88f);
            camera.transform.LookAt(visible);
            GameObject blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position=(camera.transform.position+visible)*.5f; blocker.transform.localScale=Vector3.one*.1f; Physics.SyncTransforms();
            Assert.That(Physics.RaycastAll(camera.transform.position,(center-camera.transform.position).normalized,Vector3.Distance(center,camera.transform.position)).Any(hit=>hit.collider.gameObject==blocker),Is.False);
            Assert.That(Physics.RaycastAll(camera.transform.position,camera.transform.forward,Vector3.Distance(visible,camera.transform.position)).Any(hit=>hit.collider.gameObject==blocker),Is.True);
            Assert.That(carry.ReadyToPlace,Is.True,"Una obstrucción pequeña no debe exigir buscar un punto exacto cuando otra parte del destino está visible.");
            blocker.transform.position+=Vector3.up*20f; Assert.That(carry.ReadyToPlace,Is.True);
            yield return PressE(); Assert.That(item.IsPlaced,Is.True); Object.Destroy(blocker);
        }
        [UnityTest]
        public IEnumerator IdlePlayerWithActiveFpsHasAStablePlacementHintWithoutMovingTheMouse()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.99f); AimBesideDestination(item,.35f);
            Quaternion direction=camera.transform.rotation;
            player.transform.rotation=Quaternion.Euler(0f,direction.eulerAngles.y,0f); camera.transform.rotation=direction;
            player.enabled=true; player.Configure(player.CameraPivot,new Captured());
            yield return null;
            for(int sample=0;sample<30;sample++)
            {
                yield return new WaitForSeconds(.05f);
                Assert.That(carry.ReadyToPlace,Is.True); Assert.That(carry.Hint,Does.Contain("[E] Colocar en su destino"));
                Assert.That(Vector3.Angle(camera.transform.forward,direction*Vector3.forward),Is.LessThan(.1f));
            }
            yield return PressE(); Assert.That(item.IsPlaced,Is.True);
        }
        [UnityTest]
        public IEnumerator NearbyCrosshairPlacesFromThreeMetersWithoutIntersectingTheSilhouette()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.99f);
            AimBesideDestination(item,.35f);
            Quaternion inverse=Quaternion.Inverse(item.Destination.rotation);
            var ray=new Ray(inverse*(camera.transform.position-item.Destination.position),inverse*camera.transform.forward);
            var bounds=new Bounds(Vector3.up*(item.PlacementSize.y*.5f),item.PlacementSize+Vector3.one*(carry.HandlingSettings.AimPadding*2f));
            Assert.That(bounds.IntersectRay(ray),Is.False,"La mira debe estar fuera de la silueta y del margen anterior.");
            Vector3 localPoint=new Bounds(Vector3.up*(item.PlacementSize.y*.5f),item.PlacementSize).ClosestPoint(ray.GetPoint(Mathf.Max(0f,Vector3.Dot(Vector3.up*(item.PlacementSize.y*.5f)-ray.origin,ray.direction))));
            Vector3 worldPoint=item.Destination.position+item.Destination.rotation*localPoint;
            string blockers=string.Join(", ",Physics.RaycastAll(camera.transform.position,(worldPoint-camera.transform.position).normalized,Vector3.Distance(worldPoint,camera.transform.position)-.01f).Select(hit=>hit.collider.name));
            Assert.That(carry.ReadyToPlace,Is.True,"Cercanía en pantalla: "+FurnitureDestinationAim.IsNear(camera,item.Destination,bounds,carry.HandlingSettings.AimScreenMargin)+"; bloqueos: "+blockers); yield return new WaitForSeconds(.2f);
            Assert.That(carry.Hint,Does.Contain("[E] Colocar en su destino")); Assert.That(item.IsPlaced,Is.False);
            yield return PressE(); Assert.That(item.IsPlaced,Is.True); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.EqualTo(1));
        }
        [UnityTest]
        public IEnumerator CrosshairFarFromTheSilhouetteDoesNotPlaceEvenInsideThreeMeters()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.99f);
            AimBesideDestination(item,2f); Assert.That(carry.ReadyToPlace,Is.False); Assert.That(carry.TryPlaceCurrent(),Is.False);
            yield return PressE(); Assert.That(item.IsPlaced,Is.False); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
        }
        [UnityTest]
        public IEnumerator NearbyAssistanceNeverPlacesThroughACompleteWall()
        {
            CarryableFurniture item=Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(item.Interact(),Is.True); yield return null; FindRangedPlacement(item,2.99f); AimBesideDestination(item,.35f);
            Assert.That(carry.ReadyToPlace,Is.True);
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f);
            GameObject wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position=(camera.transform.position+center)*.5f;
            wall.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(center-camera.transform.position,Vector3.up));
            wall.transform.localScale=new Vector3(3f,3f,.1f); Physics.SyncTransforms();
            Assert.That(carry.ReadyToPlace,Is.False); Assert.That(carry.TryPlaceCurrent(),Is.False); Assert.That(item.IsPlaced,Is.False);
            Object.Destroy(wall); yield return null; Assert.That(carry.ReadyToPlace,Is.True);
            yield return PressE(); Assert.That(item.IsPlaced,Is.True);
        }
        private void AimBesideDestination(CarryableFurniture item,float gap)
        {
            Vector3 right=camera.transform.right;
            float halfWidth=(Mathf.Abs(Vector3.Dot(item.Destination.right,right))*item.PlacementSize.x+Mathf.Abs(Vector3.Dot(item.Destination.forward,right))*item.PlacementSize.z)*.5f;
            Vector3 center=item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f);
            camera.transform.LookAt(center+right*(halfWidth+carry.HandlingSettings.AimPadding+gap));
        }
        private void FindRangedPlacement(CarryableFurniture item,float radius)
        {
            Vector3 target=item.Destination.position;
            for(int angle=0;angle<360;angle+=5)
            {
                Vector3 point=target+Quaternion.Euler(0f,angle,0f)*Vector3.forward*radius;
                float floor=Physics.RaycastAll(point+Vector3.up*2.5f,Vector3.down,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    .Where(hit=>hit.normal.y>.9f && hit.point.y<=target.y+.2f && hit.collider.GetComponentInParent<CarryableFurniture>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && !hit.collider.transform.IsChildOf(player.transform))
                    .Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f;
                if(Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f).Any(hit=>!hit.transform.IsChildOf(player.transform))) continue;
                Teleport(point); AimAtDestination(item); if(carry.ReadyToPlace) return;
            }
            Assert.Fail("No hay posición libre a "+radius+" m de "+item.Identifier);
        }
        private void Teleport(Vector3 point)
        {
            CharacterController controller=player.GetComponent<CharacterController>(); controller.enabled=false; player.transform.position=point; controller.enabled=true; Physics.SyncTransforms();
        }
        private IEnumerator PressE() { inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; }
        private void FindPlacement(CarryableFurniture item)
        {
            Vector3 target=item.Destination.position;
            for(int x=-5;x<=5;x++) for(int z=-5;z<=5;z++)
            {
                Vector3 point=target+new Vector3(x*.18f,0f,z*.18f);
                float floor=Physics.RaycastAll(point+Vector3.up*2.5f,Vector3.down,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    .Where(hit=>hit.normal.y>.9f && hit.point.y<=target.y+.2f && hit.collider.GetComponentInParent<CarryableFurniture>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && !hit.collider.transform.IsChildOf(player.transform))
                    .Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f;
                if(Vector3.Distance(point,target)>.98f || Vector3.Distance(point,target)<.75f || Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f).Any(hit=>!hit.transform.IsChildOf(player.transform))) continue;
                CharacterController controller=player.GetComponent<CharacterController>(); controller.enabled=false; player.transform.position=point; controller.enabled=true; Physics.SyncTransforms();
                AimAtDestination(item);
                if(carry.ReadyToPlace) return;
            }
            Assert.Fail("No hay posición válida junto al destino de "+item.Identifier);
        }
        private void AimAtDestination(CarryableFurniture item)=>camera.transform.LookAt(item.Destination.position+Vector3.up*(item.PlacementSize.y*.5f+.025f));
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
