import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FactionsListPage } from './factions-list-page';

describe('FactionsListPage', () => {
  let component: FactionsListPage;
  let fixture: ComponentFixture<FactionsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FactionsListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FactionsListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
