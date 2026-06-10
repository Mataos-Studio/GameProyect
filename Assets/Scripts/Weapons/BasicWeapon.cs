using UnityEngine;

public class BasicWeapon : IWeapon
{
    GameObject ProyectilePrefab { get; set; } = null;
    IType[] Types = new IType[2];
    IFamily[] Families = new IFamily[2];
    public void FirstAttack() => CreateAttack(0);
    public void SecondAttack() => CreateAttack(1);

    public void CreateAttack(int index)
    {
        var proyectile = Types[index].InstantiateProyectile(ProyectilePrefab);

        Families[index].AddProperties(proyectile);
    }
}