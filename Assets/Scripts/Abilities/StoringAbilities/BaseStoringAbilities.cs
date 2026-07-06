using System.Collections.Generic;
using UnityEngine;

public class BaseStoringAbilities : MonoBehaviour, IStoreAbilities
{
    public List<IAbility> Abilities { get; set;}
    public virtual void Awake()
    {
        Abilities = new();
    }
}