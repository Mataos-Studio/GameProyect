using UnityEngine;

public class StraightProyectile : MonoBehaviour, IType
{
    public GameObject InstantiateProyectile(GameObject prefab)
    {
        var instance = Instantiate(prefab);

        //TODO: Add Straight Movement class when implemented. Use AddComponent

        return instance;
    }
}
