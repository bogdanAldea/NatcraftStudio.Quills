import { Observable } from "rxjs";
import { LocalCache } from "../../caching/local.cache";
import { UserViewModel } from "./user.types";

export interface IUserProxy {
    readonly userContext: LocalCache<string, UserViewModel>;

    getUserContext(): Observable<UserViewModel>;
}