import { Component, Input } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions } from '../links.types';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-explorebar-link',
  imports: [
    CommonModule
  ],
  templateUrl: './explorebar-link.html',
  styleUrl: './explorebar-link.scss',
})
export class ExplorebarLink {
  @Input() link!: BaseLinkContext<BaseLinkOptions>;
}
