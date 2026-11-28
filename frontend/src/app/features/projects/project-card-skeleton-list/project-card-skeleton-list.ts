import { ChangeDetectionStrategy, Component } from '@angular/core';

const NUMBER_OF_SKELETON_CARDS = 6;

@Component({
  selector: 'app-project-card-skeleton-list',
  templateUrl: './project-card-skeleton-list.html',
  styleUrl: './project-card-skeleton-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectCardSkeletonList {
  protected readonly skeletonCardIndexes = Array.from(
    { length: NUMBER_OF_SKELETON_CARDS },
    (_, skeletonCardIndex) => skeletonCardIndex,
  );
}
