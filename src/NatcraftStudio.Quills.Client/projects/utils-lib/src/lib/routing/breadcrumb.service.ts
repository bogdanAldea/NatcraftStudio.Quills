import { Injectable } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs/operators';
import { BehaviorSubject } from 'rxjs';
import { MenuItem } from 'primeng/api';

@Injectable({ providedIn: 'root' })
export class BreadcrumbService {
  private readonly _items = new BehaviorSubject<MenuItem[]>([]);
  readonly items$ = this._items.asObservable();

  constructor(private router: Router, private route: ActivatedRoute) {
    this.router.events
      .pipe(filter(e => e instanceof NavigationEnd))
      .subscribe(() => {
        const crumbs = this.buildBreadCrumbs(this.route.root);
        this._items.next(crumbs);
      });
  }

private buildBreadCrumbs(
  route: ActivatedRoute,
  url: string = '',
  breadcrumbs: MenuItem[] = []
): MenuItem[] {
  const routeConfig = route.routeConfig;

  // 1. Build the segment for this route (even if no breadcrumb label)
  let path = routeConfig?.path ?? '';

  if (path) {
    const segments = path.split('/').map(seg => {
      if (!seg.startsWith(':')) return seg;

      const paramName = seg.substring(1);
      return route.snapshot.params[paramName] ?? seg;
    });

    // accumulate url
    url = `${url}/${segments.join('/')}`;
  }

  // 2. If route has a breadcrumb label, add a MenuItem pointing to the accumulated url
  const label = routeConfig?.data?.['breadcrumb'] as string | undefined;
  if (label) {
    breadcrumbs.push({
      label,
      routerLink: url
    });
  }

  // 3. Recurse into children
  if (route.firstChild) {
    return this.buildBreadCrumbs(route.firstChild, url, breadcrumbs);
  }

  return breadcrumbs;
}


}
