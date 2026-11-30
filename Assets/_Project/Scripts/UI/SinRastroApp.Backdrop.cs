using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed partial class SinRastroApp
    {
        private readonly List<KeyValuePair<Canvas,bool>> coveredCanvases=new List<KeyValuePair<Canvas,bool>>();
        private void CoverMissionHud()
        {
            if(!overlay) return;
            Canvas own=GetComponent<Canvas>();
            foreach(GameObject root in gameObject.scene.GetRootGameObjects())
                foreach(Canvas canvas in root.GetComponentsInChildren<Canvas>(true))
                {
                    if(canvas==own || canvas.transform.IsChildOf(transform)) continue;
                    coveredCanvases.Add(new KeyValuePair<Canvas,bool>(canvas,canvas.enabled)); canvas.enabled=false;
                }
        }
        private void RestoreMissionHud()
        {
            foreach(var item in coveredCanvases) if(item.Key!=null) item.Key.enabled=item.Value;
            coveredCanvases.Clear();
        }
    }
}
