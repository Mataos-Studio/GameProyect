using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento del jugador usando PlayerInput.
/// </summary>
public class InputBasedMovement : BaseMovement
{
    protected Vector2 input;

    /// <summary>
    /// Recibe WASD / Stick.
    /// Unity lo llama automáticamente desde PlayerInput.
    /// </summary>
    public virtual void OnMove(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();

        ChangeDirection(new Vector3(
            input.x,
            0f,
            input.y
        ));
    }
}