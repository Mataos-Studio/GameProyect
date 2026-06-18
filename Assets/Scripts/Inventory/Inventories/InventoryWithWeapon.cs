public class InventoryWithWeapon : BaseInventory
{
    public IWeapon? Weapon { get; private set; }

    public void TriggerWeaponAttack(InputAction.CallbackContext context)
    {
        Weapon?.FirstAttack();
    }

    public void TriggerSpecialAttack(InputAction.CallbackContext context)
    {
        Weapon?.SecondAttack();
    }
}