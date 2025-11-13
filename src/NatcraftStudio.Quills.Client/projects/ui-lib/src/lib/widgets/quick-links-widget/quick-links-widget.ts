import { Component, Input } from '@angular/core';
import { BaseLinkContext, BaseLinkOptions, QuickLink } from '@nat/ui';
import { Link } from '../../links/link/link';
import { MatExpansionModule } from '@angular/material/expansion';

@Component({
  selector: 'natlib-quick-links-widget',
  imports: [
    MatExpansionModule,
    QuickLink,
    Link
  ],
  templateUrl: './quick-links-widget.html',
  styleUrl: './quick-links-widget.scss',
})
export class QuickLinksWidget<T> {
  @Input() label: string = "";
  @Input() items: BaseLinkContext<BaseLinkOptions>[] = [];
}
