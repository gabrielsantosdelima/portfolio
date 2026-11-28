import { BootstrapContext, bootstrapApplication } from '@angular/platform-browser';
import { App } from './app/app';
import { serverApplicationConfig } from './app/app.config.server';

const bootstrapServerApplication = (bootstrapContext: BootstrapContext) =>
  bootstrapApplication(App, serverApplicationConfig, bootstrapContext);

export default bootstrapServerApplication;
