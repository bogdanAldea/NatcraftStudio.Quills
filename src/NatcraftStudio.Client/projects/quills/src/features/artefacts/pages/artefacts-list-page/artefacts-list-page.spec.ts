import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArtefactsListPage } from './artefacts-list-page';

describe('ArtefactsListPage', () => {
  let component: ArtefactsListPage;
  let fixture: ComponentFixture<ArtefactsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArtefactsListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ArtefactsListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
