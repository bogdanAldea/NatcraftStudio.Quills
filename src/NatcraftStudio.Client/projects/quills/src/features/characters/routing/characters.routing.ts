import { Route } from "@angular/router";

export const CHARACTER_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/character-list-page/character-list-page').then(page => page.CharacterListPage)
    },

    {
        path: 'new',
        loadComponent: () => import('../pages/character-add-edit-page/character-add-edit-page').then(page => page.CharacterAddEditPage)
    },

    {
        path: ':characterId',
        loadComponent: () => import('../../../shared/pages/asset-shell-page/asset-shell-page').then(page => page.AssetShellPage),
        children: [
            {
                path: 'entries',
                loadComponent: () => import('../pages/character-entries-page/character-entries-page').then(page => page.CharacterEntriesPage)
            },

            {
                path: 'edit',
                loadComponent: () => import('../pages/character-add-edit-page/character-add-edit-page').then(page => page.CharacterAddEditPage)
            },
        ]
    }
]