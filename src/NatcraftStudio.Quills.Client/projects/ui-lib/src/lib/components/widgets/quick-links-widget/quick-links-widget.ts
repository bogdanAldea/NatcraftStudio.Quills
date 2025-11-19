import { Component, Input } from '@angular/core';
import { MatExpansionModule } from '@angular/material/expansion';
import { AbstractLinkContext, TemplateLink } from '@nat/ui';
import { QuickLink } from '../../../links/quick-link/quick-link';
import { BaseLinkOptions } from '../../linking/groups/types/group.abstract';

@Component({
  selector: 'natlib-quick-links-widget',
  imports: [
    MatExpansionModule,
    // QuickLink,
    TemplateLink
  ],
  templateUrl: './quick-links-widget.html',
  styleUrl: './quick-links-widget.scss',
})
export class QuickLinksWidget<T> {
  @Input() label: string = "";
  @Input() items: AbstractLinkContext<BaseLinkOptions>[] = [];
}
