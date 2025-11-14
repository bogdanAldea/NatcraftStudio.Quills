import { Component, inject, OnInit } from '@angular/core';
import { LibraryApiClient } from '../../../../apis/catalog/library';

@Component({
  selector: 'nat-libraries-list-page',
  imports: [],
  templateUrl: './libraries-list-page.html',
  styleUrl: './libraries-list-page.scss',
})
export class LibrariesListPage implements OnInit {
  client = inject(LibraryApiClient)
  
  ngOnInit(): void {
    this.client.getLibrariesEndpoint(
      "2B2F9B3D-A301-449F-B4DF-46BE52468701",
      true, 4,
      true, 1
    )
    .subscribe(x => console.log(x))
  }

}
