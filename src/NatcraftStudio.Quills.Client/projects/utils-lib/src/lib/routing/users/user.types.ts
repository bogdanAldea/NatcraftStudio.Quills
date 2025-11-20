export interface UserViewModel {
    account: AccountModel;
    members: MemberModel[];
    players: PlayerModel[];
}

export interface AccountModel {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    initials: string;
}

export interface MemberModel {
    memberId: string;
    campaignId: string;
    memberRole: IntVerboseModel;
    userIdentityId: string;
}

export interface IntVerboseModel {
    name: string;
    value: number;
}

export interface PlayerModel {
    playerId: string;
    campaignId: string;
    memberId: string;
    userIdentityId: string;
    characters: CharacterModel[];
}

export interface CharacterModel {
    characterId: string;
    playerId: string;
    isActive: boolean;
}