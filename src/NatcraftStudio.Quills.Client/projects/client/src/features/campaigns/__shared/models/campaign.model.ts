import { IntVerbose } from "../../../../apis/game/campaigns";

export interface CampaignRequestModel {
    title: string;
    synopsis: string;
    tags: string;
    pictureFile: string;
    publication: IntVerbose;
    mode: IntVerbose;
}