import { Directive, Input, Type, TemplateRef } from "@angular/core";
import { IBaseLink, LinkResult } from "./links.link.types";

@Directive({
  selector: 'ng-template[linkTypeTemplate]',
  standalone: true,
  exportAs: 'linkTypeTemplate'
})
export class LinkTypeTemplateDirective<T extends IBaseLink<any> = IBaseLink<LinkResult>> {
  @Input('linkTypeTemplate') type!: Type<T>;
  
  constructor(public templateRef: TemplateRef<{ $implicit: T }>) {}
}