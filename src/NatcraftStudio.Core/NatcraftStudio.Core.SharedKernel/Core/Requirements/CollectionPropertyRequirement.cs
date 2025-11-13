namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class CollectionPropertyRequirement<T> 
    : AbstractPropertyRequirement<CollectionPropertyRequirement<T>, T>
{
    private readonly List<T> _options = new();
    
    public IReadOnlyCollection<T> Options => _options;
    
    public CollectionPropertyRequirement<T> WithOptions(IReadOnlyCollection<T> options)
    {
        foreach (var option in options)
            _options.Add(option);
        
        return this;
    }
}