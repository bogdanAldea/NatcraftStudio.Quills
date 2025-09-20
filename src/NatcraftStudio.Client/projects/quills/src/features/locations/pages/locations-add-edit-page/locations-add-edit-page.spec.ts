import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LocationsAddEditPage } from './locations-add-edit-page';

describe('LocationsAddEditPage', () => {
  let component: LocationsAddEditPage;
  let fixture: ComponentFixture<LocationsAddEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LocationsAddEditPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LocationsAddEditPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
