import { Observable } from "rxjs";
import { LocalCache } from "../../caching/local.cache";
import { UserViewModel } from "./user.types";
import { InjectionToken } from "@angular/core";

export const USER_PROXY =
  new InjectionToken<IUserProxy>('USER_PROXY');

export interface IUserProxy {
    readonly userContext: LocalCache<string, UserViewModel>;

    getUserContext(): Observable<UserViewModel>;
}