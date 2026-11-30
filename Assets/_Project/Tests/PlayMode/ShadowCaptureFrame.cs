#if UNITY_EDITOR
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    [DefaultExecutionOrder(2000)]
    public sealed class ShadowCaptureFrame:MonoBehaviour
    {
        public ToolGripPresentation Rig;
        public bool Captured { get; private set; }
        private void LateUpdate()
        {
            if(Rig!=null) Rig.enabled=false;
            Time.timeScale=0f; Captured=true; enabled=false;
        }
    }
}
#endif
