import { Component, EventEmitter, inject, Input, Output } from '@angular/core';
import { ResourceCardViewModel } from './resource-card.model';
import { MatButton } from '@angular/material/button';
import { ActivatedRoute, Router } from '@angular/router';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'natlib-resource-card',
  imports: [
    MatButton,
    MatChipsModule
  ],
  templateUrl: './resource-card.html',
  styleUrl: './resource-card.scss',
})
export class ResourceCard {
  @Input() model: ResourceCardViewModel | undefined;
  @Output() resourceSelected = new EventEmitter()

  router = inject(Router);
  route = inject(ActivatedRoute);

  read() {
    this.router.navigate([this.model?.route], { relativeTo: this.route });
    this.resourceSelected.emit(this.model)
  }
}
