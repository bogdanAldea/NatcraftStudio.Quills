import { InjectionToken } from "@angular/core";
import { ICampaignLibraryProxy, ILibraryProxy } from "./library-proxy.abstract";

const LIBRARY_PROXY_NAME = "LIBRARY_PROXY";
export const LIBRARY_PROXY = new InjectionToken<ILibraryProxy>(LIBRARY_PROXY_NAME);

const LIBRARY_CAMPAIGN_PROXY_NAME = "LIBRARY_CAMPAIGN_PROXY";
export const LIBRARY_CAMPAIGN_PROXY = new InjectionToken<ICampaignLibraryProxy>(LIBRARY_CAMPAIGN_PROXY_NAME);