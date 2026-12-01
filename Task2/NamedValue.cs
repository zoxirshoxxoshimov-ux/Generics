namespace GenericClass;

public class NamedValue<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public NamedValue(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public void Describe()
    {
        Console.WriteLine($"Kalit: {Key}, Qiymat: {Value}");
    }
}