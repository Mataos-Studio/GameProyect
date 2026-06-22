using UnityEngine;

public class StraightProyectile : IType
{
    public GameObject InstantiateProyectile(GameObject prefab)
    {
        var instance = Object.Instantiate(prefab);

        //TODO: Add Straight Movement class when implemented. Use AddComponent

        instance.AddComponent<StraightMovement>();

        return instance;
    }
}
