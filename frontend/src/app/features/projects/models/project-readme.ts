export interface ProjectReadme {
  readonly name: string;
  readonly description: string | null;
  readonly repositoryUrl: string;
  readonly homepageUrl: string | null;
  readonly readmeHtml: string;
}
