import { InjectionToken } from "@angular/core";
import { IUserFacade } from "./user.facade.abstract";

const USER_FACADE_NAME = "USER_FACADE";
export const USER_FACADE = new InjectionToken<IUserFacade>(USER_FACADE_NAME);