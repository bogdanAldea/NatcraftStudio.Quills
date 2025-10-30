import { Component, Input } from '@angular/core';
import { IGroup } from '../links.groups';
import { BaseLinkContext, BaseLinkOptions, NavLinkContext, SidebarLink } from '../links.index';
import { Link } from '../link/link';

@Component({
  selector: 'natlib-link-group-template',
  imports: [
    SidebarLink,
    Link
  ],
  templateUrl: './link-group-template.html',
  styleUrl: './link-group-template.scss',
})
export class LinkGroupTemplate {
  @Input() group!: IGroup;

  getLinkType(link: BaseLinkContext<BaseLinkOptions>) {
    return link as NavLinkContext
  }
}
