import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  ElementRef,
  inject,
  input,
  OnInit,
  signal,
  viewChild,
} from '@angular/core';
import { DOCUMENT, NgOptimizedImage } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';
import { ResumesStore } from '../../resumes-store';
import { RESUME_TEMPLATES, ResumeTemplateId } from '../../../../shared/utils/resume-templates';

@Component({
  selector: 'app-template-menu',
  imports: [NgOptimizedImage, LucideAngularModule],
  templateUrl: './template-menu.html',
  styleUrl: './template-menu.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'relative flex', '(keydown.escape)': 'close()' },
})
export class TemplateMenu implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  private readonly elementRef = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly document = inject(DOCUMENT);
  private readonly trigger = viewChild.required<ElementRef<HTMLButtonElement>>('trigger');
  protected readonly store = inject(ResumesStore);

  // Opens away from the island, as the language menu does: left beside the preview, up from the bottom bar.
  readonly placement = input<'left' | 'top'>('left');

  protected readonly templates = RESUME_TEMPLATES;
  protected readonly open = signal(false);
  protected readonly triggerLabel = computed(() => {
    const current = this.templates.find(t => t.id === this.store.template());
    return current ? `Template: ${current.name}` : 'Template';
  });

  ngOnInit(): void {
    this.registerOutsideClickListener();
  }

  protected toggle(): void {
    this.open.update(value => !value);
  }

  protected select(id: ResumeTemplateId): void {
    this.open.set(false);
    this.trigger().nativeElement.focus();
    if (id !== this.store.template()) {
      this.store.updateTemplate(id);
    }
  }

  protected close(): void {
    if (!this.open()) {
      return;
    }
    this.open.set(false);
    this.trigger().nativeElement.focus();
  }

  // Capture phase, as in the localization menu, so a bubble-phase stopPropagation cannot keep it open.
  private registerOutsideClickListener(): void {
    const handler = (event: MouseEvent): void => {
      if (this.open() && !this.elementRef.nativeElement.contains(event.target as Node)) {
        this.open.set(false);
      }
    };
    this.document.addEventListener('click', handler, { capture: true });
    this.destroyRef.onDestroy(() => this.document.removeEventListener('click', handler, { capture: true }));
  }
}
