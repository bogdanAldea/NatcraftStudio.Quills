import { Component, inject, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { SIDEBAR_FACADE } from '../toolbars.tokens';
import { IToolbarFacadeService, SidebarViewModel } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { IGroup, ILink, LinkGroupTemplate, LinkResult } from '@nat/ui';

@Component({
  selector: 'natlib-sidebar',
  imports: [
    CommonModule,
    LinkGroupTemplate
  ],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
})
export class Sidebar implements OnInit {
  private facade = inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);
  public viewModel: Observable<SidebarViewModel> | undefined;
  
  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  trackGroup = (group: IGroup<ILink<LinkResult>>) => group.id; 
}
