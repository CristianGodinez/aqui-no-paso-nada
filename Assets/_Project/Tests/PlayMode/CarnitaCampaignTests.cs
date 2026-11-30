#if UNITY_EDITOR
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class CarnitaCampaignTests
    {
        private const string Home = "Assets/_Project/Scenes/Hito4A_SinRastro.unity";
        private const string Patio = "Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity";
        private InputTestFixture inputs;
        private Mouse mouse;
        private CampaignSession session;
        private string directory;
        private string path;
        private FirstPersonController player;

        [UnitySetUp]
        public IEnumerator LoadLegacyProfile()
        {
            inputs = new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
            directory = Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "campaign.json");
            File.WriteAllText(path, "{\"version\":2,\"balance\":250,\"completedContracts\":[\"contrato-01\"],\"rewardedContracts\":[\"contrato-01\"],\"unlockedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\"],\"claimedBonuses\":[\"contrato-01:usb-tesis\",\"contrato-01:credencial\",\"contrato-01:celular\"]}");
            CampaignSession.SavePathOverride = path;
            EditorSceneManager.LoadSceneInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session = CampaignSession.Current; Assert.That(session.SaveFilePath, Is.EqualTo(path));
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (CampaignSession.Current != null) Object.Destroy(CampaignSession.Current.gameObject);
            CampaignSession.SavePathOverride = null;
            Scene active = SceneManager.GetActiveScene(); Scene empty = SceneManager.CreateScene("CarnitaTestCleanup"); SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(active); yield return null; inputs?.TearDown();
            string allowed = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests")) + Path.DirectorySeparatorChar;
            if (Path.GetFullPath(directory).StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [UnityTest]
        public IEnumerator ExistingCampaignEntersPatioAndRestartRestoresGoalsAndApprovedUpgrade()
        {
            yield return EnterPatio();
            Assert.That(Text("Herramienta").text, Does.Not.Contain("BETO"));
            var inventory = player.GetComponent<ToolInventory>(); inventory.Select(ToolKind.Sponge);
            Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(3.5f)); Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(1.1f));
            Assert.That(Text("Herramienta").text, Does.Contain("ESPONJA REFORZADA").IgnoreCase);
            inventory.Select(ToolKind.Mop); Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(2f)); Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(1f));
            inventory.Select(ToolKind.TrashBag);
            TrashPickup trash = Object.FindObjectsByType<TrashPickup>()[0]; Approach(trash); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True);
            BonusPickup extra = Object.FindObjectsByType<BonusPickup>()[0]; Approach(extra); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True);
            CarryableFurniture chair = Object.FindObjectsByType<CarryableFurniture>()[0]; Approach(chair); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True);
            Assert.That(player.GetComponent<PlayerActivityState>().CanUseTools, Is.False);
            Object.FindAnyObjectByType<MissionSession>().Restart(); yield return null; yield return null; PreparePlayer();
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected, Is.Zero); Assert.That(Object.FindAnyObjectByType<TrashCounter>().Total, Is.EqualTo(28));
            Assert.That(Object.FindAnyObjectByType<StainCounter>().Cleaned, Is.Zero); Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed, Is.Zero);
            Assert.That(Object.FindAnyObjectByType<BonusObjectives>().Collected, Is.Zero);
            Assert.That(player.GetComponent<FurnitureCarryController>().IsCarrying, Is.False);
            inventory = player.GetComponent<ToolInventory>(); inventory.Select(ToolKind.Sponge);
            Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(3.5f)); Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(1.1f));
            Assert.That(session.Progress.Balance, Is.EqualTo(250)); Assert.That(session.Progress.IsCompleted("contrato-02"), Is.False);
        }

        [UnityTest]
        public IEnumerator MeshyChairsDropAndPlaceWithEWithMatchingMarkersAndSingleCounts()
        {
            yield return EnterPatio();
            var carrier = player.GetComponent<FurnitureCarryController>();
            var furniture = Object.FindAnyObjectByType<FurnitureCounter>();
            Vector3 dropPoint=player.transform.position;
            int count = 0;
            foreach (CarryableFurniture chair in furniture.Items)
            {
                MeshFilter model = chair.GetComponentInChildren<MeshFilter>();
                Assert.That(chair.Destination.GetComponentInChildren<MeshFilter>(true).sharedMesh, Is.SameAs(model.sharedMesh));
                Approach(chair);
                Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True);
                Assert.That(carrier.Current, Is.SameAs(chair));
                Assert.That(chair.Destination.gameObject.activeSelf, Is.True);
                Assert.That(chair.GetComponent<Collider>().enabled, Is.False);
                Assert.That(player.GetComponent<PlayerActivityState>().CanUseTools, Is.False);
                Assert.That(player.SprintAllowed, Is.False);
                Teleport(dropPoint); yield return null;
                inputs.Press(Keyboard.current.eKey);
                yield return null;
                inputs.Release(Keyboard.current.eKey);
                yield return null;
                Assert.That(Vector3.Distance(chair.transform.position,player.transform.position),Is.LessThan(2.5f));
                Assert.That(chair.GetComponent<Rigidbody>().isKinematic,Is.False);
                Assert.That(chair.GetComponent<Collider>().enabled, Is.True);
                Assert.That(chair.Destination.gameObject.activeSelf, Is.False);
                Assert.That(furniture.Placed, Is.EqualTo(count));
                Assert.That(chair.Interact(), Is.True);
                GameObject obstruction = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obstruction.transform.position = chair.Destination.position + Vector3.up * .4f;
                obstruction.transform.localScale = new Vector3(.55f, .8f, .55f);
                Teleport(new Vector3(chair.Destination.position.x, .035f, chair.Destination.position.z - .9f));
                Assert.That(carrier.TryPlaceCurrent(), Is.False);
                Object.Destroy(obstruction);
                yield return null;
                ApproachStackDestination(chair); yield return null;
                Assert.That(chair.IsPlaced,Is.False);
                inputs.Press(Keyboard.current.eKey); yield return null; inputs.Release(Keyboard.current.eKey); yield return null;
                Assert.That(chair.IsPlaced, Is.True);
                Assert.That(chair.transform.position, Is.EqualTo(chair.Destination.position));
                Assert.That(chair.GetComponent<Collider>().enabled, Is.True);
                Assert.That(chair.transform.localScale, Is.EqualTo(Vector3.one * 1.4f));
                Assert.That(chair.Destination.gameObject.activeSelf, Is.False);
                Assert.That(chair.Interact(), Is.False);
                Assert.That(furniture.Placed, Is.EqualTo(++count));
                Assert.That(carrier.TryBegin(chair), Is.False);
            }
            Assert.That(count, Is.EqualTo(24));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Progress.Fraction, Is.EqualTo(.2d).Within(.000001d));
        }

        [UnityTest]
        public IEnumerator FullPatioUsesInteractorSweepsAndGuidedTransportThenPaysOnceAndRepeats()
        {
            yield return EnterPatio();
            MissionManager mission = Object.FindAnyObjectByType<MissionManager>();
            Assert.That(Object.FindAnyObjectByType<MissionNotifications>().CurrentMessage, Does.Contain("seis"));
            foreach (TrashPickup item in Object.FindObjectsByType<TrashPickup>().OrderBy(item => item.name))
            {
                Approach(item); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True, item.name); yield return null;
            }
            Assert.That(mission.Progress.TrashDone, Is.EqualTo(28)); Assert.That(mission.Progress.Fraction, Is.EqualTo(.4d).Within(.000001d));
            foreach (BonusPickup item in Object.FindObjectsByType<BonusPickup>())
            {
                Approach(item); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True, item.name); yield return null;
            }
            Assert.That(Object.FindAnyObjectByType<BonusObjectives>().Collected, Is.EqualTo(5));
            Assert.That(mission.Progress.Fraction, Is.EqualTo(.4d).Within(.000001d));
            ToolInventory tools = player.GetComponent<ToolInventory>(); var cleaning = player.GetComponent<ToolCleaningController>();
            Camera camera = player.GetComponentInChildren<Camera>();
            foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>().OrderBy(item => item.Identifier))
            {
                Approach(stain); tools.Select(stain.RequiredTool);
                ToolDefinition wrong = ScriptableObject.CreateInstance<ToolDefinition>(); wrong.Configure(stain.RequiredTool == ToolKind.Sponge ? ToolKind.Mop : ToolKind.Sponge, "Incorrecta", 1f, .2f);
                Assert.That(stain.TryClean(wrong, Vector2.one * .5f, 1f), Is.False); Object.Destroy(wrong);
                for (int i = 0; i < 5; i++) cleaning.Tick(30f, true);
                Assert.That(cleaning.FocusedStain, Is.EqualTo(stain));
                Assert.That(stain.IsCompleted, Is.False, "La mira fija no debe borrar toda " + stain.Identifier);
                for (int x = 0; x < 10 && !stain.IsCompleted; x++)
                for (int y = 0; y < 10 && !stain.IsCompleted; y++)
                {
                    camera.transform.LookAt(stain.transform.TransformPoint(new Vector3(-.44f + x * .098f, -.44f + y * .098f, 0f)));
                    cleaning.Tick(.75f, true);
                }
                Assert.That(stain.IsCompleted, Is.True, stain.Identifier + " " + stain.Progress);
                cleaning.Tick(0f, false); yield return null;
            }
            Assert.That(mission.Progress.Fraction, Is.EqualTo(.8d).Within(.000001d));
            Assert.That(Object.FindAnyObjectByType<MissionNotifications>().CurrentMessage, Does.Contain("pinzas"));
            foreach (CarryableFurniture chair in Object.FindAnyObjectByType<FurnitureCounter>().Items)
            {
                tools.Select(ToolKind.TrashBag); Approach(chair); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True, chair.Identifier);
                Assert.That(player.GetComponent<FurnitureCarryController>().Current, Is.EqualTo(chair));
                Place(chair); yield return null;
            }
            Assert.That(mission.IsCompleted, Is.True); Assert.That(mission.Progress.DisplayPercent, Is.EqualTo(100));
            Assert.That(mission.Progress.FurnitureDone, Is.EqualTo(24)); Assert.That(session.Progress.PendingAmount("contrato-02"), Is.EqualTo(1100));
            Assert.That(Text("Resumen del contrato").text, Does.Contain("extras $250").And.Contain("Toño"));
            yield return Click("Cobrar contrato"); Assert.That(session.Progress.Balance, Is.EqualTo(1350));
            yield return Click("Volver al inicio"); Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home));
            yield return Click("Sección Mi empresa"); Assert.That(Text("Datos de empresa").text, Does.Contain("2/3").And.Contain("Los XV"));
            Assert.That(Text("Datos de empresa").text, Does.Not.Contain("CAMPAÑA COMPLETADA"));
            yield return Click("Sección Mensajes"); Assert.That(Text("Bandeja de mensajes").text, Does.Contain("Toño").And.Contain("experto nacional"));
            Text("Bandeja de mensajes").ForceMeshUpdate(); Assert.That(Text("Bandeja de mensajes").isTextOverflowing, Is.False);
            yield return Click("Sección Tiendita"); yield return Click("Comprar mejora 2"); Assert.That(session.Progress.Balance, Is.EqualTo(950));
            yield return ColdReload(); yield return Click("Continuar partida"); yield return Click("Acción contrato 2"); PreparePlayer();
            Assert.That(Object.FindObjectsByType<BonusPickup>().All(item => item.Prompt.Contains("Sin pago")), Is.True);
            tools = player.GetComponent<ToolInventory>(); tools.Select(ToolKind.Sponge);
            Assert.That(tools.CleaningSpeedMultiplier, Is.EqualTo(3.5f)); Assert.That(tools.CleaningRadiusMultiplier, Is.EqualTo(1.1f));
            tools.Select(ToolKind.Mop); Assert.That(tools.CleaningSpeedMultiplier, Is.EqualTo(2.5f)); Assert.That(tools.CleaningRadiusMultiplier, Is.EqualTo(1f));
            FinishQuickly(); yield return null;
            Assert.That(session.Progress.PendingAmount("contrato-02"), Is.Zero); Assert.That(Button("Cobrar contrato").interactable, Is.False);
            Assert.That(session.Progress.Balance, Is.EqualTo(950)); Assert.That(session.Progress.Claim("contrato-02").Success, Is.False);
            yield return Click("Volver al inicio"); yield return Click("Acción contrato 1"); PreparePlayer();
            tools = player.GetComponent<ToolInventory>(); tools.Select(ToolKind.Sponge); Assert.That(tools.CleaningSpeedMultiplier, Is.EqualTo(3.5f));
            tools.Select(ToolKind.Mop); Assert.That(tools.CleaningSpeedMultiplier, Is.EqualTo(2.5f)); Assert.That(tools.CleaningRadiusMultiplier, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator GroundedChairPresentationAndColliderPersistWithoutChangingCheckpointSignature()
        {
            yield return EnterPatio();
            string signature=session.ActiveMission.World.Signature;
            CarryableFurniture chair=Object.FindAnyObjectByType<FurnitureCounter>().Items.Single(item=>item.Identifier=="carnita-silla-17");
            string id=chair.Identifier; Vector3 original=chair.transform.position,initialVisual=chair.transform.GetChild(0).localPosition;
            Assert.That(initialVisual.y,Is.LessThan(-.01f));
            Assert.That(chair.GetComponentInChildren<Renderer>().bounds.min.y,Is.EqualTo(chair.GetComponent<BoxCollider>().bounds.min.y).Within(.002f));
            Assert.That(chair.Interact(),Is.True); Assert.That(player.GetComponent<FurnitureCarryController>().TryDropCurrent(),Is.True); yield return new WaitForSeconds(1.2f);
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract("contrato-02"),Is.True); yield return null; yield return null; PreparePlayer();
            chair=Object.FindAnyObjectByType<FurnitureCounter>().Items.Single(item=>item.Identifier==id);
            Assert.That(chair.IsPlaced,Is.False); Assert.That(chair.transform.GetChild(0).localPosition,Is.EqualTo(initialVisual));
            Assert.That(Vector3.Distance(chair.GetComponentInChildren<Renderer>().bounds.center,chair.transform.TransformPoint(chair.GetComponent<BoxCollider>().center)),Is.LessThan(.002f));
            Assert.That(chair.Interact(),Is.True); Place(chair); yield return null;
            Vector3 visual=chair.transform.GetChild(0).localPosition,center=chair.GetComponent<BoxCollider>().center,destination=chair.Destination.position;
            Assert.That(visual,Is.Not.EqualTo(initialVisual));
            Assert.That(chair.transform.position,Is.EqualTo(destination)); Assert.That(original,Is.Not.EqualTo(destination));
            Assert.That(chair.GetComponentInChildren<Renderer>().bounds.min.y,Is.EqualTo(chair.GetComponent<BoxCollider>().bounds.min.y).Within(.002f));
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract("contrato-02"),Is.True); yield return null; yield return null; PreparePlayer();
            chair=Object.FindAnyObjectByType<FurnitureCounter>().Items.Single(item=>item.Identifier==id);
            Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(signature)); Assert.That(chair.IsPlaced,Is.True);
            Assert.That(Vector3.Distance(chair.transform.position,destination),Is.LessThan(.00001f)); Assert.That(chair.transform.GetChild(0).localPosition,Is.EqualTo(visual)); Assert.That(chair.GetComponent<BoxCollider>().center,Is.EqualTo(center));
        }

        [UnityTest]
        public IEnumerator NoExtrasStillCompletesAndPendingBasePaymentSurvivesColdReload()
        {
            yield return EnterPatio(); BonusPickup[] extras = Object.FindObjectsByType<BonusPickup>();
            FinishQuickly(); yield return null;
            Assert.That(Object.FindAnyObjectByType<MissionManager>().IsCompleted, Is.True);
            Assert.That(extras.All(item => !item.CanInteract && !item.Interact()), Is.True, "Los extras cierran al finalizar los obligatorios.");
            Assert.That(session.Progress.PendingAmount("contrato-02"), Is.EqualTo(850));
            yield return ColdReload(); yield return Click("Continuar partida"); yield return Click("Acción contrato 2");
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home)); Assert.That(session.Progress.Balance, Is.EqualTo(1100));
            Assert.That(session.Progress.Snapshot.claimedBonuses.Count, Is.EqualTo(3)); Assert.That(session.Progress.Claim("contrato-02").Success, Is.False);
        }

        [UnityTest]
        public IEnumerator TwelveMasksStayBoundedWhileMeasuringLocalBrushCpuCost()
        {
            yield return EnterPatio();
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) trash.Interact();
            CleanableStain[] stains = Object.FindObjectsByType<CleanableStain>();
            Texture2D[] textures = stains.Select(item => item.RuntimeMask).ToArray();
            long bytes = stains.Sum(item => (long)item.RuntimeMask.width * item.RuntimeMask.height * 4);
            Assert.That(bytes, Is.LessThanOrEqualTo(12L * 128 * 128 * 4));
            double total = 0d, maximum = 0d; int samples = 0;
            var cleaning = player.GetComponent<ToolCleaningController>(); Camera camera = player.GetComponentInChildren<Camera>();
            foreach (CleanableStain stain in stains)
            {
                Approach(stain); player.GetComponent<ToolInventory>().Select(stain.RequiredTool); yield return null;
                for (int frame = 0; frame < 30; frame++)
                {
                    camera.transform.LookAt(stain.transform.TransformPoint(new Vector3((frame % 6 - 2.5f) * .12f, (frame / 6 - 2f) * .13f, 0f)));
                    long start = Stopwatch.GetTimestamp(); cleaning.Tick(1f / 60f, true);
                    double milliseconds = (Stopwatch.GetTimestamp() - start) * 1000d / Stopwatch.Frequency;
                    total += milliseconds; maximum = Math.Max(maximum, milliseconds); samples++; yield return null;
                }
            }
            CollectionAssert.AreEqual(textures, stains.Select(item => item.RuntimeMask).ToArray());
            var metrics = new BrushMetrics { samples = samples, maskCount = stains.Length, textureBytes = bytes, meanCpuMilliseconds = total / samples, maximumCpuMilliseconds = maximum };
            string json = JsonUtility.ToJson(metrics, true); TestContext.Out.WriteLine(json);
            string reports = Environment.GetEnvironmentVariable("AQUI_TEST_REPORT_DIR");
            string prefix = Environment.GetEnvironmentVariable("AQUI_TEST_REPORT_PREFIX") ?? "Hito4B";
            if (!string.IsNullOrEmpty(reports) && Directory.Exists(reports)) File.WriteAllText(Path.Combine(reports, prefix + "Performance.json"), json);
        }

        [UnityTest]
        public IEnumerator HistoricalPatioRemainsPlayableOutsideCampaignWithoutChangingSavedMoney()
        {
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4B_LaCarnita.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; yield return null; PreparePlayer(); FinishQuickly(); yield return null;
            Assert.That(Object.FindAnyObjectByType<MissionManager>().IsCompleted,Is.True);
            Assert.That(session.Progress.Balance,Is.EqualTo(250)); Assert.That(session.Progress.IsCompleted("contrato-02"),Is.False);
        }

        [Serializable]
        private sealed class BrushMetrics
        {
            public int samples;
            public int maskCount;
            public long textureBytes;
            public double meanCpuMilliseconds;
            public double maximumCpuMilliseconds;
        }

        private IEnumerator EnterPatio()
        {
            yield return Click("Continuar partida"); Assert.That(Button("Acción contrato 2").interactable, Is.True);
            yield return Click("Acción contrato 2"); Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Patio)); PreparePlayer();
            Assert.That(session.Catalog.Contract("contrato-02").ScenePath, Is.EqualTo(Patio));
            CarryableFurniture[] chairs = Object.FindObjectsByType<CarryableFurniture>();
            Assert.That(chairs, Has.Length.EqualTo(24));
            const string model = "Assets/_Project/Art/Models/Sillas/Meshy/Meshy_AI_White_Plastic_Patio_Chair_20261026_generate.fbx";
            foreach (CarryableFurniture chair in chairs)
            {
                MeshFilter[] filters = chair.GetComponentsInChildren<MeshFilter>();
                Assert.That(filters, Has.Length.EqualTo(1));
                Assert.That(AssetDatabase.GetAssetPath(filters[0].sharedMesh), Is.EqualTo(model));
                Assert.That(chair.GetComponentsInChildren<Collider>(), Has.Length.EqualTo(1));
                Assert.That(chair.GetComponent<Collider>(), Is.TypeOf<BoxCollider>());
            }
            Assert.That(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Any(item => item.name.Contains("Silla apilada") || item.name.Contains("Silla VIP") || item.name.Contains("Huella de sillas")), Is.False);
            Assert.That(Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include).Count(item => AssetDatabase.GetAssetPath(item.sharedMesh) == model), Is.EqualTo(48));
        }
        private void PreparePlayer()
        {
            player = Object.FindAnyObjectByType<FirstPersonController>(); player.enabled = false;
            player.GetComponent<PlayerActivityState>().SetCaptureState(new ActiveCapture());
        }
        private IEnumerator ColdReload()
        {
            Object.Destroy(session.gameObject); yield return null; CampaignSession.SavePathOverride = path;
            EditorSceneManager.LoadSceneInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session = CampaignSession.Current; Assert.That(session.SaveFilePath, Is.EqualTo(path));
        }
        private IEnumerator Click(string name)
        {
            SinRastroApp current=Object.FindAnyObjectByType<SinRastroApp>();
            if(current!=null && name.StartsWith("Acción contrato ")) { current.SelectContract(int.Parse(name.Substring("Acción contrato ".Length))-1); yield return null; }
            if(current!=null && name.StartsWith("Comprar mejora ")) { current.SelectUpgrade(int.Parse(name.Substring("Comprar mejora ".Length))-1); yield return null; }
            Button button = Button(name); Assert.That(button.isActiveAndEnabled && button.interactable, Is.True, name);
            inputs.Set(mouse.position, RectTransformUtility.WorldToScreenPoint(null, button.transform.position)); yield return null;
            inputs.Press(mouse.leftButton); yield return null; inputs.Release(mouse.leftButton); yield return null; yield return null;
            SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>();
            if(app!=null && app.HasModal && (name.StartsWith("Comprar mejora") || name.StartsWith("Acción contrato"))) yield return Click("Confirmar operación");
        }
        private static Button Button(string name) => Object.FindObjectsByType<Button>(FindObjectsInactive.Include).Single(item => item.name == name);
        private static TMP_Text Text(string name) => Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).Single(item => item.name == name);
        private void Teleport(Vector3 point)
        {
            CharacterController body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.position = point; body.enabled = true; Physics.SyncTransforms();
        }
        private void Approach(Component target)
        {
            Vector3 point = target.GetComponent<Collider>().bounds.center; Vector3 chosen = Vector3.zero; float closest = float.MaxValue;
            for (int x = 0; x <= 76; x++)
            for (int z = 0; z <= 70; z++)
            {
                Vector3 foot = new Vector3(-11.4f + x * .3f, .035f, -10.5f + z * .3f);
                Vector3 delta = point - (foot + Vector3.up * 1.62f);
                if (delta.magnitude > 2.25f || delta.sqrMagnitude >= closest || !Clear(foot)) continue;
                if (!Physics.Raycast(foot + Vector3.up * 1.62f, delta.normalized, out RaycastHit hit, 2.25f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || !hit.collider.transform.IsChildOf(target.transform)) continue;
                chosen = foot; closest = delta.sqrMagnitude;
            }
            Assert.That(closest, Is.LessThan(float.MaxValue), "Sin aproximación: " + target.name);
            Teleport(chosen); player.GetComponentInChildren<Camera>().transform.LookAt(point);
        }
        private bool Clear(Vector3 foot)
        {
            return Physics.OverlapCapsule(foot + Vector3.up * .3f, foot + Vector3.up * 1.5f, .3f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore).All(item => item.transform.IsChildOf(player.transform));
        }
        private void Place(CarryableFurniture chair)
        {
            for (int x = -5; x <= 5; x++)
            for (int z = -5; z <= 5; z++)
            {
                Vector3 foot = new Vector3(chair.Destination.position.x + x * .18f, .035f, chair.Destination.position.z + z * .18f);
                float distance = Vector3.Distance(foot, chair.Destination.position);
                if (distance < .78f || distance > .98f || !Clear(foot)) continue;
                Teleport(foot); player.GetComponentInChildren<Camera>().transform.LookAt(chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if (player.GetComponent<FurnitureCarryController>().TryPlaceCurrent()) return;
            }
            Assert.Fail("No se pudo colocar " + chair.Identifier);
        }
        private void FinishQuickly()
        {
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) Assert.That(trash.Interact(), Is.True);
            foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
            {
                ToolDefinition tool = ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool, "Preparación de estado", 1f, 10f);
                stain.TryClean(tool, Vector2.one * .5f, 100f); Object.Destroy(tool);
            }
            foreach (CarryableFurniture chair in Object.FindAnyObjectByType<FurnitureCounter>().Items)
            {
                Assert.That(chair.Interact(), Is.True); Place(chair);
            }
        }
        private sealed class ActiveCapture : IPlayerControlState { public bool IsCaptured => true; }
    }
}
#endif
