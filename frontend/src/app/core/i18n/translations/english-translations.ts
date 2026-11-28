export const ENGLISH_TRANSLATIONS = {
  'common.tryAgain': 'Try again',
  'common.opensInNewTab': '(opens in a new tab)',
  'common.opensInNewTabFor': 'for {name} (opens in a new tab)',
  'common.opensInNewTabOf': 'of {name} (opens in a new tab)',
  'common.of': 'of {name}',

  'navigation.mainLabel': 'Main',
  'navigation.projects': 'Projects',
  'navigation.skills': 'Skills',
  'navigation.experience': 'Experience',
  'navigation.certifications': 'Certifications',
  'navigation.articles': 'Articles',
  'navigation.about': 'About',

  'language.switcherLabel': 'Language',
  'language.englishLabel': 'English',
  'language.portugueseLabel': 'Português (Brasil)',

  'theme.switchToDark': 'Switch to dark theme',
  'theme.switchToLight': 'Switch to light theme',

  'seo.imageAlt': 'Gabriel Lima, software developer',
  'seo.projectsDescription':
    'Public GitHub projects by Gabriel Lima, software developer: repositories, languages and READMEs.',
  'seo.skillsDescription':
    'The technologies Gabriel Lima works with, grouped by area, plus language usage across GitHub.',
  'seo.experienceDescription': 'Work and education timeline of Gabriel Lima, software developer.',
  'seo.certificationsDescription':
    'Professional certifications held by Gabriel Lima, each verifiable with its issuer.',
  'seo.articlesDescription': 'Latest articles written by Gabriel Lima on dev.to.',
  'seo.aboutDescription':
    'About Gabriel Lima, a software developer: background, focus and what is next.',

  'footer.socialLinksLabel': 'Social links',

  'resume.download': 'Download resume',
  'resume.preparing': 'Preparing resume…',
  'resume.failed': 'The resume could not be downloaded right now. Please try again in a moment.',

  'about.title': 'About',
  'about.loading': 'Loading about…',
  'about.unavailableTitle': 'About is unavailable',
  'about.unavailableMessage':
    "We couldn't load this section right now. Please try again in a moment.",

  'articles.title': 'Articles',
  'articles.subtitle': 'Latest posts from my dev.to feed.',
  'articles.listLabel': 'Latest articles',
  'articles.tagsLabel': 'Tags',
  'articles.loading': 'Loading articles…',
  'articles.unavailableTitle': 'Articles are unavailable',
  'articles.unavailableMessage':
    "We couldn't load the articles right now. Please try again in a moment.",
  'articles.emptyTitle': 'No articles yet',
  'articles.emptyMessage': 'Nothing has been published on dev.to so far.',

  'certifications.title': 'Certifications',
  'certifications.subtitle': 'Credentials I hold, each one verifiable with its issuer.',
  'certifications.listLabel': 'Certifications',
  'certifications.badgeAlt': '{name} badge',
  'certifications.issued': 'Issued',
  'certifications.expired': 'Expired',
  'certifications.expires': 'Expires',
  'certifications.credentialId': 'Credential ID',
  'certifications.verify': 'Verify credential',
  'certifications.loading': 'Loading certifications…',
  'certifications.unavailableTitle': 'Certifications are unavailable',
  'certifications.unavailableMessage':
    "We couldn't load the certifications right now. Please try again in a moment.",
  'certifications.emptyTitle': 'No certifications yet',
  'certifications.emptyMessage': 'Nothing to show here right now.',

  'experience.title': 'Experience',
  'experience.subtitle': 'Where I have worked and studied, newest first.',
  'experience.loading': 'Loading experience…',
  'experience.unavailableTitle': 'Experience is unavailable',
  'experience.unavailableMessage':
    "We couldn't load the timeline right now. Please try again in a moment.",
  'experience.emptyTitle': 'Nothing here yet',
  'experience.emptyMessage': 'No experience has been added so far.',
  'experience.workHeading': 'Work',
  'experience.educationHeading': 'Education',
  'experience.to': 'to',
  'experience.present': 'Present',

  'projects.title': 'Projects',
  'projects.subtitle':
    'Public repositories from GitHub. Featured ones first, then most recently updated.',
  'projects.listLabel': 'Projects',
  'projects.featured': 'Featured',
  'projects.readme': 'README',
  'projects.language': 'Language',
  'projects.updated': 'Updated',
  'projects.topicsLabel': 'Topics',
  'projects.repository': 'Repository',
  'projects.liveDemo': 'Live demo',
  'projects.oneStar': '1 star',
  'projects.manyStars': '{count} stars',
  'projects.emptyTitle': 'No projects yet',
  'projects.emptyMessage': 'There are no public projects to show right now. Check back soon.',
  'projects.unavailableTitle': 'Projects are unavailable',
  'projects.unavailableMessage':
    "We couldn't load the projects right now. Please try again in a moment.",
  'projects.filterLabel': 'Filter projects',
  'projects.searchLabel': 'Search',
  'projects.searchPlaceholder': 'Name or description',
  'projects.languageFilterLabel': 'Language',
  'projects.allLanguages': 'All languages',
  'projects.topicFilterLabel': 'Topic',
  'projects.allTopics': 'All topics',
  'projects.oneProject': '1 project',
  'projects.manyProjects': '{count} projects',
  'projects.noMatchesTitle': 'Nothing matches',
  'projects.noMatchesMessage': 'No project fits that search and those filters.',
  'projects.clearFilters': 'Clear filters',
  'projects.detailBack': 'All projects',
  'projects.detailLoading': 'Loading project…',
  'projects.detailNotFoundTitle': 'Project not found',
  'projects.detailNotFoundMessage':
    'There is no public project with that name, or it has no README to show.',
  'projects.detailUnavailableTitle': 'The README is unavailable',
  'projects.detailUnavailableMessage':
    "We couldn't load this project right now. Please try again in a moment.",

  'skills.title': 'Skills',
  'skills.subtitle': 'The technologies I work with, grouped by area.',
  'skills.emptyTitle': 'No skills yet',
  'skills.emptyMessage': 'There are no skills to show right now. Check back soon.',
  'skills.unavailableTitle': 'Skills are unavailable',
  'skills.unavailableMessage':
    "We couldn't load the skills right now. Please try again in a moment.",
  'skills.languageUsageAsideLabel': 'Language usage on GitHub',
  'skills.languageUsageTitle': 'Languages on GitHub',
  'skills.languageUsageSubtitle': 'Share of code across my public repositories.',
  'skills.languageUsageLoading': 'Loading language usage…',
  'skills.languageUsageUnavailable': 'Language usage is unavailable right now.',
  'skills.languageUsageEmpty': 'No language data yet.',
} as const;

export type TranslationKey = keyof typeof ENGLISH_TRANSLATIONS;
