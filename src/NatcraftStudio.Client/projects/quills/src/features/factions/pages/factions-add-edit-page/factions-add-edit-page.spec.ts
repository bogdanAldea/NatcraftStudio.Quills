import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FactionsAddEditPage } from './factions-add-edit-page';

describe('FactionsAddEditPage', () => {
  let component: FactionsAddEditPage;
  let fixture: ComponentFixture<FactionsAddEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FactionsAddEditPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FactionsAddEditPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
