import { Component, inject } from '@angular/core';
import { ILink, LinkRenderTemplate, LinkResult, TopbarLink } from '@shared/natcraft-ui';
import { Observable } from 'rxjs';
import { TOPBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, ITopbarViewModel, ISidebarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'lib-topbar',
  imports: [CommonModule, TopbarLink, LinkRenderTemplate],
  templateUrl: './topbar.html',
  styleUrl: './topbar.scss'
})
export class Topbar {
  private facade = inject<IToolbarFacadeService<ITopbarViewModel>>(TOPBAR_FACADE);
  public viewModel: Observable<ITopbarViewModel> | undefined;

  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  trackLink = (link: ILink<LinkResult>) => link.id; 
}
