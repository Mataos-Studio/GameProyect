using UnityEngine;

public class BaseAbility : MonoBehaviour, IAbility
{
    public SimpleTimer Timer {get; private set; }
    public float cooldown;
    public virtual void Awake()
    {
        Timer = gameObject.AddComponent<SimpleTimer>();

        Timer.Start = 0;
        Timer.End = cooldown;
        Timer.Step = Time.deltaTime;
    }

    public BaseAbility(float cooldown)
    {
        this.cooldown = cooldown;   
    }

    public bool CanUse()
    {
        return Timer.IsActive;
    }

    public float GetCooldown()
    {
        return Timer.End;
    }

    public float GetCurrentCooldown()
    {
        return Timer.Timer;
    }

    public void Trigger()
    {
        if (!Timer.IsActive)
        {
            Action();
            Timer.ResumeTimer();
        } else
        {
            Debug.Log("Timer is active");
        }
    }

    public virtual void Action()
    {
        Debug.Log("Hability Triggered");
    }
}