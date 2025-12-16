import { Observable } from "rxjs";
import { AssetRequirementResponse } from "../../../apis/catalog/assets";
import { AssetRequestModel } from "../../../features/assets/__shared/models/asset.model";

export interface IAssetProxy {
    getAssetRequirements(id: string, campaignId: string): Observable<AssetRequirementResponse>;

    createAsset(request: AssetRequestModel): Observable<string>;

    editAsset(id: string, request: AssetRequestModel): Observable<string>;
}