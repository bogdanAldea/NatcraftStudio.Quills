import { Injectable } from "@angular/core";
import { BehaviorSubject, filter, Observable } from "rxjs";
import { Widget } from "../widgets/widgets.types";
import { BaseLinkOptions, IGroup } from "../linking/groups/types/group.abstract";
import { AbstractLinkContext } from "../linking/types/abstract-link/abstract-link.type";

export interface SidebarViewModel {
    groups?: IGroup[];
}

export interface TopbarViewModel {
    links: AbstractLinkContext<BaseLinkOptions>[];
}

export interface InfobarViewModel<W extends Widget<any, any> = Widget<any, any>> {
  widgets: W[];
}

export interface ExplorebarViewModel {
    links: AbstractLinkContext<BaseLinkOptions>[];
}

export interface ImagebarViewModel {
    shouldShow: boolean;
    picture?: string | undefined;
}

export interface IToolbarFacadeService<TViewModel> {
    getModel(): Observable<TViewModel>;
    setModel(model: TViewModel): void;
}

export interface IUpdatableToolbarFacadeService<TViewModel> extends IToolbarFacadeService<TViewModel> {
    patchModel(patch: Partial<InfobarViewModel>): void;
    updateWidget<T extends Widget<any, any>>(id: string, updater: (w: T) => T): void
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

@Injectable({providedIn: 'root'})
export class InfobarFacadeService implements IUpdatableToolbarFacadeService<InfobarViewModel> {
    private readonly model$ = new BehaviorSubject<InfobarViewModel>({widgets: []});
    
    getModel(): Observable<InfobarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is InfobarViewModel => v !== null)
        );
    }

    setModel(model: InfobarViewModel): void {
        this.model$.next(model);
    }

    patchModel(patch: Partial<InfobarViewModel>): void {
        const curr = this.model$.value;
        const nextWidgets = patch.widgets
        ? this.mergeById(curr!.widgets, patch.widgets)
        : curr!.widgets;

        this.model$.next({ ...curr, ...patch, widgets: nextWidgets });
    }

    updateWidget<T extends Widget<any, any>>(
        id: string,
        updater: (w: T) => T
    ): void {
        const curr = this.model$.value;
        const widgets = curr!.widgets.map(w => (w.id === id ? updater(w as T) : w));
        this.model$.next({ ...curr, widgets });
    }

    private mergeById<T extends { id: string }>(
        existing: T[],
        incoming: Iterable<T>
        ): T[] {
        const map = new Map(existing.map(w => [w.id, w]));
        for (const w of incoming) {
            const prev = map.get(w.id);
            map.set(w.id, prev ? { ...prev, ...w } : w);
        }
        return Array.from(map.values());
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

@Injectable()
export class ExplorebarFacadeService implements IToolbarFacadeService<ExplorebarViewModel> {
    private readonly model$ = new BehaviorSubject<ExplorebarViewModel | null>(null);
    
    getModel(): Observable<ExplorebarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is ExplorebarViewModel => v !== null)
        );
    }

    setModel(model: ExplorebarViewModel): void {
        this.model$.next(model);
    }

}