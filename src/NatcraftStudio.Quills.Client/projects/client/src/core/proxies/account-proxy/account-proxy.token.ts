import { InjectionToken } from "@angular/core";
import { IAccountProxy } from "./account-proxy.abstract";

const ACCOUNT_PROXY_NAME = "ACCOUNT_PROXY";
export const ACCOUNT_PROXY = new InjectionToken<IAccountProxy>(ACCOUNT_PROXY_NAME);