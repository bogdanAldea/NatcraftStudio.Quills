namespace NatcraftStudio.Core.SharedKernel.Core.Results;

public class Payload<T>
{
    private Payload()
    {
        Message = String.Empty;
    }
    
    public Payload(T value, string message)
    {
        Message = message;
        Value = value;
    }
    
    public T? Value { get; }

    public string Message { get; set; }

    internal static Payload<T> None => new Payload<T>();
    
    public static Payload<T> Create(T value, string message)
        => new Payload<T>(value, message);
};