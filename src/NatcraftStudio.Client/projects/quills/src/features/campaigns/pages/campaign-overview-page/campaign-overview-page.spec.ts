import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignOverviewPage } from './campaign-overview-page';

describe('CampaignOverviewPage', () => {
  let component: CampaignOverviewPage;
  let fixture: ComponentFixture<CampaignOverviewPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignOverviewPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignOverviewPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
