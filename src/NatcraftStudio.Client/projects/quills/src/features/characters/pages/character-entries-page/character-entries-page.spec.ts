import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CharacterEntriesPage } from './character-entries-page';

describe('CharacterEntriesPage', () => {
  let component: CharacterEntriesPage;
  let fixture: ComponentFixture<CharacterEntriesPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CharacterEntriesPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CharacterEntriesPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
