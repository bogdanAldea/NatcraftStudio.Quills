import { InjectionToken } from "@angular/core";
import { IPlayerProxy } from "./player-proxy.abstract";

const PLAYER_PROXY_NAME = "PLAYER_PROXY";
export const PLAYER_PROXY = new InjectionToken<IPlayerProxy>(PLAYER_PROXY_NAME);