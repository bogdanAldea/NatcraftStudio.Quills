import { CommonModule } from "@angular/common";
import { Component, Input, ChangeDetectorRef, NgZone } from "@angular/core";
import { FormControl } from "@angular/forms";
import { SafeStyle, DomSanitizer } from "@angular/platform-browser";

@Component({
  selector: 'natlib-picture-field',
  imports: [CommonModule],
  templateUrl: './picture-field.html',
  styleUrl: './picture-field.scss',
})
export class PictureField {
  @Input() file!: FormControl<File | null>;

  // plain input, not a FormControl
  @Input() previewUrl: string | null | undefined = null;

  private pictureAsUrl: string | null = null;
  safeBg?: SafeStyle;

  constructor(
    private sanitizer: DomSanitizer,
    private cdr: ChangeDetectorRef,
    private zone: NgZone,
  ) {}

  // prefer local preview if user picked a file, else initial previewUrl from server
  get picture(): string | null {
    return this.pictureAsUrl ?? this.previewUrl ?? null;
  }

  ngOnChanges() {
    // when parent sets/changes previewUrl, reflect it (unless user picked something)
    if (!this.pictureAsUrl && this.previewUrl) {
      this.safeBg = this.sanitizer.bypassSecurityTrustStyle(`url('${this.previewUrl}')`);
    }
  }

  onImagePicked(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = () => {
      this.zone.run(() => {
        this.pictureAsUrl = reader.result as string;               // local preview only
        this.file.patchValue(file);                                 // <-- File goes into form
        this.safeBg = this.sanitizer.bypassSecurityTrustStyle(`url('${this.pictureAsUrl}')`);
        this.cdr.markForCheck();
      });
    };
    reader.readAsDataURL(file);
  }
}
