import { Component, Input } from '@angular/core';
import { BaseLinkOptions, IGroup } from '../../types/group.abstract';
import { TemplateLink } from '../../../links/template-link/template-link';
import { AbstractLinkContext } from '../../../types/abstract-link/abstract-link.type';
import { NavLinkContext } from '../../../types/nav-link/nav-link.type';


@Component({
  selector: 'natlib-link-group-template',
  imports: [
    TemplateLink
  ],
  templateUrl: './link-group-template.html',
  styleUrl: './link-group-template.scss',
})
export class LinkGroupTemplate {
  @Input() group!: IGroup;

  getLinkType(link: AbstractLinkContext<BaseLinkOptions>) {
    return link as NavLinkContext
  }
}
