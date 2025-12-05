import { InjectionToken } from "@angular/core";
import { ILibraryProxy } from "./library-proxy.abstract";

const LIBRARY_PROXY_NAME = "LIBRARY_PROXY";
export const LIBRARY_PROXY = new InjectionToken<ILibraryProxy>(LIBRARY_PROXY_NAME);