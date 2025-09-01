using NatcraftStudio.SharedKernel.Core.Services.JsonMapper;
using Newtonsoft.Json;

namespace NacraftStudio.Api.Services.JsonMapperService;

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