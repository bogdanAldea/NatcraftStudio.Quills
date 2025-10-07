namespace NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

public interface IEventMessageMapperRegistrar
{
    void Register(EventMessageMappingBuilder builder);
}