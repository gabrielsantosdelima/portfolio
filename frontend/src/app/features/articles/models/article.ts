export interface Article {
  readonly title: string;
  readonly url: string;
  readonly publishedAt: string;
  readonly summary: string | null;
  readonly tags: readonly string[];
}
