import { InjectionToken } from "@angular/core";
import { ICampaignProxy } from "./campaign-proxy.abstract";

const CAMPAIGN_PROXY_NAME = "CAMPAIGN_PROXY";
export const CAMPAIGN_PROXY = new InjectionToken<ICampaignProxy>(CAMPAIGN_PROXY_NAME);