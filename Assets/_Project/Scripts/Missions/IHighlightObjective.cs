using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    public enum HighlightKind { Trash, Stain, Furniture, Extra }

    public interface IHighlightObjective
    {
        HighlightKind HighlightKind { get; }
        bool HighlightPending { get; }
        Transform HighlightRoot { get; }
        Texture HighlightMask { get; }
    }
}
