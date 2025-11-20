import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractLinkContext } from '../../types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../groups/types/group.abstract';

@Component({
  selector: 'natlib-explorebar-link',
  imports: [
    CommonModule
  ],
  templateUrl: './explorebar-link.html',
  styleUrl: './explorebar-link.scss',
})
export class ExplorebarLink {
  @Input() link!: AbstractLinkContext<BaseLinkOptions>;

  get icon() { return this.link.baseModel.icon.value };

  get label() { return this.link.baseModel.label.value };
}
