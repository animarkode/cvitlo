import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { Dialog } from '@angular/cdk/dialog';
import { LucideAngularModule, LucideIconProvider, LUCIDE_ICONS, BadgePlus, CircleCheck } from 'lucide-angular';
import { ResumesClient } from '../resumes-client';
import { Resume } from '../resume-response';
import { ResumeCard } from './resume-card/resume-card';
import { CvButton } from '../../../shared/components/cv-button/cv-button';
import { CvSpinner } from '../../../shared/components/cv-spinner/cv-spinner';
import { CvConfirmDialog } from '../../../shared/components/cv-confirm-dialog/cv-confirm-dialog';
import { CvToast } from '../../../shared/components/cv-toast/cv-toast';
import { CvTemplateCard } from '../../../shared/components/cv-template-card/cv-template-card';
import { RESUME_TEMPLATES, ResumeTemplateId } from '../../../shared/utils/resume-templates';

@Component({
  selector: 'app-catalog',
  imports: [ResumeCard, LucideAngularModule, CvButton, CvSpinner, CvToast, CvTemplateCard],
  providers: [{ provide: LUCIDE_ICONS, multi: true, useValue: new LucideIconProvider({ BadgePlus, CircleCheck }) }],
  templateUrl: './catalog.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Catalog implements OnInit {
  private readonly client = inject(ResumesClient);
  private readonly router = inject(Router);
  private readonly dialog = inject(Dialog);
  private readonly destroyRef = inject(DestroyRef);

  readonly resumes = signal<Resume[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly creating = signal(false);

  protected readonly templates = RESUME_TEMPLATES;

  ngOnInit(): void {
    this.loadResumes();
  }

  private loadResumes(): void {
    this.loading.set(true);
    this.client.getAll().subscribe({
      next: resumes => {
        this.resumes.set(resumes);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load resumes.');
        this.loading.set(false);
      },
    });
  }

  // "New Resume" passes no template, so the API's default (Modern) applies.
  createResume(template?: ResumeTemplateId): void {
    this.creating.set(true);
    this.client.create(template).subscribe({
      next: resume => this.router.navigate(['/resumes', resume.id]),
      error: () => {
        this.creating.set(false);
        this.error.set('Failed to create resume.');
      },
    });
  }

  deleteResume(id: string): void {
    const dialogRef = this.dialog.open(CvConfirmDialog, {
      data: {
        title: 'Delete Resume',
        message: 'Are you sure you want to delete this resume? This action cannot be undone.',
        confirmLabel: 'Delete',
      },
      panelClass: 'cv-dialog-panel',
      backdropClass: 'cv-dialog-backdrop',
    });

    dialogRef.closed.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(confirmed => {
      if (confirmed) {
        this.client.delete(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
          next: () => this.resumes.update(list => list.filter(r => r.id !== id)),
          error: () => this.error.set('Failed to delete resume.'),
        });
      }
    });
  }

  navigateTo(id: string): void {
    this.router.navigate(['/resumes', id]);
  }

  renameResume(id: string, title: string): void {
    this.client.updateTitle(id, title).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.resumes.update(list =>
        list.map(r => (r.id === id ? { ...r, title } : r)),
      ),
      error: () => this.error.set('Failed to rename resume.'),
    });
  }
}
