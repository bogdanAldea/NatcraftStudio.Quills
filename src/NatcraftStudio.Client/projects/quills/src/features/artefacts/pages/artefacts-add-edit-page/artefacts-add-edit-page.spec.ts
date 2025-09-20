import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArtefactsAddEditPage } from './artefacts-add-edit-page';

describe('ArtefactsAddEditPage', () => {
  let component: ArtefactsAddEditPage;
  let fixture: ComponentFixture<ArtefactsAddEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArtefactsAddEditPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ArtefactsAddEditPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
