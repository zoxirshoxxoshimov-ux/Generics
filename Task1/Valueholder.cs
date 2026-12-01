namespace GenericClass;

public class ValueHolder<T>
{
    private T _value;

    public T Value
    {
        get
        {
            return _value;
        }
        set
        {
            _value = value;
        }
    }

    public ValueHolder(T value)
    {
        Value = value;
    }

    public void Show()
    {
        Console.WriteLine($"Qiymat:{Value}");
    }
}