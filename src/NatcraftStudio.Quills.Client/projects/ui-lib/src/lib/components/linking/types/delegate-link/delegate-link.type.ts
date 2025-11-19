import { Link } from "../abstract-link/abstract-link.models";
import { AbstractLinkContext } from "../abstract-link/abstract-link.type";
import { DelegateLinkOptions } from "./delegate-link.options";

export class DelegateLinkContext extends AbstractLinkContext<DelegateLinkOptions> {
  constructor(model: Link, kind: string, options: DelegateLinkOptions) {
    super(model, kind, options)
  }
}