import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SessionsListPage } from './sessions-list-page';

describe('SessionsListPage', () => {
  let component: SessionsListPage;
  let fixture: ComponentFixture<SessionsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SessionsListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SessionsListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
