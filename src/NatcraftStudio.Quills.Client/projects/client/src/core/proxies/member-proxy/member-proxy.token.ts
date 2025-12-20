import { InjectionToken } from "@angular/core";
import { IMemberProxy } from "./member-proxy.abstract";

const MEMBER_PROXY_NAME = "MEMBER_PROXY";
export const MEMBER_PROXY = new InjectionToken<IMemberProxy>(MEMBER_PROXY_NAME);