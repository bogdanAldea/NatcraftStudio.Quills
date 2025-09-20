import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CharacterAddEditPage } from './character-add-edit-page';

describe('CharacterAddEditPage', () => {
  let component: CharacterAddEditPage;
  let fixture: ComponentFixture<CharacterAddEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CharacterAddEditPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CharacterAddEditPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
