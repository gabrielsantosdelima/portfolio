export interface Project {
  readonly name: string;
  readonly description: string | null;
  readonly primaryLanguage: string | null;
  readonly topics: readonly string[];
  readonly starCount: number;
  readonly lastPushedAt: string;
  readonly repositoryUrl: string;
  readonly homepageUrl: string | null;
  readonly isFeatured: boolean;
}
