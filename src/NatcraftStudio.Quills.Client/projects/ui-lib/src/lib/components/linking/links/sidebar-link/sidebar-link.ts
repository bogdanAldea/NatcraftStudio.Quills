import { Component, Input } from '@angular/core';
import { AbstractLinkContext } from '../../types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../groups/types/group.abstract';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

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
  @Input() link: AbstractLinkContext<BaseLinkOptions> |undefined;

  get icon() { return this.link?.baseModel?.icon?.value} 

  get label() { return this.link?.baseModel.label.value }
}
