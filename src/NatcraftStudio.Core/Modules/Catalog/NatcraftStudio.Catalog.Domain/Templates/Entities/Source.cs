using NatcraftStudio.Catalog.Domain.__Common;

namespace NatcraftStudio.Catalog.Domain.Templates.Entities;

public record Source(
    AssetTemplateId TemplateId,
    Guid CreatedById,
    string CreatedByName);