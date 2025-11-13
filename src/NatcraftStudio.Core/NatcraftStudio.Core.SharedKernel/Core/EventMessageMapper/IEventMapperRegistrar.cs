namespace NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

public interface IEventMapperRegistrar
{
    void Register(EventMessageMappingBuilder builder);
}