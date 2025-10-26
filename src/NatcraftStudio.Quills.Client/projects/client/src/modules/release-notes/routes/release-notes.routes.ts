import { Route } from "@angular/router";

export const RELEASE_NOTES_ROUTES: Route[] = [
        {
        path: '',
        loadComponent: () => import('../pages/release-notes-page/release-notes-page').then(component => component.ReleaseNotesPage)
    }
]