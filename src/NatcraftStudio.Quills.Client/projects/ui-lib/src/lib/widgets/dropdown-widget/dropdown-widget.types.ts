import { Widget } from "../widgets.types";
import { DropdownWidget } from "./dropdown-widget";

export class DropdownWidgetModel<T>
  extends Widget<{ items: T[] }, typeof DropdownWidget> {

  constructor(id: string, items: T[]) {
    super(id, DropdownWidget, { items });
  }
}
