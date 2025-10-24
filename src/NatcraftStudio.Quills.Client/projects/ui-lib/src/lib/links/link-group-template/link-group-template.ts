import { Component, Input } from '@angular/core';
import { IGroup } from '../links.groups';
import { ILink, LinkResult } from '../links.types';
import { SidebarLink } from '../links.index';

@Component({
  selector: 'natlib-link-group-template',
  imports: [
    SidebarLink
  ],
  templateUrl: './link-group-template.html',
  styleUrl: './link-group-template.scss',
})
export class LinkGroupTemplate {
  @Input() group!: IGroup<ILink<LinkResult>>
}
