import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArtefactsEntriesPage } from './artefacts-entries-page';

describe('ArtefactsEntriesPage', () => {
  let component: ArtefactsEntriesPage;
  let fixture: ComponentFixture<ArtefactsEntriesPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArtefactsEntriesPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ArtefactsEntriesPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
