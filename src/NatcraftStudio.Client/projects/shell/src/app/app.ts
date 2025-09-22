import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterOutlet } from '@angular/router';
import { Infobar, Picturebar, PICTUREBAR_FACADE, PictureBarFacadeService, Sidebar, SIDEBAR_FACADE, SidebarFacadeService, Spinner, SpinnerService, Topbar, TOPBAR_FACADE, TopBarFacadeService } from '@shared/natcraft-ui';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Sidebar, Topbar, Picturebar, Infobar, Spinner],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  providers: [
    SidebarFacadeService,
    TopBarFacadeService,
    PictureBarFacadeService,
    { provide: SIDEBAR_FACADE, useExisting: SidebarFacadeService },
    { provide: TOPBAR_FACADE, useExisting: TopBarFacadeService },
    { provide: PICTUREBAR_FACADE, useExisting: PictureBarFacadeService }
  ],
})
export class App {
  protected readonly title = signal('shell');

  private readonly router = inject(Router);
  private readonly rootRoute = inject(ActivatedRoute);
  private readonly spinner = inject(SpinnerService);

  ngOnInit() {
      this.spinner.show();
    }
}
