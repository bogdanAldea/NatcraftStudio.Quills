import { Directive, Input, TemplateRef } from "@angular/core";
import { ResourceCardKind } from "./resource-card.enums";

@Directive({
  selector: 'ng-template[natlibCardKind]',
  standalone: true,
})
export class CardKindTemplateDirective {
  @Input('natlibCardKind') kind!: ResourceCardKind;

  constructor(public template: TemplateRef<any>) {}
}