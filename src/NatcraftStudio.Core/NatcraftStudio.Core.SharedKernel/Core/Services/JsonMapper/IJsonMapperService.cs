namespace NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;

public interface IJsonMapperService
{
    TDeserialized Deserialize<TDeserialized>(string json);
    string Serialize<TDeserialized>(TDeserialized entity);
}