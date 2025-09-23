import { Component, Input } from '@angular/core';
import { CreatorInfoViewModel } from './creator-step-info-widget.model';

@Component({
  selector: 'lib-creator-step-info-widget',
  imports: [],
  templateUrl: './creator-step-info-widget.html',
  styleUrl: './creator-step-info-widget.scss'
})
export class CreatorStepInfoWidget {
  @Input()
  viewModel!: CreatorInfoViewModel;

  ngOnInit() {

  }
}
