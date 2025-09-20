import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StoriesListPage } from './stories-list-page';

describe('StoriesListPage', () => {
  let component: StoriesListPage;
  let fixture: ComponentFixture<StoriesListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StoriesListPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StoriesListPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
