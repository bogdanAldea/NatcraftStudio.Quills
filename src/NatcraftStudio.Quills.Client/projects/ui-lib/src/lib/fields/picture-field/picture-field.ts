import { CommonModule } from '@angular/common';
import { Component, Input, ChangeDetectorRef, NgZone } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DomSanitizer, SafeStyle } from '@angular/platform-browser';

@Component({
  selector: 'natlib-picture-field',
  imports: [CommonModule],
  templateUrl: './picture-field.html',
  styleUrl: './picture-field.scss',
})
export class PictureField {
  @Input() form: FormGroup = new FormGroup({
    file: new FormControl(),
    url: new FormControl()
  });

  pictureAsUrl: string | null = null;
  safeBg: SafeStyle | undefined;

  constructor(
    private sanitizer: DomSanitizer,
    private cdr: ChangeDetectorRef,
    private zone: NgZone,        
  ) {}

  get picture() { return this.form.get('url')?.value; }

  onImagePicked(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const reader = new FileReader();

    reader.onload = () => {
      this.zone.run(() => {
        this.pictureAsUrl = reader.result as string;
        this.form.patchValue({ file, url: this.pictureAsUrl });
        this.safeBg = this.sanitizer.bypassSecurityTrustStyle(`url('${this.picture}')`);
        this.cdr.markForCheck();
      });
    };

    reader.readAsDataURL(file);
  }
}
