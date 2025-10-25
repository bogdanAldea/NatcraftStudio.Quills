import { Injectable } from "@angular/core";
import { Group, IGroup, ILink, LinkResult, Sidebar, SidebarLink } from "@nat/ui";
import { BehaviorSubject, filter, Observable } from "rxjs";
import { Widget } from "../widgets/widgets.types";

export interface SidebarViewModel {
    groups?: IGroup<ILink<LinkResult>>[];
}

export interface TopbarViewModel {
    links: ILink<LinkResult>[];
}

export interface InfobarViewModel<W extends Widget<any, any> = Widget<any, any>> {
  widgets: ReadonlyArray<W>;
}

export interface ImagebarViewModel {
    shouldShow: boolean;
    picture?: string | undefined;
}

export interface IToolbarFacadeService<TViewModel> {
    getModel(): Observable<TViewModel>;
    setModel(model: TViewModel): void;
}

@Injectable()
export class SidebarFacadeService implements IToolbarFacadeService<SidebarViewModel> {
    private readonly model$ = new BehaviorSubject<SidebarViewModel | null>(null);
    
    getModel(): Observable<SidebarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is SidebarViewModel => v !== null)
        );
    }

    setModel(model: SidebarViewModel): void {
        this.model$.next(model);
    }
}

@Injectable()
export class TopbarFacadeService implements IToolbarFacadeService<TopbarViewModel> {
    private readonly model$ = new BehaviorSubject<TopbarViewModel | null>(null);
    
    getModel(): Observable<TopbarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is TopbarViewModel => v !== null)
        );
    }

    setModel(model: TopbarViewModel): void {
        this.model$.next(model);
    }
}

@Injectable()
export class InfobarFacadeService implements IToolbarFacadeService<InfobarViewModel> {
    private readonly model$ = new BehaviorSubject<InfobarViewModel | null>(null);
    
    getModel(): Observable<InfobarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is InfobarViewModel => v !== null)
        );
    }

    setModel(model: InfobarViewModel): void {
        this.model$.next(model);
    }
}

@Injectable()
export class ImagebarFacadeService implements IToolbarFacadeService<ImagebarViewModel> {
    private readonly model$ = new BehaviorSubject<ImagebarViewModel | null>(null);
    
    getModel(): Observable<ImagebarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is ImagebarViewModel => v !== null)
        );
    }

    setModel(model: ImagebarViewModel): void {
        this.model$.next(model);
    }
}