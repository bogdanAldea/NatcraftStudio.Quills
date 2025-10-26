import { A, C } from "@angular/cdk/keycodes";
import { Route } from "@angular/router";

export const ARTEFACTS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../../pages/asset-list-page/asset-list-page').then(component => component.AssetListPage),
    },

    {
        path: 'new',
        loadComponent: () => import('../../pages/asset-form-page/asset-form-page').then(component => component.AssetFormPage),
    },

    {
        path: ':assetId',
        loadComponent: () => import('../../pages/asset-detail-shell-page/asset-detail-shell-page').then(component => component.AssetDetailShellPage),
        children: [
            {
                path: 'edit',
                loadComponent: () => import('../../pages/asset-form-page/asset-form-page').then(component => component.AssetFormPage)
            }
        ]
    }
]