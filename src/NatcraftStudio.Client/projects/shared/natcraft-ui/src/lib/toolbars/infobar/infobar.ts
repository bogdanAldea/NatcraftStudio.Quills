import { Component } from '@angular/core';
import { InfobarService } from './infobar.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'lib-infobar',
  imports: [CommonModule,],
  templateUrl: './infobar.html',
  styleUrl: './infobar.scss'
})
export class Infobar {
  constructor(public svc: InfobarService) {}

  track = (_: number, w: any) => w.id;
}
