export interface AboutProfile {
  readonly name: string;
  readonly headline: string;
  readonly location: string | null;
  readonly bioParagraphs: readonly string[];
  readonly photoPath: string;
  readonly photoAltText: string;
}
