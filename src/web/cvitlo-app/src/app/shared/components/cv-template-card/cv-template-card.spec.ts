import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LUCIDE_ICONS, LucideIconProvider, CircleCheck } from 'lucide-angular';
import { CvTemplateCard } from './cv-template-card';
import { RESUME_TEMPLATES } from '../../utils/resume-templates';

describe('CvTemplateCard', () => {
  let fixture: ComponentFixture<CvTemplateCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CvTemplateCard],
      providers: [{ provide: LUCIDE_ICONS, multi: true, useValue: new LucideIconProvider({ CircleCheck }) }],
    }).compileComponents();

    fixture = TestBed.createComponent(CvTemplateCard);
    fixture.componentRef.setInput('template', RESUME_TEMPLATES[1]);
    fixture.detectChanges();
  });

  it('shows the thumbnail, name and description', () => {
    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('img')?.getAttribute('src')).toContain('/templates/classic.svg');
    expect(el.textContent).toContain('Classic');
    expect(el.textContent).toContain('ATS-friendly');
  });

  it('shows the check icon only when selected', () => {
    expect(fixture.nativeElement.querySelector('lucide-icon')).toBeNull();

    fixture.componentRef.setInput('selected', true);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('lucide-icon')).not.toBeNull();
  });
});
