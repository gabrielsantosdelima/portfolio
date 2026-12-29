import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  Injector,
  afterNextRender,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import gsap from 'gsap';
import { Flip } from 'gsap/Flip';
import { LanguageService } from '../../../core/i18n/language.service';
import { TranslationService } from '../../../core/i18n/translation.service';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { MotionService } from '../../../core/motion/motion.service';
import { EmployerSkills } from '../models/employer-skills';
import { SkillCategory } from '../models/skill-category';
import { SkillEmployerFilter } from '../skill-employer-filter/skill-employer-filter';
import { findSubcategoryTranslationKey, groupSkillsBySubcategory } from '../skill-grouping';
import { sortSkillsByName } from '../skill-ordering';

const CATEGORY_COLOR_SECTIONS = [
  'projects',
  'about',
  'experience',
  'skills',
  'certifications',
  'contact',
];

@Component({
  selector: 'app-skill-category-list',
  imports: [SkillEmployerFilter, TranslatePipe],
  templateUrl: './skill-category-list.html',
  styleUrl: './skill-category-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillCategoryList {
  private readonly languageService = inject(LanguageService);
  private readonly translationService = inject(TranslationService);
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly injector = inject(Injector);

  readonly skillCategories = input.required<readonly SkillCategory[]>();
  readonly employerSkills = input<readonly EmployerSkills[]>([]);

  protected readonly pinnedSkillNames = signal<ReadonlySet<string>>(new Set());
  protected readonly selectedOrganization = signal<string | null>(null);

  protected readonly organizations = computed(() =>
    this.employerSkills().map((employer) => employer.organization),
  );

  protected readonly usedSkillNames = computed<ReadonlySet<string> | null>(() => {
    const selectedEmployer = this.employerSkills().find(
      (employer) => employer.organization === this.selectedOrganization(),
    );
    return selectedEmployer ? new Set(selectedEmployer.skillNames) : null;
  });

  protected readonly usedSkillCount = computed(() => {
    const usedSkillNames = this.usedSkillNames();
    return this.skillCategories()
      .flatMap((skillCategory) => skillCategory.skills)
      .filter((skill) => usedSkillNames?.has(skill.name)).length;
  });

  protected readonly orderedSkillCategories = computed(() => {
    const usedSkillNames = this.usedSkillNames();
    const locale = this.languageService.formattingLocale();
    const skillCategories = this.skillCategories().map((skillCategory) => ({
      category: skillCategory.category,
      groups: groupSkillsBySubcategory(skillCategory.skills).map((skillGroup) => ({
        subcategory: skillGroup.subcategory,
        skills: [...sortSkillsByName(skillGroup.skills, locale)].sort(
          (first, second) =>
            Number(usedSkillNames?.has(second.name) ?? false) -
            Number(usedSkillNames?.has(first.name) ?? false),
        ),
      })),
    }));
    const undividedCategories = skillCategories.filter((skillCategory) =>
      skillCategory.groups.every((skillGroup) => skillGroup.subcategory === null),
    );
    const loneCategory =
      undividedCategories.length % 2 === 1 ? undividedCategories.at(-1) : undefined;
    return skillCategories.map((skillCategory) => ({
      ...skillCategory,
      isWide: skillCategory === loneCategory || !undividedCategories.includes(skillCategory),
    }));
  });

  constructor() {
    afterNextRender(() => this.popSkillsIn());
  }

  protected resolveCategoryColor(categoryIndex: number): string {
    const colorSection = CATEGORY_COLOR_SECTIONS[categoryIndex % CATEGORY_COLOR_SECTIONS.length];
    return `var(--color-section-${colorSection})`;
  }

  protected translateSubcategory(subcategory: string): string {
    const translationKey = findSubcategoryTranslationKey(subcategory);
    return translationKey ? this.translationService.translate(translationKey) : subcategory;
  }

  protected showSkillsUsedAt(organization: string | null): void {
    if (!this.motionService.isMotionAllowed()) {
      this.selectedOrganization.set(organization);
      return;
    }
    gsap.registerPlugin(Flip);
    const previousPositions = Flip.getState(
      this.hostElement.nativeElement.querySelectorAll('.skill-item'),
    );
    this.selectedOrganization.set(organization);
    afterNextRender(
      () => Flip.from(previousPositions, { duration: 0.8, ease: 'expo.inOut', stagger: 0.006 }),
      { injector: this.injector },
    );
  }

  protected toggleSkillPin(skillName: string, clickEvent: Event): void {
    this.pinnedSkillNames.update((pinnedSkillNames) => {
      const updatedSkillNames = new Set(pinnedSkillNames);
      if (!updatedSkillNames.delete(skillName)) {
        updatedSkillNames.add(skillName);
      }
      return updatedSkillNames;
    });
    this.sendWaveFrom((clickEvent.currentTarget as HTMLElement).parentElement as HTMLElement);
  }

  private popSkillsIn(): void {
    const revertAnimations = this.motionService.animateWithin(this.hostElement.nativeElement, () => {
      gsap.from('.skill-item', {
        yPercent: 120,
        rotate: -12,
        opacity: 0,
        duration: 0.7,
        ease: 'back.out(2.4)',
        stagger: 0.012,
      });
    });
    this.destroyRef.onDestroy(revertAnimations);
  }

  private sendWaveFrom(originItem: HTMLElement): void {
    this.motionService.animateWithin(this.hostElement.nativeElement, () => {
      const skillItems = gsap.utils.toArray<HTMLElement>('.skill-item');
      gsap.fromTo(
        skillItems,
        { y: 0 },
        {
          y: -18,
          duration: 0.2,
          ease: 'power2.out',
          yoyo: true,
          repeat: 1,
          stagger: { each: 0.02, from: skillItems.indexOf(originItem) },
        },
      );
    });
  }
}
