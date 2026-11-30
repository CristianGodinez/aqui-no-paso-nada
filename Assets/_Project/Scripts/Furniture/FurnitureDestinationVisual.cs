using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurnitureDestinationVisual
    {
        private Renderer[] renderers;
        private Material[][] materials;
        private bool[] occlusion;
        private MaterialPropertyBlock[] originalBlocks;
        private MaterialPropertyBlock block;
        public Color Color { get; private set; }
        public void Show(CarryableFurniture item,Material material)
        {
            Hide(); if(item.MarkerTransform==null) return;
            renderers=item.MarkerTransform.GetComponentsInChildren<Renderer>(true); materials=new Material[renderers.Length][]; occlusion=new bool[renderers.Length]; originalBlocks=new MaterialPropertyBlock[renderers.Length];
            for(int index=0;index<renderers.Length;index++)
            {
                Renderer renderer=renderers[index]; materials[index]=renderer.sharedMaterials; occlusion[index]=renderer.allowOcclusionWhenDynamic;
                originalBlocks[index]=new MaterialPropertyBlock(); renderer.GetPropertyBlock(originalBlocks[index]);
                var replacement=new Material[materials[index].Length]; for(int slot=0;slot<replacement.Length;slot++) replacement[slot]=material;
                renderer.sharedMaterials=replacement; renderer.allowOcclusionWhenDynamic=false;
            }
        }
        public void SetState(bool ready, FurnitureHandlingSettings settings)
        {
            Color=ready?settings.ValidDestinationColor:settings.InvalidDestinationColor;
            if(renderers==null) return;
            if(block==null) block=new MaterialPropertyBlock();
            foreach(Renderer renderer in renderers)
            {
                if(renderer==null) continue;
                renderer.GetPropertyBlock(block); block.SetColor("_BaseColor",Color); block.SetColor("_Color",Color); renderer.SetPropertyBlock(block);
            }
        }
        public void Hide()
        {
            if(renderers==null) return;
            for(int index=0;index<renderers.Length;index++) if(renderers[index]!=null) { renderers[index].sharedMaterials=materials[index]; renderers[index].allowOcclusionWhenDynamic=occlusion[index]; renderers[index].SetPropertyBlock(originalBlocks[index]); }
            renderers=null; materials=null; occlusion=null; originalBlocks=null;
        }
    }
}
