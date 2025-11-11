import { Widget } from "../widgets.types";
import { DropdownItem, DropdownWidget } from "./dropdown-widget";

export class DropdownWidgetModel
  extends Widget<{ channelId: string, items: DropdownItem[], selectedId: string }, typeof DropdownWidget> {

  constructor(channelId: string, items: DropdownItem[], selectedId: string) {
    super(channelId, DropdownWidget, { channelId, items, selectedId });
  }
}
