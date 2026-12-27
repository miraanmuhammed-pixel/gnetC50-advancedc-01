namespace advanced_C01.route;

public class Pair<TKey, TValue>

{
    //Q3:What are multiple type parameters? Write Pair<TKey,
    // TValue>.
    //Multiple type parameters allow a generic class, interface, or method to accept more than
    //one placeholder type, separated by commas inside angle brackets.
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
   
}