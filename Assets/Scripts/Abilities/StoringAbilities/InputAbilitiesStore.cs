using UnityEngine.InputSystem;
using UnityEngine;

public class InputAbilitiesStore : BaseStoringAbilities
{
    public override void Awake()
    {
        base.Awake();
        var data = gameObject.AddComponent<DashAbility>();
        Abilities.Add(data);
        Debug.Log("Added");
    }
    public void Q(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Debug.Log("Q pressed");
        Abilities[0].Trigger();
    }
}