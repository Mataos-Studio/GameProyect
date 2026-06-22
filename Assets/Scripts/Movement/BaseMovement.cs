using UnityEngine;

/// <summary>
/// Clase base de movimiento reutilizable y preparada para herencia.
/// </summary>
public abstract class BaseMovement : MonoBehaviour, IMovement
{
    [Header("Movement")]

    [SerializeField]
    protected float speed = 5f;

    protected Vector3 direction;

    public virtual Vector3 Direction
    {
        get => direction;
        protected set => direction = value.normalized;
    }

    public virtual float Speed
    {
        get => speed;
        protected set => speed = Mathf.Max(0f, value);
    }

    /// <summary>
    /// Update centralizado.
    /// Todas las clases hijas lo heredan automáticamente.
    /// </summary>
    protected virtual void Update()
    {
        Move();
    }

    /// <summary>
    /// Movimiento base automático.
    /// </summary>
    public virtual void Move()
    {
        if (Direction == Vector3.zero)
            return;

        transform.position +=
            Speed * Time.deltaTime * Direction;
    }

    /// <summary>
    /// Teletransporte instantáneo.
    /// </summary>
    public virtual void MoveTo(Vector3 position)
    {
        transform.position = position;
    }

    /// <summary>
    /// Cambia dirección.
    /// </summary>
    public virtual void ChangeDirection(Vector3 newDirection)
    {
        Direction = newDirection;
    }

    /// <summary>
    /// Cambia velocidad absoluta.
    /// </summary>
    public virtual void ChangeSpeed(float newValue)
    {
        Speed = newValue;
    }

    /// <summary>
    /// Añade velocidad acumulativa.
    /// </summary>
    public virtual void AddSpeed(float addValue)
    {
        Speed += addValue;
    }

    public Vector3 GetCurrentPosition() => transform.position;
}