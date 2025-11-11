import { Component, inject, Input } from '@angular/core';
import { ResourceCardViewModel } from './resource-card.model';
import { MatButton } from '@angular/material/button';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'natlib-resource-card',
  imports: [
    MatButton
  ],
  templateUrl: './resource-card.html',
  styleUrl: './resource-card.scss',
})
export class ResourceCard {
  @Input() model: ResourceCardViewModel | undefined;

  router = inject(Router);
  route = inject(ActivatedRoute);

  read() {
    this.router.navigate([this.model?.route], { relativeTo: this.route });
  }
}
