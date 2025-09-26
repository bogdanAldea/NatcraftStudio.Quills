namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class Requirement<T>
{
    public T Value { get; private set; } = default!;
    public string ErrorMessage { get; set; } = null!;

    public Requirement<T> WithValue(T value)
    {
        Value = value;
        return this;
    }

    public Requirement<T> WithErrorMessage(string message)
    {
        ErrorMessage = message;
        return this;
    }
}