import { Property } from "@nat/ui";

export interface LinkWithPermission {
  permissions: any[];
}

export interface LinkWithIcon {
  icon: string
}

export interface LinkWithLabel {
  label: string
}

export interface LinkWithDescription {
  description: string
}

export interface QuickLinkModel extends 
  LinkWithPermission, LinkWithIcon, LinkWithLabel, LinkWithDescription {}

export interface TopbarLinkModel extends
  LinkWithIcon {}

export interface SidebarLinkModel extends
  LinkWithPermission, LinkWithIcon, LinkWithLabel {}

export interface DetailLinkModel extends 
  LinkWithPermission, LinkWithIcon, LinkWithLabel {}

export class Link {
  private _id: string;
  private _isScoped: boolean;
  private _permissions: Property<any[]>;
  private _label: Property<string>;
  private _description: Property<string>;
  private _icon: Property<string>;

  constructor() {
    this._id = crypto.randomUUID();
    this._isScoped = false;
    this._permissions = {isRequired: false};
    this._label = {isRequired: false};
    this._description = {isRequired: false};
    this._icon = {isRequired: false};
  }

  get id(): string {
    return this._id;
  }

  get isScoped(): boolean {
    return this._isScoped;
  }

  get permissions(): Property<any[]> {
    return this._permissions;
  }

  get label(): Property<string> {
    return this._label;
  }

  get icon(): Property<string> {
    return this._icon;
  }

  get description(): Property<string> {
    return this._description;
  }

  withScoped() {
    this._isScoped = true

    return this;
  }

  withPermissions(value: any[]) {
    this._permissions = {
      isRequired: true,
      value: value
    }

    return this;
  }

  withLabel(value: string) {
    this._label = {
      isRequired: true,
      value: value
    }

    return this;
  }

  withDescription(value: string) {
    this._description = {
      isRequired: true,
      value: value
    }

    return this;
  }

  withIcon(value: string) {
    this._icon = {
      isRequired: true,
      value: value
    }

    return this;
  }
}