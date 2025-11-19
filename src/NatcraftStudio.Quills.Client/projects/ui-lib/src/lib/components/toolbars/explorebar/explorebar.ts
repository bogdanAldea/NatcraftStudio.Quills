import { Component, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EXPLOREBAR_FACADE } from '../toolbars.tokens';
import { ExplorebarViewModel, IToolbarFacadeService } from '../toolbars.types';
import { CommonModule } from '@angular/common';
import { TemplateLink } from '../../linking/links/template-link/template-link';
import { AbstractLinkContext } from '../../linking/types/abstract-link/abstract-link.type';
import { BaseLinkOptions } from '../../linking/groups/types/group.abstract';

@Component({
  selector: 'natlib-explorebar',
  imports: [
    CommonModule,
    TemplateLink
  ],
  templateUrl: './explorebar.html',
  styleUrl: './explorebar.scss',
})
export class Explorebar {
  private facade = inject<IToolbarFacadeService<ExplorebarViewModel>>(EXPLOREBAR_FACADE);
  public viewModel: Observable<ExplorebarViewModel> | undefined;

  ngOnInit(): void {
      this.viewModel = this.facade.getModel()
    }
  
  trackLink = (link: AbstractLinkContext<BaseLinkOptions>) => link.baseModel.id; 
}
