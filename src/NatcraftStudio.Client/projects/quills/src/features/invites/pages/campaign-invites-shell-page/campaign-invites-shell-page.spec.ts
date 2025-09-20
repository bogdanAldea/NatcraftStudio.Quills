import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignInvitesShellPage } from './campaign-invites-shell-page';

describe('CampaignInvitesShellPage', () => {
  let component: CampaignInvitesShellPage;
  let fixture: ComponentFixture<CampaignInvitesShellPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignInvitesShellPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignInvitesShellPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
