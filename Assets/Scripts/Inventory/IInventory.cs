using System.Collections.Generic;

public interface IInventory
{
    void AppendItem(IItem itemToAppend);
    IEnumerable<IItem> Items { get; }
    
}