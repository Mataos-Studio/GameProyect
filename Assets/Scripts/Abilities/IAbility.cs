public interface IAbility
{
    public float GetCurrentCooldown();
    public float GetCooldown();
    public bool CanUse();
    public void Trigger();
}