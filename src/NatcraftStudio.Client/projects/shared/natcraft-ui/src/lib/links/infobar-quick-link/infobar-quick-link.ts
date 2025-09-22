import { Component, Input } from '@angular/core';
import { ILink, LinkResult } from '../links.link.types';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'lib-infobar-quick-link',
  imports: [CommonModule],
  templateUrl: './infobar-quick-link.html',
  styleUrl: './infobar-quick-link.scss'
})
export class InfobarQuickLink {
  @Input() link: ILink<LinkResult> | undefined;
}
