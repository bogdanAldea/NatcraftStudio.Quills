export interface CreatorInfoViewModel {
    progress: ProgressViewModel;
    steps: StepViewModel[];
}

export interface ProgressViewModel {
    title: string;
    description: string;
    percent: number;
}

export interface StepViewModel {
    name: string;
    isCompleted: boolean
}