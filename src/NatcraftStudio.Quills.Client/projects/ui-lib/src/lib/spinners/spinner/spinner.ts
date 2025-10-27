import { Component, inject } from '@angular/core';
import { SpinnerService } from './spinner.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'natlib-spinner',
  imports: [
    CommonModule
  ],
  templateUrl: './spinner.html',
  styleUrl: './spinner.scss',
})
export class Spinner {
  service = inject(SpinnerService);
}
