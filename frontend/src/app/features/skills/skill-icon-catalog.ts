const SKILL_ICON_DIRECTORY = '/icons/skills';

const SKILL_ICON_FILE_NAMES: Readonly<Record<string, string>> = {
  csharp: 'csharp.svg',
  dotnet: 'dotnet.svg',
  aspnetcore: 'dotnet.svg',
  efcore: 'efcore.svg',
  swagger: 'swagger.svg',
  rabbitmq: 'rabbitmq.svg',
  cobol: 'cobol.svg',
  angular: 'angular.svg',
  react: 'react.svg',
  typescript: 'typescript.svg',
  javascript: 'javascript.svg',
  rxjs: 'rxjs.svg',
  sass: 'sass.svg',
  sqlserver: 'sqlserver.svg',
  postgresql: 'postgresql.svg',
  oracle: 'oracle.svg',
  mongodb: 'mongodb.svg',
  redis: 'redis.svg',
  docker: 'docker.svg',
  azure: 'azure.svg',
  aws: 'aws.svg',
  azuredevops: 'azuredevops.svg',
  githubactions: 'githubactions.svg',
  git: 'git.svg',
  bicep: 'bicep.svg',
  opentelemetry: 'opentelemetry.svg',
  xunit: 'xunit.png',
  vitest: 'vitest.svg',
  playwright: 'playwright.svg',
};

export function resolveSkillIconPath(iconIdentifier: string): string | null {
  const iconFileName = SKILL_ICON_FILE_NAMES[iconIdentifier];
  return iconFileName ? `${SKILL_ICON_DIRECTORY}/${iconFileName}` : null;
}
