export interface ResumeHighlight {
  readonly organization: string;
  readonly statement: string;
  readonly improvementPercentage: number;
  readonly beforeMilliseconds: number | null;
  readonly afterMilliseconds: number | null;
}
