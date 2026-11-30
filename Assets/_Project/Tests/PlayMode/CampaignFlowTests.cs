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
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class CampaignFlowTests
    {
        private const string Home = "Assets/_Project/Scenes/Hito4A_SinRastro.unity";
        private const string Official = "Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity";
        private InputTestFixture inputs;
        private Mouse mouse;
        private CampaignSession session;
        private string directory;
        private string savePath;
        [UnitySetUp]
        public IEnumerator LoadApp()
        {
            inputs = new InputTestFixture(); inputs.Setup();
            InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
            directory = Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory); savePath = Path.Combine(directory, "campaign.json");
            CampaignSession.SavePathOverride = savePath;
            EditorSceneManager.LoadSceneInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            session = CampaignSession.Current;
            Assert.That(session, Is.Not.Null); Assert.That(session.SaveFilePath, Is.EqualTo(savePath));
            yield return null;
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (CampaignSession.Current != null) Object.Destroy(CampaignSession.Current.gameObject);
            CampaignSession.SavePathOverride = null;
            Scene active = SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("CampaignTestCleanup"); SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(active); yield return null;
            inputs?.TearDown();
            string allowed = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests")) + Path.DirectorySeparatorChar;
            if (Path.GetFullPath(directory).StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory, true);
        }
        [UnityTest]
        public IEnumerator AppSectionsAndLockedSecondContractKeepFreshCampaignAtHome()
        {
            Assert.That(Button("Continuar partida").interactable, Is.False);
            yield return Click("Partida nueva");
            Assert.That(File.Exists(savePath), Is.True);
            yield return Click("Sección Tiendita");
            Assert.That(Button("Comprar mejora 1").interactable, Is.False);
            yield return Click("Sección Mensajes");
            Assert.That(Text("Bandeja de mensajes").text, Does.Contain("Doña Chayo").And.Contain("USB"));
            yield return Click("Sección Mi empresa");
            Assert.That(Text("Datos de empresa").text, Does.Contain("Saldo disponible: $0"));
            yield return Click("Sección Contratos");
            Assert.That(Button("Acción contrato 2").interactable, Is.False);
            Assert.That(session.StartContract("contrato-02"), Is.False);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home));
        }
        [UnityTest]
        public IEnumerator CompleteClaimReturnPurchaseAndRepeatUseOfficialMissionWithoutExtraPayment()
        {
            yield return Click("Partida nueva"); yield return Click("Acción contrato 1");
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Official));
            PreparePlayer(); CompleteRequired(); yield return null;
            Assert.That(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Single(item => item.name == "Cursor liberado").gameObject.activeSelf, Is.False);
            Assert.That(session.Progress.Balance, Is.Zero); Assert.That(session.Progress.PendingAmount("contrato-01"), Is.EqualTo(350));
            yield return Click("Cobrar contrato");
            Assert.That(session.Progress.Balance, Is.EqualTo(350));
            Assert.That(Text("Resumen del contrato").text, Does.Contain("Pago recibido: $350"));
            yield return Click("Volver al inicio");
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home));
            Assert.That(session.Progress.IsUnlocked("contrato-02"), Is.True);
            Assert.That(Button("Acción contrato 2").interactable, Is.True);
            yield return Click("Sección Tiendita"); yield return Click("Comprar mejora 1");
            Assert.That(session.Progress.Balance, Is.EqualTo(100));
            Assert.That(Button("Comprar mejora 1").interactable, Is.False);
            yield return Click("Sección Contratos"); yield return Click("Acción contrato 1");
            PreparePlayer();
            Assert.That(Object.FindObjectsByType<BonusPickup>().All(item => item.Prompt.Contains("Sin pago en repetición")), Is.True);
            ToolInventory inventory = Object.FindAnyObjectByType<ToolInventory>(); inventory.Select(ToolKind.Sponge);
            Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(3.5f));
            Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(1.1f));
            inventory.Select(ToolKind.Mop); Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(2f));
            inventory.Select(ToolKind.TrashBag); CompleteRequired(); yield return null;
            Assert.That(Text("Resumen del contrato").text, Does.Contain("Misión repetida").And.Contain("$0"));
            Assert.That(Button("Cobrar contrato").interactable, Is.False); Assert.That(session.Progress.Balance, Is.EqualTo(100));
            yield return Click("Volver al inicio"); Assert.That(session.Progress.Balance, Is.EqualTo(100));
        }
        [UnityTest]
        public IEnumerator OptionalPickupsAndPendingRewardSurviveClosingBeforeClaim()
        {
            yield return Click("Partida nueva"); yield return Click("Acción contrato 1");
            FirstPersonController player = PreparePlayer();
            foreach (BonusPickup bonus in Object.FindObjectsByType<BonusPickup>())
            {
                MoveToBonus(player, bonus);
                Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True, bonus.name);
            }
            Assert.That(Object.FindAnyObjectByType<BonusObjectives>().Collected, Is.EqualTo(3));
            CompleteRequired(); yield return null;
            Assert.That(session.Progress.PendingAmount("contrato-01"), Is.EqualTo(500));
            yield return ColdReload();
            yield return Click("Continuar partida"); yield return Click("Acción contrato 1");
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home));
            Assert.That(session.Progress.Balance, Is.EqualTo(500)); Assert.That(session.Progress.Snapshot.claimedBonuses.Count, Is.EqualTo(3));
            Assert.That(session.Progress.Claim("contrato-01").Success, Is.False);
        }
        [UnityTest]
        public IEnumerator PurchasedSpongePersistsWithBalancedSpeedRadiusAndHud()
        {
            yield return VerifyUpgrade("esponja-reforzada", "Comprar mejora 1", ToolKind.Sponge, StainSurface.Furniture, 1.75f, 1.1f);
        }
        [UnityTest]
        public IEnumerator PurchasedMopPersistsAndActuallyRemovesTwentyFivePercentMore()
        {
            yield return VerifyUpgrade("trapeador-profesional", "Comprar mejora 2", ToolKind.Mop, StainSurface.Floor, 1.25f, 1f);
        }
        private IEnumerator VerifyUpgrade(string id, string button, ToolKind kind, StainSurface surface, float speedFactor, float radiusFactor)
        {
            yield return Click("Partida nueva");
            session.Progress.Complete("contrato-01", new[] { "usb-tesis", "credencial", "celular" }); session.Progress.Claim("contrato-01");
            yield return Click("Sección Tiendita");
            if (kind == ToolKind.Sponge)
                Assert.That(Text("Estadísticas siguientes").text, Does.Contain("×1.75").And.Contain("×1.1"));
            yield return Click(button); yield return ColdReload();
            Assert.That(session.Progress.Owns(id), Is.True);
            yield return Click("Continuar partida"); yield return Click("Acción contrato 1");
            FirstPersonController player = PreparePlayer();
            ToolInventory inventory = player.GetComponent<ToolInventory>(); inventory.Select(kind);
            Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(2f * speedFactor));
            Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(radiusFactor));
            string upgradedTitle = kind == ToolKind.Sponge ? "ESPONJA REFORZADA" : "TRAPEADOR PROFESIONAL";
            Assert.That(Text("Herramienta").text, Does.Contain(upgradedTitle).IgnoreCase);
            inventory.SetUpgradeProvider(null);
            Assert.That(inventory.CleaningSpeedMultiplier, Is.EqualTo(2f));
            Assert.That(inventory.CleaningRadiusMultiplier, Is.EqualTo(1f));
            Assert.That(Text("Herramienta").text, Is.EqualTo(inventory.Selected.DisplayName).IgnoreCase);
            inventory.SetUpgradeProvider(session.Progress.CleaningMultiplier, session.Progress.CleaningRadiusMultiplier, session.Progress.UpgradedToolName);
            Assert.That(Text("Herramienta").text, Does.Contain(upgradedTitle).IgnoreCase);
            inventory.Select(ToolKind.TrashBag);
            foreach(TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) Assert.That(trash.Interact(),Is.True);
            inventory.Select(kind);
            CleanableStain stain = Object.FindObjectsByType<CleanableStain>().Where(item => item.Surface == surface).OrderBy(item => item.Identifier).First();
            CleanableStain reference = Object.Instantiate(stain); reference.transform.position = new Vector3(20f, 0f, 0f);
            CleanableStain normalFootprint = Object.Instantiate(stain); normalFootprint.transform.position = new Vector3(22f, 0f, 0f);
            Teleport(player, new Vector3(stain.transform.position.x, 0.03f, stain.transform.position.z - 1.2f));
            Camera camera = player.GetComponentInChildren<Camera>(); camera.transform.LookAt(stain.transform.position);
            Physics.SyncTransforms();
            Assert.That(Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 2.5f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), Is.True);
            Assert.That(hit.collider.GetComponent<CleanableStain>(), Is.EqualTo(stain));
            float originalSpeed = inventory.Selected.CleaningSpeed;
            float originalRadius = inventory.Selected.BrushRadius;
            reference.TryClean(inventory.Selected, hit.textureCoord, 0.08f, 2f, radiusFactor);
            normalFootprint.TryClean(inventory.Selected, hit.textureCoord, 0.08f, 2f * speedFactor);
            player.GetComponent<ToolCleaningController>().Tick(0.08f, true);
            Assert.That(stain.Progress / reference.Progress, Is.EqualTo(speedFactor).Within(0.025f));
            Assert.That(inventory.Selected.CleaningSpeed, Is.EqualTo(originalSpeed));
            Assert.That(inventory.Selected.BrushRadius, Is.EqualTo(originalRadius));
            yield return null;
            Color32[] improvedPixels = stain.RuntimeMask.GetPixels32();
            Color32[] ordinaryPixels = normalFootprint.RuntimeMask.GetPixels32();
            if (kind == ToolKind.Sponge)
            {
                bool affectedOutsideNormalRadius = false;
                int resolution = stain.RuntimeMask.width;
                for (int y = 0; y < resolution; y++)
                for (int x = 0; x < resolution; x++)
                {
                    Vector2 uv = new Vector2((x + 0.5f) / resolution, (y + 0.5f) / resolution);
                    Vector3 scale = stain.transform.lossyScale;
                    float distance = Vector2.Scale(uv - hit.textureCoord, new Vector2(scale.x, scale.y)).magnitude;
                    int index = y * resolution + x;
                    if (distance > originalRadius + 0.001f && distance < originalRadius * radiusFactor - 0.001f &&
                        ordinaryPixels[index].a > improvedPixels[index].a + 1) affectedOutsideNormalRadius = true;
                }
                Assert.That(affectedOutsideNormalRadius, Is.True, "El radio comprado debe alcanzar suciedad fuera del pincel normal.");
            }
            else CollectionAssert.AreEqual(ordinaryPixels, improvedPixels);
            Object.Destroy(reference.gameObject); Object.Destroy(normalFootprint.gameObject); yield return null;
        }
        [UnityTest]
        public IEnumerator ReinforcedSpongeStillRequiresSweepingEverySurfaceStain()
        {
            yield return Click("Partida nueva");
            session.Progress.Complete("contrato-01", new[] { "usb-tesis", "credencial", "celular" }); session.Progress.Claim("contrato-01");
            yield return Click("Sección Tiendita"); yield return Click("Comprar mejora 1");
            yield return Click("Sección Contratos"); yield return Click("Acción contrato 1");
            FirstPersonController player = PreparePlayer();
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) trash.Interact();
            ToolInventory inventory = player.GetComponent<ToolInventory>(); inventory.Select(ToolKind.Sponge);
            ToolCleaningController cleaning = player.GetComponent<ToolCleaningController>();
            Camera camera = player.GetComponentInChildren<Camera>();
            Vector3[] approaches = { new Vector3(-2.1f, 0.03f, 0.85f), new Vector3(1.99f, 0.03f, -1.1f),
                new Vector3(0.25f, 0.03f, 3.1f), new Vector3(2.8f, 0.03f, 2.85f) };
            CleanableStain[] stains = Object.FindObjectsByType<CleanableStain>().Where(item => item.Surface == StainSurface.Furniture)
                .OrderBy(item => item.Identifier).ToArray();
            Assert.That(stains, Has.Length.EqualTo(4));
            for (int index = 0; index < stains.Length; index++)
            {
                CleanableStain stain = stains[index]; Teleport(player, approaches[index]); camera.transform.LookAt(stain.transform.position);
                for (int pass = 0; pass < 5; pass++) cleaning.Tick(30f, true);
                Assert.That(cleaning.FocusedStain, Is.EqualTo(stain));
                Assert.That(stain.Progress, Is.GreaterThan(0.01f).And.LessThan(0.985f), stain.Identifier);
                Assert.That(stain.IsCompleted, Is.False, "Mantener la mira fija no debe borrar toda " + stain.Identifier);
                for (int x = 0; x < 9 && !stain.IsCompleted; x++)
                for (int y = 0; y < 9 && !stain.IsCompleted; y++)
                {
                    Vector2 uv = new Vector2(0.08f + x * 0.105f, 0.08f + y * 0.105f);
                    camera.transform.LookAt(stain.transform.TransformPoint(new Vector3(uv.x - 0.5f, uv.y - 0.5f, 0f)));
                    cleaning.Tick(0.75f, true);
                }
                Assert.That(stain.IsCompleted, Is.True, "La superficie debe poder terminarse al recorrerla: " + stain.Identifier);
                yield return null;
            }
            Assert.That(Object.FindAnyObjectByType<StainCounter>().Cleaned, Is.EqualTo(4));
        }
        [UnityTest]
        public IEnumerator NewGameConfirmationCanCancelAndThenResetPersistedProgress()
        {
            yield return Click("Partida nueva");
            session.Progress.Complete("contrato-01", Array.Empty<string>()); session.Progress.Claim("contrato-01");
            yield return Click("Opciones de partida"); yield return Click("Partida nueva");
            yield return Click("Cancelar nueva partida"); Assert.That(session.Progress.Balance, Is.EqualTo(350));
            yield return Click("Partida nueva"); yield return Click("Confirmar nueva partida");
            Assert.That(session.Progress.Balance, Is.Zero); Assert.That(session.Progress.IsCompleted("contrato-01"), Is.False);
            yield return ColdReload(); Assert.That(session.Progress.Balance, Is.Zero);
        }
        [UnityTest]
        public IEnumerator WriteFailureShowsMessageAndDoesNotStartAnUnsavedNewGame()
        {
            Directory.CreateDirectory(savePath);
            yield return Click("Partida nueva");
            Assert.That(session.Progress.HasSave, Is.False); Assert.That(session.Progress.Balance, Is.Zero);
            Assert.That(Text("Estado del guardado").text, Does.Contain("No se pudo guardar"));
            Assert.That(Button("Continuar partida").interactable, Is.False);
        }
        private IEnumerator ColdReload()
        {
            Object.Destroy(session.gameObject); yield return null;
            CampaignSession.SavePathOverride = savePath;
            EditorSceneManager.LoadSceneInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; session = CampaignSession.Current; yield return null;
            Assert.That(session.SaveFilePath, Is.EqualTo(savePath));
        }
        private IEnumerator Click(string name)
        {
            SinRastroApp current=Object.FindAnyObjectByType<SinRastroApp>();
            if(current!=null && name.StartsWith("Acción contrato ")) { current.SelectContract(int.Parse(name.Substring("Acción contrato ".Length))-1); yield return null; }
            if(current!=null && name.StartsWith("Comprar mejora ")) { current.SelectUpgrade(int.Parse(name.Substring("Comprar mejora ".Length))-1); yield return null; }
            Button button = Button(name);
            if(current!=null && !button.gameObject.activeInHierarchy && button.transform.IsChildOf(current.View.SecondaryPanel.transform)) yield return Click("Menú secundario de partida");
            Assert.That(button.isActiveAndEnabled && button.interactable, Is.True, name);
            inputs.Set(mouse.position, RectTransformUtility.WorldToScreenPoint(null, button.transform.position));
            yield return null; inputs.Press(mouse.leftButton); yield return null; inputs.Release(mouse.leftButton);
            yield return null; yield return null;
            SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>();
            if(app!=null && app.HasModal && (name.StartsWith("Comprar mejora") || name.StartsWith("Acción contrato"))) yield return Click("Confirmar operación");
        }
        private static Button Button(string name) => Object.FindObjectsByType<Button>(FindObjectsInactive.Include).Single(item => item.name == name);
        private static TMP_Text Text(string name) => Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).Single(item => item.name == name);
        private static FirstPersonController PreparePlayer()
        {
            FirstPersonController player = Object.FindAnyObjectByType<FirstPersonController>(); player.enabled = false;
            player.GetComponent<PlayerActivityState>().SetCaptureState(new ActiveCapture()); return player;
        }
        private static void CompleteRequired()
        {
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) Assert.That(trash.Interact(), Is.True);
            foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
            {
                ToolDefinition tool = ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool, "Test", 1f, 10f);
                stain.TryClean(tool, Vector2.one * 0.5f, 100f); Object.Destroy(tool);
            }
            FirstPersonController player = Object.FindAnyObjectByType<FirstPersonController>();
            foreach (CarryableFurniture chair in Object.FindAnyObjectByType<FurnitureCounter>().Items)
            {
                Assert.That(chair.Interact(), Is.True); Teleport(player, chair.Destination.position + Vector3.back * 0.85f + Vector3.up * 0.03f);
                player.GetComponentInChildren<Camera>().transform.LookAt(chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                Assert.That(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent(), Is.True);
            }
            Assert.That(Object.FindAnyObjectByType<MissionManager>().IsCompleted, Is.True);
        }
        private static void Teleport(FirstPersonController player, Vector3 point)
        {
            CharacterController body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.position = point; body.enabled = true; Physics.SyncTransforms();
        }
        private static void MoveToBonus(FirstPersonController player, BonusPickup bonus)
        {
            Camera camera = player.GetComponentInChildren<Camera>(); Vector3 point = bonus.GetComponent<Collider>().bounds.center;
            var buffer = new Collider[32]; float best = float.MaxValue; Vector3 chosen = Vector3.zero;
            for (int x = 0; x <= 40; x++)
            for (int z = 0; z <= 42; z++)
            {
                Vector3 foot = new Vector3(-4f + x * 0.2f, 0.035f, -4f + z * 0.2f); Vector3 origin = foot + Vector3.up * 1.62f;
                Vector3 delta = point - origin; if (delta.magnitude > 2.25f || delta.sqrMagnitude >= best) continue;
                int count = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * 0.3f, foot + Vector3.up * 1.5f, 0.28f, buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                bool clear = count < buffer.Length;
                for (int i = 0; i < count; i++) if (!buffer[i].transform.IsChildOf(player.transform)) clear = false;
                if (!clear || !Physics.Raycast(origin, delta.normalized, out RaycastHit hit, 2.25f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.collider.GetComponent<BonusPickup>() != bonus) continue;
                chosen = foot; best = delta.sqrMagnitude;
            }
            Assert.That(best, Is.LessThan(float.MaxValue), bonus.name); Teleport(player, chosen); camera.transform.LookAt(point);
        }
        private sealed class ActiveCapture : IPlayerControlState { public bool IsCaptured => true; }
    }
}
#endif
