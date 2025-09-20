import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserInviteListPage } from './user-invite-list-page';

describe('UserInviteListPage', () => {
  let component: UserInviteListPage;
  let fixture: ComponentFixture<UserInviteListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserInviteListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserInviteListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
