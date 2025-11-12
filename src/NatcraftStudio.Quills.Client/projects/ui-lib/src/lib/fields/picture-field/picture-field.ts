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

  // Plain string input with server URL (e.g. "/uploads/kaedvar-test.jpg")
  @Input() previewUrl: string | null | undefined = null;

  private pictureAsUrl: string | null = null; // local preview (data URL)
  safeBg?: SafeStyle;

  constructor(
    private sanitizer: DomSanitizer,
    private cdr: ChangeDetectorRef,
    private zone: NgZone,
  ) {}

  private setBgFrom(url: string) {
    this.safeBg = this.sanitizer.bypassSecurityTrustStyle(`url('${url}')`);
    this.cdr.markForCheck();
  }

  ngOnInit() {
    if (!this.pictureAsUrl && this.previewUrl) {
      this.setBgFrom(this.previewUrl);
      console.log('bt safe', this.previewUrl, this.pictureAsUrl)
    }
  }

  ngOnChanges() {
    if (!this.pictureAsUrl && this.previewUrl) {
      this.setBgFrom(this.previewUrl);
    }
  }

  onImagePicked(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = () => {
      this.zone.run(() => {
        this.pictureAsUrl = reader.result as string; // local data URL for preview
        this.file.patchValue(file);                  // only the File goes to the form
        this.setBgFrom(reader.result as string);
      });
    };
    reader.readAsDataURL(file);
  }
}
