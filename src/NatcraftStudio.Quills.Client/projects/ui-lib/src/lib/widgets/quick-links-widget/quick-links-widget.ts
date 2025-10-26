import { Component, Input } from '@angular/core';
import { ILink, LinkResult, QuickLink } from '@nat/ui';
import { LinkRenderTemplate } from '../../links/link-render-template/link-render-template';

@Component({
  selector: 'natlib-quick-links-widget',
  imports: [
    LinkRenderTemplate,
    QuickLink
  ],
  templateUrl: './quick-links-widget.html',
  styleUrl: './quick-links-widget.scss',
})
export class QuickLinksWidget {
  @Input() items: ILink<LinkResult>[] = [];

  getDestination(link: ILink<LinkResult>) {
    return link.toDestination();
  }
}
