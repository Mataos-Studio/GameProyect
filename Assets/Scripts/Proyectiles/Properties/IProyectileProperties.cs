using System.Collections.Generic;

public interface IProyectileProperties
{
    IEnumerable<IProyectileProperty> GetProperties();

    void AppendProperty(IProyectileProperty property);
}