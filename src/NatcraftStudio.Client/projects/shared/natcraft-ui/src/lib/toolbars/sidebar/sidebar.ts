import { Component, inject, OnInit } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { SIDEBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, ISidebarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { Observable, tap } from 'rxjs';
import { IBaseLink, ILink, ILinkGroup, LinkGroupTemplate, LinkResult, SidebarLink } from '@shared/natcraft-ui';

@Component({
  selector: 'lib-sidebar',
  imports: [CommonModule, LinkGroupTemplate],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss'
})
export class Sidebar implements OnInit {
  private facade = inject<IToolbarFacadeService<ISidebarViewModel>>(SIDEBAR_FACADE);
  public viewModel: Observable<ISidebarViewModel> | undefined;

  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  trackGroup = (g: ILinkGroup<IBaseLink<LinkResult>>) => g.id; 
}
