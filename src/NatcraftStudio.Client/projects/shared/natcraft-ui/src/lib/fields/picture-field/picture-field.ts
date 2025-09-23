import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';

@Component({
  selector: 'lib-picture-field',
  imports: [CommonModule],
  templateUrl: './picture-field.html',
  styleUrl: './picture-field.scss'
})
export class PictureField {
  @Input() 
  form!: FormGroup

  @Output()
  fileModeHasUploadedImageEvent = new EventEmitter<any>();

  pictureAsUrl: string | undefined | null;

  ngOnInit() {
    this.form = new FormGroup({});

    if (!this.form.contains('file')) {
      this.form.addControl('file', new FormControl(null));
    }

    if (!this.form.contains('url')) {
      this.form.addControl('url', new FormControl(null));
    }
}

  onImagePicked(event: Event) {
    const eventTarget = event.target as HTMLInputElement;

    if (eventTarget.files && eventTarget.files[0]) {
      this._patchFormWithFileOnly(eventTarget.files[0]);
      const reader = this._getFileReader(eventTarget.files[0])
      this._onloadSavePicture(reader, eventTarget.files[0]);
    }
  }

  private _patchFormWithFileOnly(file: File): void {
    this.form.patchValue({ file: file });
  }

  private _getFileReader(file: File): FileReader {
    const reader = new FileReader();
    reader.readAsDataURL(file);
    return reader;
  }

  private _patchFormWithFileAndUrl(reader: FileReader, file: File): void {
    this.form.patchValue({ file: file, url: reader.result as string });
  }

  private _onloadSavePicture(reader: FileReader, file: File): void {
    reader.onload = () => {
      this._setPictureAsUrl(reader);
      this._patchFormWithFileAndUrl(reader, file);
    }
  }

  private _setPictureAsUrl(reader: FileReader): void {
    this.pictureAsUrl = reader.result as string;

    console.log('saved pic', this.pictureAsUrl, this.form.value)
    console.log('saved form', this.form.value)
  }
}
