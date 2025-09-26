using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using Newtonsoft.Json;

namespace NatcraftStudio.Core.Api.Services.JsonMapper;

public class JsonMapperService : IJsonMapperService
{
    public TDeserialized Deserialize<TDeserialized>(string json)
    {
        var deserialized = JsonConvert.DeserializeObject<TDeserialized>(json);
        if (deserialized == null)
        {
            throw new InvalidOperationException("Failed to deserialize the request data.");
        }

        return deserialized;
    }

    public string Serialize<TDeserialized>(TDeserialized entity)
    {
        return JsonConvert.SerializeObject(entity);
    }
}