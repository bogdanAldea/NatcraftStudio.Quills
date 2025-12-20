import { Route } from '@angular/router';
import { AssetCode } from '../../../__shared/models/asset.enum';

export const CHARACTERS_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../../../assets-shell/assets-shell').then(component => component.AssetsShell),
        children: [
            {
                path: '',
                data: {assetCode: AssetCode.Character},
                loadComponent: () => import('../../../asset-vault/asset-vault').then(component => component.AssetVault)
            },

            {
                path: 'new',
                data: { breadcrumb: 'New', accessRole: [0] },
                loadComponent: () => import('../../../asset-editor/asset-editor').then(component => component.AssetEditor),
            },
        ]
    },

    {
        path: ':assetId',
        loadComponent: () => import('../../../asset-shell/asset-shell').then(component => component.AssetShell),
        children: [
            {
                path: 'edit',
                data: {isEditMode: true, breadcrumb: 'Edit', accessRole: [0]},
                loadComponent: () => import('../../../asset-editor/asset-editor').then(component => component.AssetEditor)
            },

            {
                path: 'entries',
                loadComponent: () => import('../../../asset-entries/asset-entries').then(component => component.AssetEntries)
            },

            {
                path: 'overview',
                loadComponent: () => import('../../../asset-overview/asset-overview').then(component => component.AssetOverview)
            },

            {
                path: 'settings',
                loadComponent: () => import('../../../asset-settings/asset-settings').then(component => component.AssetSettings)
            }
        ]
    }
]