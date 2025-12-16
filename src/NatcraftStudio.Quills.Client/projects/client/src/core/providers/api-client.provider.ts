import { Provider } from "@angular/core";
import { CAMPAIGN_API_BASE_URL, CampaignApiClient } from "../../apis/game/campaigns";
import { environment } from "../../environments/environment";
import { LIBRARY_API_BASE_URL, LibraryApiClient } from "../../apis/catalog/library";
import { ACCOUNT_API_BASE_URL, AccountApiClient } from "../../apis/system/accounts";
import { PLAYER_API_BASE_URL, PlayerApiClient } from "../../apis/game/players";
import { ASSET_API_BASE_URL, AssetApiClient } from "../../apis/catalog/assets";

export class ApiClientProvider {
    static provideCampaignApiClient(): Provider[] {
        return [
            CampaignApiClient,
            { provide: CAMPAIGN_API_BASE_URL, useValue: environment.apiUrl },
        ]
    }

    static provideLibraryApiClient(): Provider[] {
        return [
            LibraryApiClient,
            { provide: LIBRARY_API_BASE_URL, useValue: environment.apiUrl },
        ]
    }

    static provideAccountApiClient(): Provider[] {
        return [
            AccountApiClient,
            { provide: ACCOUNT_API_BASE_URL, useValue: environment.apiUrl },
        ]
    }

    static providePlayerApiClient(): Provider[] {
        return [
            PlayerApiClient,
            { provide: PLAYER_API_BASE_URL, useValue: environment.apiUrl },
        ]
    }

    static provideAssetApiClient(): Provider[] {
        return [
            AssetApiClient,
            { provide: ASSET_API_BASE_URL, useValue: environment.apiUrl },
        ]
    }
}