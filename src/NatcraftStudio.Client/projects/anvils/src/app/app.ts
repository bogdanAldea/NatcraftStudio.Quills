import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterOutlet } from '@angular/router';
import { IToolbarFacadeService, ISidebarViewModel, SIDEBAR_FACADE, ITopbarViewModel, TOPBAR_FACADE, IPicturebarViewModel, PICTUREBAR_FACADE, RouteParamStore, ExecutableLink, SpinnerService } from '@shared/natcraft-ui';
import { SystemApps } from '@shared/natcraft-util';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('anvils');

  private spinner = inject(SpinnerService);

  private readonly sidebarFacade =
    inject<IToolbarFacadeService<ISidebarViewModel>>(SIDEBAR_FACADE);

  private readonly topbarFacade =
    inject<IToolbarFacadeService<ITopbarViewModel>>(TOPBAR_FACADE);

  private readonly picturebarFacade = 
    inject<IToolbarFacadeService<IPicturebarViewModel>>(PICTUREBAR_FACADE);

  constructor(
    private router: Router, 
    private route: ActivatedRoute,
    private routeParams: RouteParamStore) {}

  ngOnInit() {
    this.spinner.hide();

    this.sidebarFacade.setModel({
      systemApp: SystemApps.Anvils,
      footerLink: new ExecutableLink({
        id: "",
        icon: "icon-main-menu", 
        label: "", 
        action: () => console.log("executed")})
    })
  }
}
