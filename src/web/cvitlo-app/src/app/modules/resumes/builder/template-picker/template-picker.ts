import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NgOptimizedImage } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';
import { ResumesStore } from '../../resumes-store';
import { ResumeTemplateId } from '../../resume-response';
import { TEMPLATE_OPTIONS } from './template-options';

@Component({
  selector: 'app-template-picker',
  imports: [NgOptimizedImage, LucideAngularModule],
  templateUrl: './template-picker.html',
  styleUrl: './template-picker.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'block' },
})
export class TemplatePicker {
  protected readonly store = inject(ResumesStore);
  protected readonly options = TEMPLATE_OPTIONS;

  protected select(id: ResumeTemplateId): void {
    this.store.updateTemplate(id);
  }
}
