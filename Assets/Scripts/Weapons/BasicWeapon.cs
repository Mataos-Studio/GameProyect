using UnityEngine;

public class BasicWeapon : MonoBehaviour, IWeapon
{
    [SerializeField]
    GameObject ProyectilePrefab = null;
    IType[] Types = new IType[2];
    IFamily[] Families = new IFamily[2];
    public void FirstAttack() => CreateAttack(0);
    public void SecondAttack() => CreateAttack(1);

    public void Awake()
    {
        ProyectilePrefab = GameObject.FindGameObjectWithTag("Proyectil");
        Debug.Log("Buscando:");
        Debug.Log(ProyectilePrefab);
    }
    public BasicWeapon()
    {

        Types[0] = new StraightProyectile();
        Types[1] = new StraightProyectile();


    }

    public void CreateAttack(int index)
    {
        var proyectile = Types[index].InstantiateProyectile(ProyectilePrefab);

        Vector3 playerPostion = GetComponent<IMovement>().GetCurrentPosition();
        proyectile.transform.position = playerPostion;

        // Families[index].AddProperties(proyectile);
    }
}