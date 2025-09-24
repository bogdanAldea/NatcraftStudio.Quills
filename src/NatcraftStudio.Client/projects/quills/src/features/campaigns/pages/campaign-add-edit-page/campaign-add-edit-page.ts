import { Component, inject } from '@angular/core';
import { InfobarService, QuickLinksWidget, NavigationalIconLink, StepViewModel, CreatorStepInfoWidget, CreatorInfoViewModel } from '@shared/natcraft-ui';
import { CampaignProfileStep } from '../../components/campaign-profile-step/campaign-profile-step';
import { CampaignPictureStep } from '../../components/campaign-picture-step/campaign-picture-step';
import { CampaignSettingsStep } from '../../components/campaign-settings-step/campaign-settings-step';
import { CampaignSubmitStep } from '../../components/campaign-submit-step/campaign-submit-step';
import { CommonModule } from '@angular/common';
import { CampaignProxy } from '../../proxy/campaign.proxy';
import { BehaviorSubject, EMPTY, filter, forkJoin, map, merge, Observable, of, shareReplay, switchMap, take, tap } from 'rxjs';
import { CampaignCacheResponse, CampaignRequirementsResponse, IntVerbose } from '@shared/natcraft-auth';

@Component({
  selector: 'app-campaign-add-edit-page',
  imports: [
    CommonModule,
    CampaignProfileStep,
    CampaignPictureStep,
    CampaignSettingsStep,
    CampaignSubmitStep
  ],
  templateUrl: './campaign-add-edit-page.html',
  styleUrl: './campaign-add-edit-page.scss'
})
export class CampaignAddEditPage {
  proxy = inject(CampaignProxy);
  infobarService = inject(InfobarService);

  creatorWidgetViewModel: CreatorInfoViewModel | undefined;
  campaignCacheResponse$?: Observable<CampaignCacheResponse>

  private _loadTrigger$ = new BehaviorSubject<void>(undefined);
  private _saveTrigger$ = new BehaviorSubject<Observable<CampaignCacheResponse> | null>(null);

  private _modelSubject = new BehaviorSubject<ResourceViewModel<CampaignRequirementsResponse, CampaignCacheResponse> | null>(null);
  public model$ = this._modelSubject.asObservable();

  public resourceViewModel$: Observable<ResourceViewModel<CampaignRequirementsResponse, CampaignCacheResponse> | null> | undefined;

  ngOnInit() {
    this.resourceViewModel$ = merge(this._triggerLoad(), this._triggerSave()).pipe(
      shareReplay(1),
      tap(result => {
        this._createViewModelOfCampaignCreator(result.progress!.requiredSteps, result.progress!.completedSteps);
        this._createCampaignCreatorInfoWidget();
        })
    );
  }

  save(progress: Observable<CampaignCacheResponse>): void {
    this._saveTrigger$.next(progress);
  }

  private _triggerLoad(): Observable<ResourceViewModel<CampaignRequirementsResponse, CampaignCacheResponse>> {
    return this._loadTrigger$.pipe(
      switchMap(() => this._getInitial()),
      tap(data => this._modelSubject.next(data)),
      shareReplay(1)
    )
  }

  private _triggerSave(): Observable<ResourceViewModel<CampaignRequirementsResponse, CampaignCacheResponse>> {
    return this._saveTrigger$.pipe(
      filter((saveProgress$): saveProgress$ is Observable<CampaignCacheResponse> => !!saveProgress$),
      switchMap(saveProgress$ =>
        this.model$.pipe(
          take(1),
          switchMap(current => {
            if (!current) return EMPTY;
            return saveProgress$.pipe(
              map(progress => ({
                ...current,
                progress,
              }) as ResourceViewModel<CampaignRequirementsResponse, CampaignCacheResponse>),
              tap(updated => this._modelSubject.next(updated))
            );
          })
        )
      ),
      shareReplay(1)
    );
  }

  private _getInitial() {
    return forkJoin({
      requirements: this.proxy.getCampaignRequirements(),
      progress: this._getCampaignCacheSession()
    })
  }

  private _getCampaignCacheSession(): Observable<CampaignCacheResponse | null> {
    return this.proxy.checkCampaignCache().pipe(
      switchMap(response => {
        if (response)
          return this._handleIfUserHasSession();
        return this._startNewSession();
      }),
      shareReplay(1)
    )
  }

  private _handleIfUserHasSession() {
    return this.promptUserForResumeSession().pipe(
      switchMap(resume => {
        return this._checkIfUserWantsToResumeSession(resume);
      })
    )
  }

  private _checkIfUserWantsToResumeSession(wantsToResume: boolean): Observable<CampaignCacheResponse | null> {
    if (wantsToResume) {
      return this.proxy.checkCampaignCache();
    }

    return this.proxy.startCampaignCache();
  }

  private _startNewSession() {
    return this.proxy.startCampaignCache();
  }

  protected promptUserForResumeSession(): Observable<boolean> {
    const confirmed = window.confirm("Are you sure you want to proceed?")
    return of(confirmed);
  }

  private _createViewModelOfCampaignCreator(requiredSteps: IntVerbose[], completedSteps: IntVerbose[]): void {
    const stepViewModels: StepViewModel[] = []
    let completionPercent: number = 0;

    const completedNames = new Set(completedSteps.map(step => step.name));

    requiredSteps.forEach(step => {
      const model: StepViewModel = {
        name: step.name,
        isCompleted: completedNames.has(step.name),
      }

      stepViewModels.push(model);
    });

    const completedCount = stepViewModels.filter(step => step.isCompleted).length;
    const totalCount = stepViewModels.length;

    completionPercent = totalCount > 0 
      ? Math.round((completedCount / totalCount) * 100)
      : 0;

      this.creatorWidgetViewModel = {
        progress: {
          title: "Campaign Creator",
          description: "Follow these simple steps in order to create your campaign characters.",
          percent: completionPercent,
        },
        steps: stepViewModels
      }
  }

  private _createCampaignCreatorInfoWidget() {
    this.infobarService.addWidget({
            id: 'creatorStepWidget',
            component: CreatorStepInfoWidget,
            inputs: {
              viewModel: this.creatorWidgetViewModel
            }
          })
  }
}

export interface ResourceViewModel<TRequirements, TProgress> {
  requirements: TRequirements;
  progress: TProgress | null;
}