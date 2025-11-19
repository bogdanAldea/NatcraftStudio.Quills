import { Component, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { TOPBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, TopbarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { BreadcrumbService } from '@nat/utils';
import { BreadcrumbModule } from 'primeng/breadcrumb';
import { TemplateLink } from '../../linking/links/template-link/template-link';
import { AbstractLinkContext } from '../../linking/types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../linking/groups/types/group.abstract';

@Component({
  selector: 'natlib-topbar',
  imports: [
    CommonModule,
    BreadcrumbModule,
    TemplateLink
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

  trackLink = (link: AbstractLinkContext<BaseLinkOptions>) => link.baseModel.id; 
}
