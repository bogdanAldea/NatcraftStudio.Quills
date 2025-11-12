namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class FilePropertyRequirement
    : AbstractPropertyRequirement<FilePropertyRequirement, string>
{
    public string Url { get; private set; }

    public FilePropertyRequirement WithUrl(string url)
    {
        Url = url;
        return this;
    }
}