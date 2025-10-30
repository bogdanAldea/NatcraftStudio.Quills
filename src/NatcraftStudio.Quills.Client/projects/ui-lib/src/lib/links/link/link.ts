import { Component, inject, Input } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions, DialogLinkContext, NavLinkContext } from '../links.types';
import { MatDialog } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { QuickLink, SidebarLink, TopbarLink } from '../links.index';

export type LinkAppearance =
  | 'sidebar-link'
  | 'topbar-link'
  | 'quick-link'

const COMPONENT_MAP = {
  'sidebar-link': SidebarLink,
  'topbar-link': TopbarLink,
  'quick-link': QuickLink,
} as const;

@Component({
  selector: 'natlib-link',
  imports: [
    CommonModule,
    RouterModule,
  ],
  templateUrl: './link.html',
  styleUrl: './link.scss',
})
export class Link {
  @Input() context: BaseLinkContext<BaseLinkOptions> | undefined;
  @Input() appearance: LinkAppearance = 'sidebar-link'
  
  private dialog = inject(MatDialog);

  get cmp(): any {
    return COMPONENT_MAP[this.appearance]
  }

  handleClick() {
    if (!this.context)
      throw new Error('Error: Missing link context. A context must be provided.')

    switch (this.context.kind) {
      case 'dialog-link':
        this._handleDialogLink();
        break;
      default:
        throw new Error('Error: Invalid link context kind.')
    }
  }

  private _handleDialogLink() {
    if (!this.dialog)
      throw new Error('Error: Missing dialog service.');

    if (this.context instanceof DialogLinkContext) 
    {
      console.log('context', this.context, this.context instanceof DialogLinkContext)

       this.dialog
      .open(this.context.options.component, {...(this.context.options.config ?? {}), data: this.context.options.data})
    }

    else {
      throw new Error(`Error: Invalid link context for dialog. Instance is`);
    }
  }

  public _isContextNavLinkInstance() {
    return this.context instanceof NavLinkContext;
  }

  get navLinkRoute(): string {
    return (this.context as NavLinkContext).options.route; 
  }
}
