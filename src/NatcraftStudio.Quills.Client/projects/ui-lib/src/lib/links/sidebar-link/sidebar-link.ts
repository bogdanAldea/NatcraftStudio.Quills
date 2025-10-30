import { Component, Input } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions, NavLinkContext } from '../links.types';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Link } from '../link/link';

@Component({
  selector: 'natlib-sidebar-link',
  imports: [
    RouterModule, 
    CommonModule,
  ],
  templateUrl: './sidebar-link.html',
  styleUrl: './sidebar-link.scss',
})
export class SidebarLink {
  @Input() link!: BaseLinkContext<BaseLinkOptions>;
}
