import { Route } from "@angular/router";

export const LOCATIONS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/locations-list-page/locations-list-page').then(page => page.LocationsListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/locations-add-edit-page/locations-add-edit-page').then(page => page.LocationsAddEditPage)
    },

    {
        path: ':locationId',
        loadComponent: () => import('../../../shared/pages/asset-shell-page/asset-shell-page').then(page => page.AssetShellPage),
        children: [
            {
                path: 'entries',
                loadComponent: () => import('../pages/locations-entries-page/locations-entries-page').then(page => page.LocationsEntriesPage)
            },

            {
                path: 'edit',
                loadComponent: () => import('../pages/locations-add-edit-page/locations-add-edit-page').then(page => page.LocationsAddEditPage)
            },
        ]
    }
]