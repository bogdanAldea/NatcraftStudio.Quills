import { Component, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EXPLOREBAR_FACADE, TOPBAR_FACADE } from '../toolbars.tokens';
import { ExplorebarViewModel, IToolbarFacadeService, TopbarViewModel } from '../toolbars.types';
import { BaseLinkContext, BaseLinkOptions } from '@nat/ui';
import { CommonModule } from '@angular/common';
import { Link } from '../../links/link/link';

@Component({
  selector: 'natlib-explorebar',
  imports: [
    CommonModule,
    Link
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
  
  trackLink = (link: BaseLinkContext<BaseLinkOptions>) => link.link.id; 
}
