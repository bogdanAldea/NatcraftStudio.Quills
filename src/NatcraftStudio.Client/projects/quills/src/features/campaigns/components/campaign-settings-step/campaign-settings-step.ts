import { Component, EventEmitter, inject, Input, OnInit, Output } from '@angular/core';
import { Button, DropdownField, FieldTemplate } from '@shared/natcraft-ui';
import { CampaignSettingsForm } from '../../forms/campaign.form';
import { CampaignRequirementsResponse, CampaignCacheResponse, CacheCampaignSettingsCommand, ProgressSaveAction } from '@shared/natcraft-auth';
import { Observable } from 'rxjs';
import { CampaignProxy } from '../../proxy/campaign.proxy';
import { ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-campaign-settings-step',
  imports: [
    Button,
    FieldTemplate, 
    DropdownField,
    ReactiveFormsModule,
    
  ],
  templateUrl: './campaign-settings-step.html',
  styleUrl: './campaign-settings-step.scss'
})
export class CampaignSettingsStep implements OnInit {
  proxy = inject(CampaignProxy);
  form: CampaignSettingsForm | undefined;

  @Input() 
  requirements: CampaignRequirementsResponse | undefined;

  @Input()
  progress: CampaignCacheResponse | null | undefined;

  @Output()
  progressSavedEvent: EventEmitter<Observable<CampaignCacheResponse>> = new EventEmitter();

  ngOnInit(): void {
    if (this.requirements && this.progress) {
      this.form = new CampaignSettingsForm(this.requirements, this.progress);
    }
  }

  get isFormDisabledWhenInvalid(): boolean {
    return !this.form?.valid;
  }

  save() {
    const isFormValid = this.form?.valid;

    if (isFormValid) {
      const request = this._createRequest();
      const savedEvent = this.proxy.cacheCampaignSettings(request);
      this.progressSavedEvent.emit(savedEvent);
    }
  }

  private _createRequest(): CacheCampaignSettingsCommand {
    const request: CacheCampaignSettingsCommand = {
      action: ProgressSaveAction.Create,
      sessionId: this.progress!.sessionId,
      publication: this.form?.publication.value,
      mode: this.form?.publication.value
    }

    return request;
  }
}
