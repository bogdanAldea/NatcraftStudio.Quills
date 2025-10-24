import { Component, Input } from '@angular/core';
import { IBaseLink, ILink, LinkResult, NavigationalLink } from '../links.types';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'natlib-sidebar-link',
  imports: [
    RouterModule, 
    CommonModule
  ],
  templateUrl: './sidebar-link.html',
  styleUrl: './sidebar-link.scss',
})
export class SidebarLink {
  @Input() link!: ILink<LinkResult>

    getNavigationalLink() {
      return this.link as NavigationalLink;
  }
}
