using System;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [RequireComponent(typeof(ToolInventory), typeof(PlayerInteractor))]
    public sealed class TrashBagInteractionGate : MonoBehaviour
    {
        private ToolInventory inventory;
        private PlayerInteractor interactor;
        private Func<IInteractable, bool> filter;

        private void OnEnable()
        {
            inventory = GetComponent<ToolInventory>();
            interactor = GetComponent<PlayerInteractor>();
            filter = IsAllowed;
            interactor.InteractionFilter = filter;
        }

        private bool IsAllowed(IInteractable target)
        {
            return !(target is TrashPickup) || (inventory.Selected != null && inventory.Selected.Kind == ToolKind.TrashBag);
        }

        private void OnDisable()
        {
            if (interactor != null && interactor.InteractionFilter == filter)
                interactor.InteractionFilter = null;
        }
    }
}
