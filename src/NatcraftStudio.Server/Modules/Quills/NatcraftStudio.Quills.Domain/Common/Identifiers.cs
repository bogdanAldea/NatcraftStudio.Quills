using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Common;

public record struct ArtefactId(Guid Value) : IGuidId;

public record struct AssetId(Guid Value) : IGuidId;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct CharacterId(Guid Value) : IGuidId;

public record struct DocumentableId(Guid Value) : IGuidId;

public record struct FactionId(Guid Value) : IGuidId;

public record struct FolderId(Guid Value) : IGuidId;

public record struct FolderItemId(Guid Value) : IGuidId;

public record struct InviteId(Guid Value) : IGuidId;

public record struct NoteId(Guid Value) : IGuidId;

public record struct PlayerId(Guid Value) : IGuidId;

public record struct LibraryId(Guid Value) : IGuidId;

public record struct LocationId(Guid Value) : IGuidId;