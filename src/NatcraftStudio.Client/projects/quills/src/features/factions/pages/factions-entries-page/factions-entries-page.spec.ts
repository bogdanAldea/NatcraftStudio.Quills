import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FactionsEntriesPage } from './factions-entries-page';

describe('FactionsEntriesPage', () => {
  let component: FactionsEntriesPage;
  let fixture: ComponentFixture<FactionsEntriesPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FactionsEntriesPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FactionsEntriesPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
