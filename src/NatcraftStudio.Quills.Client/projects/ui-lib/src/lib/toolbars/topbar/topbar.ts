import { Component, inject } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions, LinkResult, TopbarLink } from '@nat/ui';
import { Observable } from 'rxjs';
import { TOPBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, TopbarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { LinkRenderTemplate } from '../../links/link-render-template/link-render-template';
import { Link } from '../../links/link/link';

@Component({
  selector: 'natlib-topbar',
  imports: [
    CommonModule,
    TopbarLink,
    LinkRenderTemplate,
    Link
  ],
  templateUrl: './topbar.html',
  styleUrl: './topbar.scss',
})
export class Topbar {
  private facade = inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);
  public viewModel: Observable<TopbarViewModel> | undefined;
  breadcrumbs: string[] = ["Campaigns", "New Campaign"]

  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  trackLink = (link: BaseLinkContext<BaseLinkOptions>) => link.link.id; 
}
