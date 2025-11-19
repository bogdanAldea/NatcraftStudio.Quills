import { Link } from "../abstract-link/abstract-link.models";
import { AbstractLinkContext } from "../abstract-link/abstract-link.type";
import { DialogLinkOptions } from "./dialog-link.options";

export class DialogLinkContext<TData, TComponent> extends AbstractLinkContext<DialogLinkOptions<TData, TComponent>> {
  constructor(model: Link, kind: string, options: DialogLinkOptions<TData, TComponent>) {
    super(model, kind, options)
  }
}