import { Observable } from "rxjs";
import { UserContextModel } from "./user.facade.model";

export interface IUserFacade {
    getUserContext(): Observable<UserContextModel>;
}