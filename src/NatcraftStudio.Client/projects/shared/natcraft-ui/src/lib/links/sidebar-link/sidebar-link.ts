import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IBaseLink, ILink, LinkResult, NavigationalIconLink } from '../links.link.types';
import { ILinkGroup } from '../links.group.types';

@Component({
  selector: 'lib-sidebar-link',
  imports: [RouterModule, CommonModule],
  templateUrl: './sidebar-link.html',
  styleUrl: './sidebar-link.scss'
})
export class SidebarLink {
  @Input() link!: IBaseLink<LinkResult>

  getNavigationalLink() {
    return this.link as NavigationalIconLink;
  }
}
