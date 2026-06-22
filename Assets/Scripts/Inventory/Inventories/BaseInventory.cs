using System.Collections.Generic;
using UnityEngine;

public class BaseInventory : MonoBehaviour, IInventory
{
    List<IItem> items = new();
    public void AppendItem(IItem itemToAppend)
    {
        items.Add(itemToAppend);
    }
    public IEnumerable<IItem> Items { get => items; }
    
}