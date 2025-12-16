import { Injectable } from "@angular/core";
import { BehaviorSubject, distinctUntilChanged, filter, map, Observable } from "rxjs";
import { DropdownItem } from "./widgets.index";

@Injectable({ providedIn: 'root' })
export class WidgetServiceBus<T> {
  public static CAMPAIGN_SELECTOR_CHANNEL = 'd39eccb3-b2d3-457c-8ea3-2326d1adbd96';
  public static LIBRARY_SELECTOR_CHANNEL = '6a09d1be-f89c-418c-a3b2-17319e8ad03f';
  public static ASSET_SELECTOR_CHANNEL = '831bf8f4-58fa-4f05-9d58-bd733c05e81d';

  private channels = new Map<string, BehaviorSubject<T | undefined>>();

  select(id: string, value: T | undefined): void {
    this.subject(id).next(value);
  }

  selected$(id: string): Observable<T | undefined> {
    return this.subject(id)
    .pipe(
        filter((item: any) => !!item && !!item.id),
        map((item: any) => item),
        distinctUntilChanged()
      )
  }

  private subject(id: string): BehaviorSubject<T | undefined> {
    let s = this.channels.get(id);
    if (!s) {
      s = new BehaviorSubject<T | undefined>(undefined);
      this.channels.set(id, s);
    }
    return s;
  }
}