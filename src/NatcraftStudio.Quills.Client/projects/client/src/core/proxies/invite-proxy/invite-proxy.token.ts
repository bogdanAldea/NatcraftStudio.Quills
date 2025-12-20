import { InjectionToken } from "@angular/core";
import { IInviteProxy } from "./invite-proxy.abstract";

const INVITE_PROXY_NAME = "INVITE_PROXY";
export const INVITE_PROXY = new InjectionToken<IInviteProxy>(INVITE_PROXY_NAME);