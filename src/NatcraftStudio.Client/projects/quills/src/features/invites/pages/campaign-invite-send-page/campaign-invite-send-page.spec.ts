import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignInviteSendPage } from './campaign-invite-send-page';

describe('CampaignInviteSendPage', () => {
  let component: CampaignInviteSendPage;
  let fixture: ComponentFixture<CampaignInviteSendPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignInviteSendPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignInviteSendPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
