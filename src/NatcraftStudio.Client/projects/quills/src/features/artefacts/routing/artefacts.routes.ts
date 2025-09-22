import { Route } from "@angular/router";

export const ARTEFACTS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/artefacts-list-page/artefacts-list-page').then(page => page.ArtefactsListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/artefacts-add-edit-page/artefacts-add-edit-page').then(page => page.ArtefactsAddEditPage)
    },
]

export const ARTEFACT_DETAIL_ROUTES: Route[] = [
    {
        path: 'entries',
        loadComponent: () => import('../pages/artefacts-entries-page/artefacts-entries-page').then(page => page.ArtefactsEntriesPage)
    },

    {
        path: 'edit',
        loadComponent: () => import('../pages/artefacts-add-edit-page/artefacts-add-edit-page').then(page => page.ArtefactsAddEditPage)
    },
]