import { Component, Input } from '@angular/core';
import { ILink, LinkResult } from '../links.types';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-quick-link',
  imports: [
    CommonModule
  ],
  templateUrl: './quick-link.html',
  styleUrl: './quick-link.scss',
})
export class QuickLink {
  @Input() link: ILink<LinkResult> | undefined;
}
