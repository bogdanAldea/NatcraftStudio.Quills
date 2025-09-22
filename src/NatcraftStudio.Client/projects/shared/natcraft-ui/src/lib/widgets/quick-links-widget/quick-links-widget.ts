import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IBaseLink, ILink, InfobarQuickLink, LinkRenderTemplate, LinkResult, Infobar } from '@shared/natcraft-ui';

@Component({
  selector: 'lib-quick-links-widget',
  imports: [CommonModule, RouterModule, LinkRenderTemplate, InfobarQuickLink],
  templateUrl: './quick-links-widget.html',
  styleUrl: './quick-links-widget.scss'
})
export class QuickLinksWidget {
  @Input() links: ILink<LinkResult>[] = [];

  getDestination(link: ILink<LinkResult>) {
    return link.toDestination();
  }
}

export interface QuickLink {
  label: string;
  route: any[] | string;
}