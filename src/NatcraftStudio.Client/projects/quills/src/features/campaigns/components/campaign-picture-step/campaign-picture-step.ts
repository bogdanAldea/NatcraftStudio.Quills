import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, Input, OnInit, Output } from '@angular/core';
import { Button, FieldTemplate, PictureField } from '@shared/natcraft-ui';
import { CampaignPictureForm } from '../../forms/campaign.form';
import { CampaignRequirementsResponse, CampaignCacheResponse, ProgressSaveAction } from '@shared/natcraft-auth';
import { Observable } from 'rxjs';
import { CampaignProxy } from '../../proxy/campaign.proxy';
import { E } from '@angular/cdk/keycodes';
import { environment } from '../../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-campaign-picture-step',
  imports: [
    CommonModule,
    FieldTemplate,
    PictureField,
    Button
  ],
  templateUrl: './campaign-picture-step.html',
  styleUrl: './campaign-picture-step.scss'
})
export class CampaignPictureStep implements OnInit {
  proxy = inject(CampaignProxy);
  httpClient = inject(HttpClient);
  form: CampaignPictureForm | undefined;

  @Input() 
  requirements: CampaignRequirementsResponse | undefined;

  @Input()
  progress: CampaignCacheResponse | null | undefined;

  @Output()
  progressSavedEvent: EventEmitter<Observable<CampaignCacheResponse>> = new EventEmitter();

  ngOnInit(): void {
    if (this.requirements && this.progress) {
      this.form = new CampaignPictureForm(this.requirements, this.progress);
    }
  }

  save() {
    const isFormValid = this.form?.valid;

    if (isFormValid) {
      const request = this._createRequest();
      const savedEvent = this.proxy.cacheCampaignPicture(request);
      this.progressSavedEvent.emit(savedEvent);
    }
  }

  private _createRequest() {
    const request = {
      sessionId: this.progress!.sessionId,
      action: ProgressSaveAction.Create,
      file: this.form!.file.value,
      url: this.form?.url.value
    }

    const formData = new FormData();
    formData.append('file', request.file);                 
    formData.append('sessionId', request.sessionId);
    formData.append('action', request.action.toString());   
    formData.append('url', request.url);

    return formData;
  }
}
