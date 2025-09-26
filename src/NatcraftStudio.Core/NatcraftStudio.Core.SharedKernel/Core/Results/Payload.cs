namespace NatcraftStudio.Core.SharedKernel.Core.Results;

public class Payload<T>
{
    public Payload() { }
    
    public Payload(T value)
    {
        Value = value;
    }
    
    public T? Value { get; }

    internal static Payload<T> None => new Payload<T>();
};