import { InjectionToken } from "@angular/core";
import { ExplorebarViewModel, ImagebarViewModel, InfobarViewModel, IToolbarFacadeService, SidebarViewModel, TopbarViewModel } from "./toolbars.types";

export const SIDEBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<SidebarViewModel>>('SIDEBAR_FACADE');

export const TOPBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<TopbarViewModel>>('TOPBAR_FACADE');

export const IMAGEBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<ImagebarViewModel>>('IMAGEBAR_FACADE');

export const INFOBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<InfobarViewModel>>('INFOBAR_FACADE');

export const EXPLOREBAR_FACADE =
  new InjectionToken<IToolbarFacadeService<ExplorebarViewModel>>('EXPLOREBAR_FACADE');