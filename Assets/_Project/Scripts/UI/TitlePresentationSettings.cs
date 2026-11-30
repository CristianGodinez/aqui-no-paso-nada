using System;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    [CreateAssetMenu(menuName="Aqui No Paso Nada/Pantalla de título")]
    public sealed class TitlePresentationSettings:ScriptableObject
    {
        public AudioClip ambience,hover,select,confirm;
        public TitleWorldManifest[] worlds=Array.Empty<TitleWorldManifest>();
        [Range(.1f,1.5f)] public float introDuration=.7f;
        [Range(.05f,.6f)] public float transitionDuration=.24f;
        [TextArea] public string credits="AQUÍ NO PASÓ NADA\n\nUn proyecto universitario de limpieza en primera persona.\n\nDESARROLLO\nEquipo del proyecto Aquí No Pasó Nada\n\nRECURSOS\nModelos y materiales proporcionados para el proyecto.\nAmbientación y efectos de menú creados para esta presentación.\nTipografía Liberation Sans · SIL Open Font License.\n\nGracias a quienes prueban el juego y ayudan a poner orden.\n\nTú no viste nada. Tú solo limpias.";
    }
    [Serializable] public sealed class TitleWorldManifest
    {
        public string contract,scene,signature;
        public string[] trash,extras,furniture;
        public TitleStainManifest[] stains;
    }
    [Serializable] public sealed class TitleStainManifest { public string id; public int resolution,seed; public float threshold; }
}
