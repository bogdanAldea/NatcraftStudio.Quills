import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignInviteListPage } from './campaign-invite-list-page';

describe('CampaignInviteListPage', () => {
  let component: CampaignInviteListPage;
  let fixture: ComponentFixture<CampaignInviteListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignInviteListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignInviteListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
