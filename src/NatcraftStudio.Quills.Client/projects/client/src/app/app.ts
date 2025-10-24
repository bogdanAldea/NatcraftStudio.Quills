import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Imagebar, IMAGEBAR_FACADE, ImagebarFacadeService, ImagebarViewModel, Infobar, INFOBAR_FACADE, InfobarFacadeService, InfobarViewModel, IToolbarFacadeService, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, SidebarViewModel, Topbar, TOPBAR_FACADE, TopbarFacadeService, TopbarViewModel } from '@nat/ui';
import { linkGroups } from './app.links';

@Component({
  selector: 'nat-root',
  imports: [RouterOutlet, Sidebar],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  providers: [
    Sidebar,
    SidebarFacadeService,
    TopbarFacadeService,
    InfobarFacadeService,
    ImagebarFacadeService,
    { provide: SIDEBAR_FACADE, useExisting: SidebarFacadeService },
    { provide: TOPBAR_FACADE, useExisting:  TopbarFacadeService },
    { provide: INFOBAR_FACADE, useExisting: InfobarFacadeService },
    { provide: IMAGEBAR_FACADE, useExisting: ImagebarFacadeService }
  ]
})
export class App {
  protected readonly title = signal('client');

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<SidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<TopbarViewModel>>(TOPBAR_FACADE);

  private readonly infobarFacade = 
    inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);

  private readonly picturebarFacade = 
    inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);

  ngOnInit() {
    this.sidebarFacade.setModel({
      groups: linkGroups
    })
  }
}
