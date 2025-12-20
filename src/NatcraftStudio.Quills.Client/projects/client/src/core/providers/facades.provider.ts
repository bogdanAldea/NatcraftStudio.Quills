import { Provider } from "@angular/core";
import { USER_FACADE } from "../auth/facades/user.facade.token";
import { UserFacade } from "../auth/facades/user.facade.class";

export class FacadeProvider {
    public static provideServices(): Provider[] {
        return [
            this.provideUserContextFacade(),
        ]
    }

    private static provideUserContextFacade(): Provider {
        return { provide: USER_FACADE, useClass: UserFacade }
    }
}