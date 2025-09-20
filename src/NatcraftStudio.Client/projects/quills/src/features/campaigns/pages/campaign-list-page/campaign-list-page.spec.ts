import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignListPage } from './campaign-list-page';

describe('CampaignListPage', () => {
  let component: CampaignListPage;
  let fixture: ComponentFixture<CampaignListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
