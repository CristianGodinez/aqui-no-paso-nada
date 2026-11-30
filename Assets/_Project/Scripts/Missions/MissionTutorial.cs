using System;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [DefaultExecutionOrder(210)]
    public sealed class MissionTutorial : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField] private TrashCounter trash;
        [SerializeField] private StainCounter stains;
        [SerializeField] private FurnitureCarryController carry;
        [SerializeField] private FurnitureCounter furniture;
        [SerializeField] private ToolInventory tools;
        [SerializeField] private PrototypeInput input;
        private Vector3 entryPosition;
        private bool moved;
        private bool spongeSelected;
        private bool surfaceCleaned;
        private bool floorCleaned;
        private bool furnitureCarried;
        private bool objectivesViewed;
        private int step;
        private static readonly string[] Messages =
        {
            "WASD caminar · Mouse mirar · Espacio saltar · Ctrl agacharse.",
            "1 Bolsa · Apunta a la basura y pulsa E para recogerla.",
            "2 Esponja · Busca una mancha sobre una mesa o encimera.",
            "Mantén clic izquierdo y barre toda la mancha con la mira.",
            "3 Trapeador · Usa clic sostenido sobre la suciedad del suelo.",
            "E para cargar · Acerca la mira al destino y pulsa E para colocar. Fuera del destino válido, E lo suelta con físicas.",
            "Tab muestra tus objetivos. Completa todas las tareas del contrato."
        };
        public event Action<string> Changed;
        public string CurrentMessage => step < Messages.Length ? Messages[step] : string.Empty;

        public void Configure(MissionManager manager, TrashCounter trashCounter, StainCounter stainCounter,
            FurnitureCarryController carrier, FurnitureCounter furnitureCounter, ToolInventory inventory, PrototypeInput playerInput)
        {
            mission = manager;
            trash = trashCounter;
            stains = stainCounter;
            carry = carrier;
            furniture = furnitureCounter;
            tools = inventory;
            input = playerInput;
        }

        private void OnEnable()
        {
            if (mission == null || trash == null || stains == null || carry == null || furniture == null || tools == null || input == null)
            {
                enabled = false;
                return;
            }
            entryPosition = input.transform.position;
            moved = spongeSelected = surfaceCleaned = floorCleaned = furnitureCarried = objectivesViewed = false;
            step = mission.Definition.TutorialEnabled ? 0 : Messages.Length;
            trash.Changed += OnCountChanged;
            furniture.Changed += OnCountChanged;
            stains.StainCompleted += OnStainCompleted;
            tools.SelectionChanged += OnToolSelected;
            carry.Changed += OnCarryChanged;
            mission.Completed += Finish;
            foreach (CleanableStain stain in stains.Items)
                if (stain != null && stain.IsCompleted)
                    OnStainCompleted(stain);
            Refresh();
        }

        private void OnDisable()
        {
            if (trash != null) trash.Changed -= OnCountChanged;
            if (furniture != null) furniture.Changed -= OnCountChanged;
            if (stains != null) stains.StainCompleted -= OnStainCompleted;
            if (tools != null) tools.SelectionChanged -= OnToolSelected;
            if (carry != null) carry.Changed -= OnCarryChanged;
            if (mission != null) mission.Completed -= Finish;
        }

        private void Update()
        {
            if (step >= Messages.Length)
                return;
            bool changed = false;
            if (!moved && Vector3.Distance(entryPosition, input.transform.position) > 0.5f)
            {
                moved = true;
                changed = true;
            }
            if (input.ObjectivesPressed && !objectivesViewed)
            {
                objectivesViewed = true;
                changed = true;
            }
            if (changed) Refresh();
        }

        private void OnCountChanged(int done, int total)
        {
            Refresh();
        }

        private void OnStainCompleted(CleanableStain stain)
        {
            surfaceCleaned |= stain.Surface == StainSurface.Furniture;
            floorCleaned |= stain.Surface == StainSurface.Floor;
            Refresh();
        }

        private void OnToolSelected(ToolDefinition definition)
        {
            spongeSelected |= definition != null && definition.Kind == ToolKind.Sponge;
            Refresh();
        }

        private void OnCarryChanged()
        {
            furnitureCarried |= carry.IsCarrying;
            Refresh();
        }

        private void Refresh()
        {
            int previous = step;
            while (step < Messages.Length)
            {
                bool done = step == 0 ? moved || trash.Collected > 0 : step == 1 ? trash.Collected > 0 :
                    step == 2 ? spongeSelected : step == 3 ? surfaceCleaned : step == 4 ? floorCleaned :
                    step == 5 ? furnitureCarried || furniture.Placed > 0 : objectivesViewed;
                if (!done) break;
                step++;
            }
            if (step != previous)
                Changed?.Invoke(CurrentMessage);
        }

        private void Finish()
        {
            step = Messages.Length;
            Changed?.Invoke(CurrentMessage);
        }
    }
}
