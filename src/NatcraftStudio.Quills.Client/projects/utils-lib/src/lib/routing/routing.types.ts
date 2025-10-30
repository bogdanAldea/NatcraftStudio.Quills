export interface RouteContext {
    url: string;
    params: Record<string, any>;
    data:   Record<string, any>;
    query:  Record<string, any>;
}