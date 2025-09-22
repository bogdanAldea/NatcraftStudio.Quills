import { Route } from "@angular/router";

export const FACTIONS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/factions-list-page/factions-list-page').then(page => page.FactionsListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/factions-add-edit-page/factions-add-edit-page').then(page => page.FactionsAddEditPage)
    },

    // {
    //     path: ':factionId',
    //     loadComponent: () => import('../../../shared/pages/asset-shell-page/asset-shell-page').then(page => page.AssetShellPage),
    //     children: [
    //         {
    //             path: 'entries',
    //             loadComponent: () => import('../pages/factions-entries-page/factions-entries-page').then(page => page.FactionsEntriesPage)
    //         },

    //         {
    //             path: 'edit',
    //             loadComponent: () => import('../pages/factions-add-edit-page/factions-add-edit-page').then(page => page.FactionsAddEditPage)
    //         },
    //     ]
    // }
]

export const FACTIONS_DETAIL_ROUTES: Route[] = [
    {
        path: 'entries',
        loadComponent: () => import('../pages/factions-entries-page/factions-entries-page').then(page => page.FactionsEntriesPage)
    },

    {
        path: 'edit',
        loadComponent: () => import('../pages/factions-add-edit-page/factions-add-edit-page').then(page => page.FactionsAddEditPage)
    },
]