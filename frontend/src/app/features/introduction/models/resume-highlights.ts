import { ResumeHighlight } from './resume-highlight';
import { ResumeVolumeHighlight } from './resume-volume-highlight';

export interface ResumeHighlights {
  readonly volumeHighlight: ResumeVolumeHighlight | null;
  readonly improvementHighlights: readonly ResumeHighlight[];
}
