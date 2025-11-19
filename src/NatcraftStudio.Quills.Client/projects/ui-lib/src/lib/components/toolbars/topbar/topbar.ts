import { Component, inject } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions, TopbarLink } from '@nat/ui';
import { Observable } from 'rxjs';
import { TOPBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, TopbarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { Link } from '../../links/link/link';
import { BreadcrumbService } from '@nat/utils';
import { BreadcrumbModule } from 'primeng/breadcrumb';

@Component({
  selector: 'natlib-topbar',
  imports: [
    CommonModule,
    BreadcrumbModule,
    Link
  ],
  templateUrl: './topbar.html',
  styleUrl: './topbar.scss',
})
export class Topbar {
  private breadcrumbService = inject(BreadcrumbService);
  private facade = inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);
  public viewModel: Observable<TopbarViewModel> | undefined;
  breadcrumbs: string[] = ["Campaigns", "New Campaign"]
  readonly items$ = this.breadcrumbService.items$;
  home = { icon: 'icon-overview', routerLink: ['/main'] };

  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  trackLink = (link: BaseLinkContext<BaseLinkOptions>) => link.link.id; 
}
