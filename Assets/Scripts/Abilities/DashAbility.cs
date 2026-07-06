using UnityEngine;

public class DashAbility : BaseAbility
{
    public SimpleTimer DashTimer;
    public float SpeedBoots = 20;
    public IMovement move;
    public override void Awake()
    {
        base.Awake();
        move = gameObject.GetComponent<IMovement>();

        DashTimer = gameObject.AddComponent<SimpleTimer>();

        DashTimer.Start = 0;
        DashTimer.End = 0.5f;
        DashTimer.Step = Time.deltaTime;

        DashTimer.OnEnd = () =>
        {
            Debug.Log("On end ");
            move.AddSpeed(-SpeedBoots);
        };
    }
    public DashAbility() : base(2)
    {
        
    }

    public override void Action()
    {
        Debug.Log("Action");
        move.AddSpeed(SpeedBoots);
        DashTimer.ResumeTimer();
    }
}