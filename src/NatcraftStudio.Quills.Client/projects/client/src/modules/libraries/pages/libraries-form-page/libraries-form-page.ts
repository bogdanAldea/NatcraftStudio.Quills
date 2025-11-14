import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'nat-libraries-form-page',
  imports: [
    CommonModule,

    MatFormFieldModule,
    MatButtonModule,
    MatSelectModule
  ],
  templateUrl: './libraries-form-page.html',
  styleUrl: './libraries-form-page.scss',
})
export class LibrariesFormPage {

}
