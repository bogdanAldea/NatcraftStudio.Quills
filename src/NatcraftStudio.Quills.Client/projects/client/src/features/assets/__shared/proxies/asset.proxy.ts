import { Observable, tap } from "rxjs";
import { ASSET_API_BASE_URL, AssetApiClient, AssetRequirementResponse, PagedAssetResponse } from "../../../../apis/catalog/assets";
import { IAssetProxy } from "../../../../core/proxies/asset-proxy/asset-proxy.abstract";
import { AssetRequestModel } from "../models/asset.model";
import { HttpClient } from "@angular/common/http";
import { inject } from "@angular/core";
import { Store } from "../../../../core/caching/store.cache";
import { AssetCode } from "../models/asset.enum";

export class AssetProxy implements IAssetProxy {
    private readonly client = inject(AssetApiClient);
    private readonly apiUrl = inject(ASSET_API_BASE_URL);
    private readonly httpClient = inject(HttpClient);

    private readonly requirements = new Store<string, AssetRequirementResponse>();
    private readonly assets = new Store<string, PagedAssetResponse>;
    
    getAssetRequirements(id: string, campaignId: string): Observable<AssetRequirementResponse> {
        return this.requirements.get(id, () => this.client.getAssetRequirementEndpoint(id, campaignId))
    }

    getAssets(libraryId: string, code: AssetCode, pageSize: number, currentPage: number): Observable<PagedAssetResponse> {
        const key = `${libraryId}_${code}_${pageSize}_${currentPage}`;
        return this.assets.get(key, () => this.client.getAssetsEndpoint(libraryId, code, pageSize, currentPage));
    }

    createAsset(request: AssetRequestModel): Observable<string> {
        const formData = this._mapRequestToFormData(request);

        return this._sendCeateAssetRequest(formData).pipe(
            tap(() => {
            })
        );
    }

    editAsset(id: string, request: AssetRequestModel): Observable<string> {
        const formData = this._mapRequestToFormData(request);

        return this._sendUpdateAssetRequest(id, formData).pipe(
            tap(() => {
            })
        );
    }

    private _sendCeateAssetRequest(request: FormData): Observable<string> {
        return this.httpClient.post<string>(`${this.apiUrl}/assets`, request);
    }

    private _sendUpdateAssetRequest(assetId: string, request: FormData): Observable<string> {
        return this.httpClient.patch<string>(`${this.apiUrl}/assets/${assetId}/update`, request);
    }

    private _mapRequestToFormData(request: AssetRequestModel): FormData {
        const formData = new FormData();

        formData.append("Name", request.name);
        formData.append("Tags", request.tags);
        formData.append("Publication", String(request.publication.value));
        formData.append("LibraryId", request.library);
        formData.append("AssetDefinitionId", request.definition);
        formData.append("AssetTemplateId", request.template);

        if (request.pictureFile) {
            formData.append("PictureFile", request.pictureFile);
        }

        return formData;
    }
}