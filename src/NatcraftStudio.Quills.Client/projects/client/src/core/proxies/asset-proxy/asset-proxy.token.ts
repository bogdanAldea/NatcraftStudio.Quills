import { InjectionToken } from "@angular/core";
import { IAssetProxy } from "./asset-proxy.abstract";

const ASSET_PROXY_NAME = "ASSET_PROXY";
export const ASSET_PROXY = new InjectionToken<IAssetProxy>(ASSET_PROXY_NAME);