import { ActivatedRoute } from "@angular/router";

export interface RouteContext {
    route: ActivatedRoute;
    url: string;
    params: Record<string, any>;
    data:   Record<string, any>;
}