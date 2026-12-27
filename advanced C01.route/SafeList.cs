namespace advanced_C01.route;

public class SafeList<T>
{
    //q14
    private List<T> items = new List<T>();

    public void Add(T item) => items.Add(item);

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default;

        return items[index];
    }

}