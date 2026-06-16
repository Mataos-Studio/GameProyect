using System.Numerics;

public class StraightMovement : BaseMovement
{
    public Vector3 Direction
    {
        get => direction;
        set {
            ChangeDirection(direction);
        }
    }
}