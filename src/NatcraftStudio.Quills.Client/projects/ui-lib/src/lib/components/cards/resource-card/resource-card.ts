import { Component, ContentChildren, EventEmitter, inject, Input, Output, QueryList } from '@angular/core';
import { CommonCardViewModel, ResourceCardViewModel } from './resource-card.model';
import { MatButton } from '@angular/material/button';
import { ActivatedRoute, Router } from '@angular/router';
import { MatChipsModule } from '@angular/material/chips';
import { CardKindTemplateDirective } from './resource-card.directive';
import { CardNameTemplate } from '../card-name-template/card-name-template';
import { CardTagsTemplate } from '../card-tags-template/card-tags-template';
import { CardActivityTemplate } from '../card-activity-template/card-activity-template';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-resource-card',
  imports: [
    CommonModule,

    MatButton,
    MatChipsModule,

    CardNameTemplate,
    CardTagsTemplate,
    CardActivityTemplate,
  ],
  templateUrl: './resource-card.html',
  styleUrl: './resource-card.scss',
})
export class ResourceCard {
  @Input() 
  public model: CommonCardViewModel | undefined;
  
  @Output() 
  private resourceSelected = new EventEmitter()
  
  @ContentChildren(CardKindTemplateDirective)
  private kindTemplates!: QueryList<CardKindTemplateDirective>;

  router = inject(Router);
  route = inject(ActivatedRoute);

  read() {
    this.router.navigate([this.model?.route], { relativeTo: this.route })
    .then(ok => {
      if (ok) this.resourceSelected.emit(this.model);
    })
    .catch(err => {
      console.log('NAV ERROR (caught):', err);
    });;
    this.resourceSelected.emit(this.model)
  }

  get detailsTemplate() {
    if (!this.kindTemplates || this.kindTemplates.length === 0)
      throw new Error(`Kind templates do not exist: ${this.kindTemplates}`)

    if (!this.model)
      throw new Error(`Card model does not exist: ${this.model}`)

    return this.kindTemplates.find(t => t.kind === this.model!.kind)!.template;
  }
}
