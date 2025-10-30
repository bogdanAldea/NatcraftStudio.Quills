import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions } from '@nat/ui';

@Component({
  selector: 'natlib-topbar-link',
  imports: [
    CommonModule
  ],
  templateUrl: './topbar-link.html',
  styleUrl: './topbar-link.scss',
})
export class TopbarLink {
  @Input() link: BaseLinkContext<BaseLinkOptions> | undefined;
}
