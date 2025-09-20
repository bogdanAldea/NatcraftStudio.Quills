import { Component, inject, OnInit } from '@angular/core';
import { IPicturebarViewModel, IToolbarFacadeService } from '../toolbars.types';
import { PICTUREBAR_FACADE } from '../toolbars.tokens';
import { Observable, tap } from 'rxjs';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'lib-picturebar',
  imports: [CommonModule],
  templateUrl: './picturebar.html',
  styleUrl: './picturebar.scss'
})
export class Picturebar implements OnInit {
  private facade = inject<IToolbarFacadeService<IPicturebarViewModel>>(PICTUREBAR_FACADE);
  public viewModel: Observable<IPicturebarViewModel> | undefined;

  ngOnInit(): void {
    this.viewModel = this.facade.getModel()
  }
}
