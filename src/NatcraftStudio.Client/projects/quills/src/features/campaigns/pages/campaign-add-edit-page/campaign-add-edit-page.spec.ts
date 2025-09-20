import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CampaignAddEditPage } from './campaign-add-edit-page';

describe('CampaignAddEditPage', () => {
  let component: CampaignAddEditPage;
  let fixture: ComponentFixture<CampaignAddEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CampaignAddEditPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CampaignAddEditPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
