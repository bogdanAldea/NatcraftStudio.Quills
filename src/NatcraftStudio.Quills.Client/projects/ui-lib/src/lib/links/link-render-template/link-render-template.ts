import { Component, Input, QueryList, ViewChild, ViewChildren, ViewContainerRef } from '@angular/core';
import { LinkTypeTemplateDirective } from '../links.directives';
import { ExecutableLink, IBaseLink, LinkResult, NavigationalLink } from '../links.types';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'natlib-link-render-template',
  imports: [
    CommonModule, 
    RouterModule, 
    LinkTypeTemplateDirective
  ],
  templateUrl: './link-render-template.html',
  styleUrl: './link-render-template.scss',
})
export class LinkRenderTemplate {
NavigationalIconLink = NavigationalLink;
  ExecutableLink = ExecutableLink;

  @Input({ required: true }) link!: IBaseLink<LinkResult>;

  @ViewChild('vc', { read: ViewContainerRef, static: true })
  private vcr!: ViewContainerRef;

  @ViewChildren(LinkTypeTemplateDirective)
  private templates!: QueryList<LinkTypeTemplateDirective<IBaseLink<any>>>;

  ngAfterViewInit(): void {
    this.render();
    this.templates.changes.subscribe(() => this.render());
  }


  private render(): void {
    if (!this.link || !this.templates?.length) return;

    const match = this.templates.find(t => this.link instanceof t.type);


    if (!match) {
      throw new Error(
        `No template registered for link of type ${(this.link as any).constructor?.name ?? 'Unknown'}`
      );
    }

    this.vcr.clear();
    this.vcr.createEmbeddedView(match.templateRef, { $implicit: this.link });
  }
}
