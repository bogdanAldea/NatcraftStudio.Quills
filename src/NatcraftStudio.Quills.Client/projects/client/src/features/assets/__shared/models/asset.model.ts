import { IntVerbose } from "../../../../apis/game/campaigns";

export interface AssetRequestModel {
    name: string;
    tags: string;
    pictureFile: string;
    assetCode: number;
    publication: IntVerbose;
    library: string;
    definition: string;
    template: string;
}