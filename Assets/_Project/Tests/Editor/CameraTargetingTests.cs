using System;
using AquiNoPasoNada.Interaction;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class CameraTargetingTests
    {
        private Camera camera;
        private GameObject target;
        private GameObject blocker;

        [SetUp]
        public void CreateTestObjects()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            camera = new GameObject("Aim camera").AddComponent<Camera>();
            camera.transform.position = new Vector3(0f, 10f, -5f);
            target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            target.name = "Aim target";
            target.transform.localScale = new Vector3(0.006f, 0.2f, 0.05f);
        }

        [TearDown]
        public void DestroyTestObjects()
        {
            UnityEngine.Object.DestroyImmediate(target);
            if (blocker != null)
                UnityEngine.Object.DestroyImmediate(blocker);
            UnityEngine.Object.DestroyImmediate(camera.gameObject);
        }

        [Test]
        public void SlightMissCanSelectTargetWithoutRequiringExactCenterRay()
        {
            PlaceTarget(1f);
            Func<Collider, bool> filter = collider => collider.gameObject == target;
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 0f, Physics.DefaultRaycastLayers, filter, out _), Is.False);
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 12f, Physics.DefaultRaycastLayers, filter, out RaycastHit hit), Is.True);
            Assert.That(hit.collider.gameObject, Is.EqualTo(target));
        }

        [Test]
        public void AimAssistanceCannotSelectThroughObstacle()
        {
            PlaceTarget(1f);
            blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position = camera.ScreenPointToRay(camera.pixelRect.center).GetPoint(0.8f);
            blocker.transform.localScale = new Vector3(1f, 1f, 0.1f);
            Physics.SyncTransforms();
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 12f, Physics.DefaultRaycastLayers,
                collider => collider.gameObject == target, out _), Is.False);
        }

        [Test]
        public void CenterTargetTakesPriorityOverNearbyTarget()
        {
            PlaceTarget(0f);
            blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.name = "Secondary target";
            blocker.transform.position = camera.ScreenPointToRay(camera.pixelRect.center + Vector2.right * PixelRadius()).GetPoint(1f);
            blocker.transform.localScale = new Vector3(0.006f, 0.2f, 0.05f);
            Physics.SyncTransforms();
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 12f, Physics.DefaultRaycastLayers,
                collider => collider.gameObject == target || collider.gameObject == blocker, out RaycastHit hit), Is.True);
            Assert.That(hit.collider.gameObject, Is.EqualTo(target));
        }

        [Test]
        public void TargetsOutsideToleranceRangeOrLayerAreRejected()
        {
            PlaceTarget(3f);
            Func<Collider, bool> filter = collider => collider.gameObject == target;
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 12f, Physics.DefaultRaycastLayers, filter, out _), Is.False);
            PlaceTarget(1f);
            Assert.That(CameraTargeting.TryGetHit(camera, 1f, 12f, Physics.DefaultRaycastLayers, filter, out _), Is.False);
            target.layer = 2;
            Physics.SyncTransforms();
            Assert.That(CameraTargeting.TryGetHit(camera, 2.5f, 12f, Physics.DefaultRaycastLayers, filter, out _), Is.False);
        }

        private void PlaceTarget(float offsetRadius)
        {
            Vector2 screenPoint = camera.pixelRect.center + Vector2.right * PixelRadius() * offsetRadius;
            target.transform.position = camera.ScreenPointToRay(screenPoint).GetPoint(2f);
            Physics.SyncTransforms();
        }

        private float PixelRadius()
        {
            return 12f * Mathf.Max(1f, camera.pixelHeight) / 1080f;
        }
    }
}
