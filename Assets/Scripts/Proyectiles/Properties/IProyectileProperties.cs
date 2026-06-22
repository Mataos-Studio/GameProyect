public interface IProyectileProperties
{
    IEnumerable<IProyectileProperty> GetProperties();

    void AppendProperty(IProyectileProperty property);
}