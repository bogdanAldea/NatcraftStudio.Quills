import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LocationsEntriesPage } from './locations-entries-page';

describe('LocationsEntriesPage', () => {
  let component: LocationsEntriesPage;
  let fixture: ComponentFixture<LocationsEntriesPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LocationsEntriesPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LocationsEntriesPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
