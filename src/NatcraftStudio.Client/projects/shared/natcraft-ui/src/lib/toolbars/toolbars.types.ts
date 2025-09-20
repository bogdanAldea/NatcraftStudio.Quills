import { BehaviorSubject, filter, Observable } from "rxjs";
import { SystemApp } from "@shared/natcraft-util";
import { Injectable } from "@angular/core";
import { ILinkGroup } from "../links/links.group.types";
import { IBaseLink, LinkResult, ILink } from "../links/links.link.types";
import { AccountResponse} from '@shared/natcraft-auth';

export interface IToolbarViewModel {
    systemApp: SystemApp;
}

export interface ISidebarViewModel extends IToolbarViewModel {
    linkGroups?: ILinkGroup<IBaseLink<LinkResult>>[];
    footerLink?: ILink<LinkResult>; 
}

export interface ITopbarViewModel extends IToolbarViewModel {
    breadCrumbs: any;
    genericLinks: ILink<LinkResult>[];
    account: Observable<AccountResponse>;
}

export interface IPicturebarViewModel {
    shouldShow: boolean;
    picture?: string | undefined;
}

export interface IToolbarFacadeService<TViewModel> {
    getModel(): Observable<TViewModel>;
    setModel(model: TViewModel): void;
}

@Injectable()
export class SidebarFacadeService implements IToolbarFacadeService<ISidebarViewModel> {
    private readonly model$ = new BehaviorSubject<ISidebarViewModel | null>(null);
    
    getModel(): Observable<ISidebarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is ISidebarViewModel => v !== null && !!v.systemApp)
        );
    }

    setModel(model: ISidebarViewModel): void {
        this.model$.next(model);
    }
}

@Injectable()
export class TopBarFacadeService implements IToolbarFacadeService<ITopbarViewModel> {
    private readonly model$ = new BehaviorSubject<ITopbarViewModel | null>(null);

    getModel(): Observable<ITopbarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is ITopbarViewModel => v !== null)
        );
    }
    
    setModel(model: ITopbarViewModel): void {
        this.model$.next(model);
    }
}

@Injectable()
export class PictureBarFacadeService implements IToolbarFacadeService<IPicturebarViewModel> {
    private readonly model$ = new BehaviorSubject<IPicturebarViewModel | null>(null);

    getModel(): Observable<IPicturebarViewModel> {
        return this.model$.asObservable().pipe(
            filter((v): v is IPicturebarViewModel => v !== null)
        );
    }

    setModel(model: IPicturebarViewModel): void {
        this.model$.next(model);
    }
}