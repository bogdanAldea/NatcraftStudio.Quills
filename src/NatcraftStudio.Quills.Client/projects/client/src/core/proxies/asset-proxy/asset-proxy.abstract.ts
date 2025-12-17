import { Observable } from "rxjs";
import { AssetRequirementResponse, PagedAssetResponse } from "../../../apis/catalog/assets";
import { AssetRequestModel } from "../../../features/assets/__shared/models/asset.model";
import { AssetCode } from "../../../features/assets/__shared/models/asset.enum";

export interface IAssetProxy {
    getAssetRequirements(id: string, campaignId: string): Observable<AssetRequirementResponse>;

    getAssets(libraryId: string, code: AssetCode, pageSize: number, currentPage: number): Observable<PagedAssetResponse> 

    createAsset(request: AssetRequestModel): Observable<string>;

    editAsset(id: string, request: AssetRequestModel): Observable<string>;
}