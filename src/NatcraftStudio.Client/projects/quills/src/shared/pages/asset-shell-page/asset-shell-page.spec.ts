import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssetShellPage } from './asset-shell-page';

describe('AssetShellPage', () => {
  let component: AssetShellPage;
  let fixture: ComponentFixture<AssetShellPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssetShellPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssetShellPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
