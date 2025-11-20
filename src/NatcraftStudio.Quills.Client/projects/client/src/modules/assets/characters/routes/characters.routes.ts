import { Route } from "@angular/router";

export const CHARACTERS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../../pages/asset-shell-page/asset-shell-page').then(component => component.AssetShellPage),
        children: [
            {
                path: '',
                data: { breadcrumb: 'All', accessRole: [0, 1] },
                loadComponent: () => import('../../pages/asset-list-page/asset-list-page').then(component => component.AssetListPage),
            },

            {
                path: 'new',
                data: { breadcrumb: 'New', accessRole: [0] },
                loadComponent: () => import('../../pages/asset-form-page/asset-form-page').then(component => component.AssetFormPage),
            },
        ]
    },

    {
        path: ':assetId',
        loadComponent: () => import('../../pages/asset-detail-shell-page/asset-detail-shell-page').then(component => component.AssetDetailShellPage),
        children: [
            {
                path: 'edit',
                loadComponent: () => import('../../pages/asset-form-page/asset-form-page').then(component => component.AssetFormPage)
            },

            {
                path: 'entries',
                loadComponent: () => import('../../pages/assets-entries-page/assets-entries-page').then(component => component.AssetsEntriesPage)
            },

            {
                path: 'delete',
                loadComponent: () => import('../../pages/assets-delete-page/assets-delete-page').then(component => component.AssetsDeletePage)
            }
        ]
    }
]