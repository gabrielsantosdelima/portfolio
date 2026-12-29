import { TestBed } from '@angular/core/testing';
import { MIGRATION_LINES } from './migration-lines';
import { MigrationStage } from './migration-stage';

describe('MigrationStage', () => {
  async function renderStage(): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [MigrationStage] }).compileComponents();
    const stageFixture = TestBed.createComponent(MigrationStage);
    await stageFixture.whenStable();
    return stageFixture.nativeElement as HTMLElement;
  }

  function countMigratedLines(renderedStage: HTMLElement): number {
    return renderedStage.querySelectorAll('.migration-line-migrated').length;
  }

  it('shows the finished migration straight away when motion is unavailable', async () => {
    const renderedStage = await renderStage();

    expect(countMigratedLines(renderedStage)).toBe(MIGRATION_LINES.length);
  });

  it('migrates as many lines as the visitor drags the control to', async () => {
    const renderedStage = await renderStage();
    const progressControl = renderedStage.querySelector<HTMLInputElement>('#migration-progress')!;

    progressControl.value = '50';
    progressControl.dispatchEvent(new Event('input'));
    TestBed.tick();

    expect(countMigratedLines(renderedStage)).toBe(MIGRATION_LINES.length / 2);
  });
});
