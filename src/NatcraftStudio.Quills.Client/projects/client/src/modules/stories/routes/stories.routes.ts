import { Route } from "@angular/router";

export const STORIES_ROUTES: Route[] = [
    {
        path: '',
        loadComponent: () => import('../pages/stories-shell-page/stories-shell-page').then(component => component.StoriesShellPage)
    },

    {
        path: ':storyId',
        loadComponent: () => import('../pages/stories-detail-shell-page/stories-detail-shell-page').then(component => component.StoriesDetailShellPage),
    }
]