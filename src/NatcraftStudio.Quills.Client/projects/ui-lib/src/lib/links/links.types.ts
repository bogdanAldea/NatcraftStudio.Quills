import { ComponentType } from "@angular/cdk/overlay";
import { MatDialogConfig } from "@angular/material/dialog";
import { UrlTree } from "@angular/router";

export type NavigationalLinkResult = string | readonly string[] | UrlTree;
export type ExecutableLinkResult = void;
export type LinkResult = NavigationalLinkResult | ExecutableLinkResult;

export interface NavLinkOptions {
  readonly route: string;
}

export interface DialogLinkOptions<TData, TComponent> {
  readonly data: TData;
  readonly component: ComponentType<TComponent>;
  readonly config?: Omit<MatDialogConfig<TData>, 'data'>;
}

export interface DelegateLinkOptions {
  delegate: () => any;
}

export type BaseLinkOptions = NavLinkOptions | DialogLinkOptions<any, any> | DelegateLinkOptions

export interface Property<T> {
  readonly isRequired: boolean;
  readonly value?: T;
}

export interface LinkId {
    readonly id: string;
    readonly isScoped: boolean;
    readonly permissions: any[];
}

export interface LinkLabel {
    readonly label: Property<string>;
    readonly description: Property<string>
}

export interface LinkIcon {
    readonly icon: Property<string>;
}

export interface LabeledLink extends LinkId, LinkLabel {}

export interface IconedLink extends LinkId, LinkIcon {}

export interface Link {
  readonly id: string;
  readonly isScoped: boolean;
  readonly permissions: Property<any[]>;
  readonly label: Property<string>;
  readonly description: Property<string>;
  readonly icon: Property<string>;
}

export abstract class BaseLinkContext<Toptions> {
  protected readonly _link: Link;
  protected readonly _kind: string;
  protected readonly _options: Toptions;

  protected constructor(link: Link, kind: string, options: Toptions) {
    this._link = link;
    this._kind = kind;
    this._options = options;
  }

  get link(): Link {
    return this._link;
  }

  get kind(): string {
    return this._kind;
  }

  get options(): Toptions {
    return this._options;
  }
}

export class DelegateLinkContext extends BaseLinkContext<DelegateLinkOptions> {
  constructor(link: Link, kind: string, options: DelegateLinkOptions) {
    super(link, kind, options)
  }

  static createQuickLink(
    permissions: any[],
    label: string,
    icon: string,
    description: string,
    options: DelegateLinkOptions
  ) {
    return new DelegateLinkContext({
      id: crypto.randomUUID(),
      isScoped: false,
      permissions: {
        isRequired: true,
        value: permissions,
      },
      label: {
        isRequired: true,
        value: label
    },
      description: {
        isRequired: true,
        value: description
    },
      icon: {
        isRequired: true,
        value: icon
      },
    },
    'delegate-link',
    options)
  }

  static createTopbarLinkContext(
    icon: string,
    options: DelegateLinkOptions
  ) {
    return new DelegateLinkContext(
    {
        id: crypto.randomUUID(),
        isScoped: false,
        permissions: {
            isRequired: false,
        },
        label: {
            isRequired: false,
        },
        description: {
            isRequired: false,
        },
        icon: {
            isRequired: true,
            value: icon
        },
    },
    "delegate-link",
    options
  )
}
}

export class NavLinkContext extends BaseLinkContext<NavLinkOptions> {
  constructor(link: Link, kind: string, options: NavLinkOptions) {
    super(link, kind, options)
  }

  static createSidebarLinkContext(
    permissions: any[], 
    label: string, 
    icon: string,
    options: NavLinkOptions): NavLinkContext {
      return new NavLinkContext(
        {
            id: crypto.randomUUID(),
            isScoped: false,
            permissions: {
                isRequired: true,
                value: permissions,
            },
            label: {
                isRequired: true,
                value: label
            },
            description: {
                isRequired: false,
            },
            icon: {
                isRequired: true,
                value: icon
            },
        },
        "nav-link",
        options
      )
  }

  static createTopbarLinkContext(
    icon: string,
    options: NavLinkOptions
  ) {
    return new NavLinkContext(
    {
        id: crypto.randomUUID(),
        isScoped: false,
        permissions: {
            isRequired: false,
        },
        label: {
            isRequired: false,
        },
        description: {
            isRequired: false,
        },
        icon: {
            isRequired: true,
            value: icon
        },
    },
    "nav-link",
    options
  )
  }

  static createQuickLinkContext(
    permissions: any[], 
    label: string, 
    icon: string,
    description: string,
    options: NavLinkOptions) : BaseLinkContext<BaseLinkOptions> {
      return new NavLinkContext(
        {
          id: crypto.randomUUID(),
            isScoped: false,
            permissions: {
                isRequired: true,
                value: permissions,
            },
            label: {
                isRequired: true,
                value: label
            },
            description: {
                isRequired: true,
                value: description
            },
            icon: {
                isRequired: true,
                value: icon
            },
        },
        "nav-link",
        options
      )
    }

    static createExploreLinkContext(
    permissions: any[], 
    label: string, 
    icon: string,
    options: NavLinkOptions) : BaseLinkContext<BaseLinkOptions> {
      return new NavLinkContext(
        {
          id: crypto.randomUUID(),
            isScoped: false,
            permissions: {
                isRequired: true,
                value: permissions,
            },
            label: {
                isRequired: true,
                value: label
            },
            description: {
                isRequired: false
            },
            icon: {
                isRequired: true,
                value: icon
            },
        },
        "explorebar-link",
        options
      )
    }
}

export class DialogLinkContext<TData, TComponent> extends BaseLinkContext<DialogLinkOptions<TData, TComponent>> {
  constructor(link: Link, kind: string, options: DialogLinkOptions<TData, TComponent>) {
    super(link, kind, options)
  }

  static createQuickLinkContext<TData, TComponent>(
    permissions: any[], 
    label: string, 
    icon: string,
    description: string,
    options: DialogLinkOptions<TData, TComponent>
  ) {
    return new DialogLinkContext({
      id: crypto.randomUUID(),
            isScoped: false,
            permissions: {
                isRequired: true,
                value: permissions,
            },
            label: {
                isRequired: true,
                value: label
            },
            description: {
                isRequired: true,
                value: description
            },
            icon: {
                isRequired: true,
                value: icon
            },
    },
    'dialog-link',
    options
  )
  }
}