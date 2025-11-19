import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { AbstractLinkContext } from '../../types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../groups/types/group.abstract';

@Component({
  selector: 'natlib-topbar-link',
  imports: [
    CommonModule
  ],
  templateUrl: './topbar-link.html',
  styleUrl: './topbar-link.scss',
})
export class TopbarLink {
  @Input() link: AbstractLinkContext<BaseLinkOptions> | undefined;

  get icon() { return this.link?.baseModel.icon.value }
}
