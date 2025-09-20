import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DefaultShellPage } from './default-shell-page';

describe('DefaultShellPage', () => {
  let component: DefaultShellPage;
  let fixture: ComponentFixture<DefaultShellPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DefaultShellPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DefaultShellPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
