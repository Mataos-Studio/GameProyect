public interface ICollectable
{
    void OnPickUp(IInteractor whoPickedUp);
    void OnDropOut(IInteractor whoDroppedOut);
}