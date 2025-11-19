import { Widget } from "../widgets.types";
import { DropdownItem, DropdownWidget } from "./dropdown-widget";

export class DropdownWidgetModel
  extends Widget<{ channelId: string, selectedId: string, label: string, items: DropdownItem[] }, typeof DropdownWidget> {

  constructor(channelId: string, selectedId: string, label: string, items: DropdownItem[]) {
    super(channelId, DropdownWidget, { channelId, selectedId, label, items });
  }
}
