import { Component, inject } from '@angular/core';
import { ImagebarViewModel, IToolbarFacadeService } from '../toolbars.types';
import { IMAGEBAR_FACADE } from '../toolbars.tokens';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-imagebar',
  imports: [
    CommonModule,
  ],
  templateUrl: './imagebar.html',
  styleUrl: './imagebar.scss',
})
export class Imagebar {
  private facade = inject<IToolbarFacadeService<ImagebarViewModel>>(IMAGEBAR_FACADE);
  public viewModel: Observable<ImagebarViewModel> | undefined;
  
  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }
}
