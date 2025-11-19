import { DetailLinkModel, Link, QuickLinkModel, SidebarLinkModel, TopbarLinkModel } from "./abstract-link.models";

export abstract class AbstractLinkContext<TOptions> {
  protected _baseModel: Link;
  protected readonly _kind: string;
  protected readonly _options: TOptions;

  protected constructor(link: Link, kind: string, options: TOptions) {
    this._baseModel = link;
    this._kind = kind;
    this._options = options;
  }

  get baseModel(): Link {
    return this._baseModel;
  }

  get kind(): string {
    return this._kind;
  }

  get options(): TOptions {
    return this._options;
  }

  asQuickLink(model: QuickLinkModel): AbstractLinkContext<TOptions> {
    this._baseModel = new Link()
      .withPermissions(model.permissions)
      .withIcon(model.icon)
      .withLabel(model.label)
      .withDescription(model.description)
      
    return this;
  }

  asTopBarLink(model: TopbarLinkModel): AbstractLinkContext<TOptions> {
    this._baseModel = new Link()
      .withIcon(model.icon)

    return this;
  }

  asSidebarLink(model: SidebarLinkModel): AbstractLinkContext<TOptions> {
    this._baseModel = new Link()
      .withPermissions(model.permissions)
      .withIcon(model.icon)
      .withLabel(model.label);

    return this;
  }

  asDetailLink(model: DetailLinkModel): AbstractLinkContext<TOptions> {
    this._baseModel = new Link()
      .withPermissions(model.permissions)
      .withIcon(model.icon)
      .withLabel(model.label);

    return this;
  }
}