import { Component, Input } from '@angular/core';
import { IGroup } from '../links.groups';
import { Link } from '../link/link';
import { BaseLinkContext, BaseLinkOptions, NavLinkContext } from '@nat/ui';

@Component({
  selector: 'natlib-link-group-template',
  imports: [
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
