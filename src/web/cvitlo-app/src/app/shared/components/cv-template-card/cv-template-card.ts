import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { NgOptimizedImage } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';
import { ResumeTemplateOption } from '../../utils/resume-templates';

// Presentational only: the wrapping link or button owns interaction and focus; give it `group` for the hover border.
@Component({
  selector: 'cv-template-card',
  imports: [NgOptimizedImage, LucideAngularModule],
  templateUrl: './cv-template-card.html',
  styleUrl: './cv-template-card.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'block h-full' },
})
export class CvTemplateCard {
  /** The template to show. */
  readonly template = input.required<ResumeTemplateOption>();
  /** Marks the card as the current choice with a heavier border and a check icon. */
  readonly selected = input(false);
}
