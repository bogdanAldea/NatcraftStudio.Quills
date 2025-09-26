using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Story.Domain.Common;

public record struct ElementId(Guid Value) : IGuidId;

public record struct EdgeId(Guid Value) : IGuidId;

public record struct StoryId(Guid Value) : IGuidId;