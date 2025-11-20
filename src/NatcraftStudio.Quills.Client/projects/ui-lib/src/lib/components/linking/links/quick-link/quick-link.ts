import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractLinkContext } from '../../types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../groups/types/group.abstract';

@Component({
  selector: 'natlib-quick-link',
  imports: [
    CommonModule
  ],
  templateUrl: './quick-link.html',
  styleUrl: './quick-link.scss',
})
export class QuickLink {
  @Input() link: AbstractLinkContext<BaseLinkOptions> | undefined;

  get icon() { return this.link?.baseModel.icon.value };

  get label() { return this.link?.baseModel.label.value };

  get description() { return this.link?.baseModel.description.value }
}
