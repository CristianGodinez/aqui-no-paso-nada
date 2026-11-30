#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class PlayerShadowTests
    {
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private FirstPersonController player;
        private CharacterController character;
        private PlayerShadow shadow;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            inputs = new InputTestFixture();
            inputs.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            player = Object.FindAnyObjectByType<FirstPersonController>();
            character = player.GetComponent<CharacterController>();
            shadow = player.GetComponent<PlayerShadow>();
            player.GetComponent<PlayerActivityState>().SetCaptureState(new ActiveCapture());
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(60f, 1.85f, 60f);
            floor.transform.localScale = new Vector3(16f, 0.3f, 16f);
            character.enabled = false;
            player.transform.SetPositionAndRotation(new Vector3(60f, 2.03f, 60f), Quaternion.identity);
            character.enabled = true;
            Physics.SyncTransforms();
            yield return new WaitForSeconds(0.15f);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            player.GetComponent<CursorCapture>().SetCaptured(false);
            Scene previous = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("ShadowTestCleanup"));
            yield return SceneManager.UnloadSceneAsync(previous);
            inputs.TearDown();
        }

        [UnityTest]
        public IEnumerator BodyOnlyCastsShadowsAndNeverAddsPhysicsOrCameraObstructions()
        {
            if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)
            {
                Camera camera=player.GetComponentInChildren<Camera>();
                RenderTexture prior=camera.targetTexture; var target=new RenderTexture(1280,720,24); target.Create();
                try { camera.targetTexture=target; camera.Render(); }
                finally { camera.targetTexture=prior; target.Release(); Object.Destroy(target); }
                yield return null;
            }
            Assert.That(shadow, Is.Not.Null);
            Assert.That(shadow.Body.HasValidReferences, Is.True);
            Renderer[] renderers = shadow.Body.GetComponentsInChildren<Renderer>();
            Assert.That(renderers, Has.Length.EqualTo(16));
            foreach (Renderer renderer in renderers)
            {
                Assert.That(renderer.shadowCastingMode, Is.EqualTo(ShadowCastingMode.ShadowsOnly));
                Assert.That(renderer.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
                Assert.That(renderer.sharedMaterial.GetShaderPassEnabled("ShadowCaster"), Is.True);
                if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                    Assert.That(renderer.sharedMaterial.FindPass("ShadowCaster"), Is.GreaterThanOrEqualTo(0));
                Assert.That(renderer.enabled, Is.True);
            }
            Assert.That(shadow.Body.GetComponentsInChildren<Collider>(), Is.Empty);
            Assert.That(shadow.Body.GetComponentsInChildren<Rigidbody>(), Is.Empty);
            Assert.That(shadow.Body.GetComponentsInChildren<Camera>(), Is.Empty);
            player.enabled = false;
            player.enabled = true;
            yield return null;
            Assert.That(player.GetComponents<PlayerShadow>(), Has.Length.EqualTo(1));
            Assert.That(player.GetComponentsInChildren<PlayerShadowBody>(), Has.Length.EqualTo(1));
            shadow.enabled = false;
            Assert.That(shadow.Body.gameObject.activeSelf, Is.False);
            shadow.enabled = true;
            yield return null;
            Assert.That(shadow.Body.gameObject.activeSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator CrouchKeepsFeetGroundedAndHeadMatchesCapsuleWithoutFollowingCameraPitch()
        {
            float feet = shadow.Body.transform.position.y;
            AssertHeightMatchesCapsule();
            inputs.Press(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.6f);
            Assert.That(player.IsCrouching, Is.True);
            Assert.That(shadow.Body.transform.position.y, Is.EqualTo(feet).Within(0.04f));
            AssertHeightMatchesCapsule();
            Assert.That(shadow.Body.transform.Find("Pierna izquierda inferior").localRotation,
                Is.Not.EqualTo(Quaternion.identity));
            player.CameraPivot.localRotation = Quaternion.Euler(70f, 0f, 0f);
            player.transform.rotation = Quaternion.Euler(0f, 85f, 0f);
            yield return null;
            Assert.That(Vector3.Angle(shadow.Body.transform.up, Vector3.up), Is.LessThan(0.01f));
            Assert.That(Vector3.Angle(shadow.Body.transform.forward, player.transform.forward), Is.LessThan(0.01f));
            inputs.Release(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.65f);
            Assert.That(character.height, Is.EqualTo(1.8f).Within(0.001f));
            AssertHeightMatchesCapsule();
        }

        [UnityTest]
        public IEnumerator WalkingMovesTheLegsAndJumpLiftsTheWholeShadowBody()
        {
            Transform foot = shadow.Body.transform.Find("Pie izquierdo");
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            inputs.Press(keyboard.wKey);
            float end = Time.time + 0.7f;
            while (Time.time < end)
            {
                minimum = Mathf.Min(minimum, foot.localPosition.z);
                maximum = Mathf.Max(maximum, foot.localPosition.z);
                yield return null;
            }
            inputs.Release(keyboard.wKey);
            Assert.That(maximum - minimum, Is.GreaterThan(0.15f));
            yield return new WaitForSeconds(0.2f);
            float floor = shadow.Body.transform.position.y;
            inputs.Press(keyboard.spaceKey);
            yield return new WaitForSeconds(0.22f);
            inputs.Release(keyboard.spaceKey);
            Assert.That(character.isGrounded, Is.False);
            Assert.That(shadow.Body.transform.position.y - floor, Is.GreaterThan(0.6f));
            AssertHeightMatchesCapsule();
            yield return new WaitForSeconds(1f);
            Assert.That(character.isGrounded, Is.True);
            Assert.That(shadow.Body.transform.position.y, Is.EqualTo(floor).Within(0.04f));
        }

        [UnityTest]
        public IEnumerator OfficialFirstContractAlsoGetsOneShadowAndOldBodyIsDestroyedOnSceneChange()
        {
            PlayerShadowBody previous = shadow.Body;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            player = Object.FindAnyObjectByType<FirstPersonController>();
            Assert.That(previous == null, Is.True);
            Assert.That(player.GetComponent<PlayerShadow>().Body.HasValidReferences, Is.True);
            Assert.That(Object.FindObjectsByType<PlayerShadowBody>(), Has.Length.EqualTo(1));
        }

        private void AssertHeightMatchesCapsule()
        {
            Bounds bounds = shadow.Body.GetComponentsInChildren<Renderer>()[0].bounds;
            foreach (Renderer renderer in shadow.Body.GetComponentsInChildren<Renderer>().Skip(1))
                bounds.Encapsulate(renderer.bounds);
            float top = character.transform.TransformPoint(character.center + Vector3.up * character.height * 0.5f).y;
            Assert.That(bounds.max.y, Is.EqualTo(top).Within(0.03f));
            Assert.That(bounds.min.y, Is.EqualTo(shadow.Body.transform.position.y).Within(0.025f));
        }

        private sealed class ActiveCapture : IPlayerControlState
        {
            public bool IsCaptured => true;
        }
    }
}
#endif
