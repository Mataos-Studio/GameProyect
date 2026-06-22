using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryWithWeapon : BaseInventory
{
    [SerializeField]
    public float a = 1;
    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        Weapon = gameObject.AddComponent<BasicWeapon>();
        
    }
    public InventoryWithWeapon()
    {
        

    }
    public IWeapon Weapon;

    public void TriggerWeaponAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Weapon?.FirstAttack();
    }

    public void TriggerSpecialAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Weapon?.SecondAttack();
    }
}