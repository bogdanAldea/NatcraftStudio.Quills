import { Route } from "@angular/router";

export const LIBRATIES_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/libraries-shell-page/libraries-shell-page').then(component => component.LibrariesShellPage),
        children: [
            {
                path: '',
                loadComponent: () => import('../pages/libraries-list-page/libraries-list-page').then(component => component.LibrariesListPage)
            },

            {
                path: 'new',
                data: { breadcrumb: 'New', accessRole: [0] },
                loadComponent: () => import('../pages/libraries-form-page/libraries-form-page').then(component => component.LibrariesFormPage)
            }
        ]
    },

    {
        path: ':libraryId',
        loadComponent: () => import('../pages/libraries-detail-shell-page/libraries-detail-shell-page').then(component => component.LibrariesDetailShellPage),
        children: [
            {
                path: 'edit',
                data: { breadcrumb: 'Edit', accessRole: [0], isEditMode: true },
                loadComponent: () => import('../pages/libraries-form-page/libraries-form-page').then(component => component.LibrariesFormPage),
            },

            {
                path: 'delete',
                data: { breadcrumb: 'Delete', accessRole: [0] },
                loadComponent: () => import('../pages/libraries-delete-page/libraries-delete-page').then(component => component.LibrariesDeletePage),
            }
        ]
    }
]