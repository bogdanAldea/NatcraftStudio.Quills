import { Widget } from "../widgets.types";
import { DropdownWidget } from "./dropdown-widget";

export class DropdownWidgetModel<T>
  extends Widget<{ channelId: string, items: T[] }, typeof DropdownWidget> {

  constructor(channelId: string, items: T[]) {
    super(channelId, DropdownWidget, { channelId, items });
  }
}
