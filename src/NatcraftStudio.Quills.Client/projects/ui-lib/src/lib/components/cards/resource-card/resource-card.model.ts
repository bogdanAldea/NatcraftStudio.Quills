import { ResourceCardKind } from "./resource-card.enums";

export interface CommonCardViewModel {
    id: string;
    name: string;
    tags: string;
    picture: string;
    route: string;
    kind: ResourceCardKind;
}

export interface CampaignCardViewModel extends CommonCardViewModel {
    activity: string;
    synopsis: string;
    mode: string;
    players: string[];
}

export interface CharacterViewModel extends CommonCardViewModel {}

export interface FactionViewModel extends CommonCardViewModel {}

export interface LocationViewModel extends CommonCardViewModel {}

export interface ArtefactViewModel extends CommonCardViewModel {}

export interface ResourceCardViewModel {
    id: string;
    name: string;
    synopsis: string;
    activity: string;
    mode: string;
    tags: string;
    picture: string;
    players: string[];
    route: string;
}