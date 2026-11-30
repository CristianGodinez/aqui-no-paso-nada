using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    public sealed class TrashChainPickup:MonoBehaviour
    {
        private PlayerInteractor interactor;
        private PlayerActivityState activity;
        private ToolInventory inventory;
        private readonly List<Entry> entries=new List<Entry>();
        private int maximum=1;
        private float radius;
        private sealed class Entry { public TrashPickup item; public Collider[] colliders; }
        public int Maximum=>maximum;
        public float Radius=>radius;
        public event Action<int> Collected;
        public void Initialize(PlayerInteractor interaction,PlayerActivityState state,ToolInventory tools,IEnumerable<TrashPickup> items)
        {
            interactor=interaction; activity=state; inventory=tools;
            entries.Clear(); entries.AddRange(items.Where(item=>item!=null).Select(item=>new Entry{item=item,colliders=item.GetComponentsInChildren<Collider>(true)}));
            interactor.Interacted+=OnInteracted;
        }
        public void SetUpgrade(int count,float distance) { maximum=Mathf.Clamp(count,1,3); radius=Mathf.Max(0f,distance); }
        private void OnInteracted(IInteractable target)
        {
            if(target is not TrashPickup primary || !primary.IsCollected || activity.IsPaused || inventory.Selected?.Kind!=ToolKind.TrashBag) return;
            int total=1;
            foreach(Entry entry in entries.OrderBy(item=>(item.item.InteractionPosition-primary.InteractionPosition).sqrMagnitude))
            {
                if(total>=maximum) break;
                if(entry.item==primary || !entry.item.CanInteract || (entry.item.InteractionPosition-primary.InteractionPosition).sqrMagnitude>radius*radius || !VisibleInRange(entry)) continue;
                if(entry.item.Interact()) total++;
            }
            Collected?.Invoke(total);
        }
        private bool VisibleInRange(Entry entry)
        {
            Vector3 origin=interactor.ViewCamera.transform.position;
            float range=Mathf.Max(interactor.InteractionDistance,interactor.TrashRange);
            foreach(Collider collider in entry.colliders)
            {
                if(collider==null || !collider.enabled || !collider.gameObject.activeInHierarchy) continue;
                Vector3 delta=collider.bounds.center-origin;
                if(delta.sqrMagnitude>range*range || Vector3.Dot(interactor.ViewCamera.transform.forward,delta)<=0f) continue;
                if(Physics.Raycast(origin,delta.normalized,out RaycastHit hit,range,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<TrashPickup>()==entry.item) return true;
            }
            return false;
        }
        private void OnDestroy() { if(interactor!=null) interactor.Interacted-=OnInteracted; }
    }
}
