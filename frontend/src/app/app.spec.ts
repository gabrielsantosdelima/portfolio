import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('renders the router outlet inside the main landmark', async () => {
    const applicationFixture = TestBed.createComponent(App);
    await applicationFixture.whenStable();
    const renderedApplicationElement = applicationFixture.nativeElement as HTMLElement;

    const mainLandmark = renderedApplicationElement.querySelector('main');

    expect(mainLandmark).not.toBeNull();
    expect(mainLandmark?.querySelector('router-outlet')).not.toBeNull();
  });
});
