import { Link } from "../abstract-link/abstract-link.models";
import { AbstractLinkContext } from "../abstract-link/abstract-link.type";
import { NavLinkOptions } from "./nav-link.options";

export class NavLinkContext extends AbstractLinkContext<NavLinkOptions> {
    constructor(model: Link, kind: string, options: NavLinkOptions) {
        super(model, kind, options)
      }
}