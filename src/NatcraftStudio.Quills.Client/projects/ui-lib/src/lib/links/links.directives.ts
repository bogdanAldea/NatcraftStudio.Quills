import { Directive, Input, TemplateRef, Type } from "@angular/core";
import { IBaseLink, LinkResult } from "./links.types";

@Directive({
  selector: 'ng-template[linkTypeTemplate]',
  standalone: true,
  exportAs: 'linkTypeTemplate'
})
export class LinkTypeTemplateDirective<T extends IBaseLink<LinkResult>> {
  @Input('linkTypeTemplate') type!: Type<T>;
  
  constructor(public templateRef: TemplateRef<{ $implicit: T }>) {}
}