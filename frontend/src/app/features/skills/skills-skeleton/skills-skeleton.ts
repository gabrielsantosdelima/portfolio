import { ChangeDetectionStrategy, Component } from '@angular/core';

const NUMBER_OF_SKELETON_ITEMS = 8;

@Component({
  selector: 'app-skills-skeleton',
  templateUrl: './skills-skeleton.html',
  styleUrl: './skills-skeleton.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsSkeleton {
  protected readonly skeletonItemIndexes = Array.from(
    { length: NUMBER_OF_SKELETON_ITEMS },
    (_, skeletonItemIndex) => skeletonItemIndex,
  );
}
