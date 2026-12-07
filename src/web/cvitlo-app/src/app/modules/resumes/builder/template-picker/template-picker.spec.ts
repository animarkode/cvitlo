import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { LUCIDE_ICONS, LucideIconProvider, CircleCheck } from 'lucide-angular';
import { TemplatePicker } from './template-picker';
import { ResumesStore } from '../../resumes-store';
import { ResumeTemplateId } from '../../resume-response';
import { mockResumesStore } from '../../../../shared/testing/mock-resumes-store';
import { expectNoAxeViolations } from '../../../../shared/testing/axe';

describe('TemplatePicker', () => {
  let fixture: ComponentFixture<TemplatePicker>;

  const template = signal<ResumeTemplateId>('modern');
  const updateTemplate = vi.fn();

  beforeEach(async () => {
    vi.clearAllMocks();
    template.set('modern');

    await TestBed.configureTestingModule({
      imports: [TemplatePicker],
      providers: [
        { provide: ResumesStore, useValue: { ...mockResumesStore(), template, updateTemplate } },
        { provide: LUCIDE_ICONS, multi: true, useValue: new LucideIconProvider({ CircleCheck }) },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TemplatePicker);
    await fixture.whenStable();
    fixture.detectChanges();
  });

  function radios(): HTMLInputElement[] {
    return Array.from(fixture.nativeElement.querySelectorAll('input[type="radio"]'));
  }

  it('renders Modern and Classic in one radio group', () => {
    const inputs = radios();

    expect(inputs.map(i => i.value)).toEqual(['modern', 'classic']);
    expect(new Set(inputs.map(i => i.name)).size).toBe(1);
    expect(fixture.nativeElement.querySelector('fieldset legend').textContent).toContain('Template');
    expect(fixture.nativeElement.textContent).toContain('Modern');
    expect(fixture.nativeElement.textContent).toContain('Classic');
  });

  it('checks the template held by the store', () => {
    expect(radios().map(i => i.checked)).toEqual([true, false]);

    template.set('classic');
    fixture.detectChanges();

    expect(radios().map(i => i.checked)).toEqual([false, true]);
  });

  it('shows a check icon only on the selected card', () => {
    expect(fixture.nativeElement.querySelectorAll('lucide-icon').length).toBe(1);
  });

  it('saves the template through the store when a radio is chosen', () => {
    radios()[1].click();

    expect(updateTemplate).toHaveBeenCalledWith('classic');
  });

  it('has no AXE violations', async () => {
    await expectNoAxeViolations(fixture);
  }, 20_000);
});
