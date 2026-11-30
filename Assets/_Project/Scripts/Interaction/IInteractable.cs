namespace AquiNoPasoNada.Interaction
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract { get; }
        bool Interact();
    }
}
