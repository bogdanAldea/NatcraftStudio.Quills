import { Component, Input, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SpinnerService } from './spinner.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'natlib-spinner',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './spinner.html',
  styleUrls: ['./spinner.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Spinner implements OnInit {
  @Input({ required: true }) spinnerId: string = "global";
  visible$!: Observable<boolean>;

  constructor(public service: SpinnerService) {}

  ngOnInit(): void {
    this.visible$ = this.service.visible$(this.spinnerId);
  }
}
