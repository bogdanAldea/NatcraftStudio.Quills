import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, Input, OnInit, Output } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { CacheCampaignProfileCommand, CampaignCacheResponse, CampaignRequirementsResponse, ProgressSaveAction } from '@shared/natcraft-auth';
import { Button, FieldTemplate, InputField } from '@shared/natcraft-ui';
import { Observable } from 'rxjs';
import { CampaignProfileForm } from '../../forms/campaign.form';
import { CampaignProxy } from '../../proxy/campaign.proxy';

@Component({
  selector: 'app-campaign-profile-step',
  imports: [
    ReactiveFormsModule,
    CommonModule,
    FieldTemplate,
    InputField,
    Button
  ],
  templateUrl: './campaign-profile-step.html',
  styleUrl: './campaign-profile-step.scss'
})
export class CampaignProfileStep implements OnInit {
  proxy = inject(CampaignProxy);
  form: CampaignProfileForm | undefined;

  @Input() 
  requirements: CampaignRequirementsResponse | undefined;

  @Input()
  progress: CampaignCacheResponse | null | undefined;

  @Output()
  progressSavedEvent: EventEmitter<Observable<CampaignCacheResponse>> = new EventEmitter();

  ngOnInit(): void {
    console.log(this.requirements, this.progress)

    if (this.requirements && this.progress) {
      this.form = new CampaignProfileForm(this.requirements, this.progress);
    }
  }

  get isFormDisabledWhenInvalid(): boolean {
    return !this.form?.valid;
  }

  save() {
    const isFormValid = this.form?.valid;

    if (isFormValid) {
      const request = this._createRequest();
      const savedEvent = this.proxy.cacheCampaignProfile(request);
      this.progressSavedEvent.emit(savedEvent);
    }
  }

  private _createRequest(): CacheCampaignProfileCommand {
    const request: CacheCampaignProfileCommand = {
      action: ProgressSaveAction.Create,
      sessionId: this.progress!.sessionId,
      title: this.form?.title.value,
      synopsys: this.form?.synopsis.value,
      tags: (this.form?.tags.value ?? '')
        .split(', ')
        .map((x: string) => x.trim()) 
    }

    return request;
  }
}
