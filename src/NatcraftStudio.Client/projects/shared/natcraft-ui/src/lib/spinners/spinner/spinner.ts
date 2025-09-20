import { Component } from '@angular/core';
import { SpinnerService } from '../spinners.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'lib-spinner',
  imports: [CommonModule],
  templateUrl: './spinner.html',
  styleUrl: './spinner.scss'
})
export class Spinner {
  constructor(public spinner: SpinnerService) {
  }
}
