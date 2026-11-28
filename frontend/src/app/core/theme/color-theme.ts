export const COLOR_THEMES = ['light', 'dark'] as const;

export type ColorTheme = (typeof COLOR_THEMES)[number];

export function isColorTheme(candidate: string | null): candidate is ColorTheme {
  return COLOR_THEMES.some((colorTheme) => colorTheme === candidate);
}
