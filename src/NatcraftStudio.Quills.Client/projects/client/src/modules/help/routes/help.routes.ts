import { Route } from "@angular/router";

export const HELP_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/help-page/help-page').then(component => component.HelpPage)
    }
]