using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Common;

public record struct AffiliationId(Guid Value) : IGuidId;

public record struct ArtefactId(Guid Value) : IGuidId;

public record struct AssetId(Guid Value) : IGuidId;

public record struct CampaignId(Guid Value) : IGuidId;

public record struct CharacterId(Guid Value) : IGuidId;

public record struct DocumentableId(Guid Value) : IGuidId;

public record struct FactionId(Guid Value) : IGuidId;

public record struct FolderId(Guid Value) : IGuidId;

public record struct FolderItemId(Guid Value) : IGuidId;

public record struct InviteId(Guid Value) : IGuidId;

public record struct MapId(Guid Value) : IGuidId;

public record struct MapPinId(Guid Value) : IGuidId;

public record struct NoteId(Guid Value) : IGuidId;

public record struct ParticipantId(Guid Value) : IGuidId;

public record struct PlayerId(Guid Value) : IGuidId;

public record struct PlayingCharacterId(Guid Value) : IGuidId;

public record struct LibraryId(Guid Value) : IGuidId;

public record struct LocationId(Guid Value) : IGuidId;

public record struct StoryId(Guid Value) : IGuidId;