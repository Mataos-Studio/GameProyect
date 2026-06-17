public interface IInvetory
{
    void AppendItem(IItem itemToAppend);
    IEnumerable<IItem> Items { get; }
    
}