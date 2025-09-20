import { Component, Input } from '@angular/core';
import { IBaseLink, ILink, ILinkGroup, LinkGroup, LinkResult, NavigationalIconLink, SidebarLink } from '../links.index';
import { Sidebar } from "@shared/natcraft-ui";

@Component({
  selector: 'lib-link-group-template',
  imports: [SidebarLink],
  templateUrl: './link-group-template.html',
  styleUrl: './link-group-template.scss'
})
export class LinkGroupTemplate {
  @Input() linkGroup!: ILinkGroup<IBaseLink<LinkResult>>;
}
