import { InjectionToken } from "@angular/core";
import { IToolbarFacadeService, ISidebarViewModel, ITopbarViewModel, IPicturebarViewModel } from "./toolbars.types";

export const SIDEBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<ISidebarViewModel>>('SIDEBAR_FACADE');

export const TOPBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<ITopbarViewModel>>('TOPBAR_FACADE');

export const PICTUREBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<IPicturebarViewModel>>('PICTUREBAR_FACADE');