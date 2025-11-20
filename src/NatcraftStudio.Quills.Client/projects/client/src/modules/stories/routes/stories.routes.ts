import { Route } from "@angular/router";

export const STORIES_ROUTES: Route[] = [
    {
        path: '',
        data: { breadcrumb: 'All', accessRole: [0] },
        loadComponent: () => import('../pages/stories-shell-page/stories-shell-page').then(component => component.StoriesShellPage)
    },

    {
        path: ':storyId',
        data: { accessRole: [0] },
        loadComponent: () => import('../pages/stories-detail-shell-page/stories-detail-shell-page').then(component => component.StoriesDetailShellPage),
    }
]