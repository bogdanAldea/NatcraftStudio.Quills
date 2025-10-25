import { Component, inject } from '@angular/core';
import { InfobarViewModel, IToolbarFacadeService } from '../toolbars.types';
import { INFOBAR_FACADE } from '../toolbars.tokens';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-infobar',
  imports: [
    CommonModule,
  ],
  templateUrl: './infobar.html',
  styleUrl: './infobar.scss',
})
export class Infobar {
  private facade = inject<IToolbarFacadeService<InfobarViewModel>>(INFOBAR_FACADE);
  public viewModel: Observable<InfobarViewModel> | undefined;
  
  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }

  track = (_: number, w: any) => w.id;

}
