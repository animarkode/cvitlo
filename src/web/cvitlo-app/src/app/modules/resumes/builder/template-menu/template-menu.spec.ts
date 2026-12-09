import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { LUCIDE_ICONS, LucideIconProvider, LayoutTemplate, CircleCheck } from 'lucide-angular';
import { TemplateMenu } from './template-menu';
import { ResumesStore } from '../../resumes-store';
import { ResumeTemplateId } from '../../../../shared/utils/resume-templates';
import { mockResumesStore } from '../../../../shared/testing/mock-resumes-store';
import { expectNoAxeViolations } from '../../../../shared/testing/axe';

describe('TemplateMenu', () => {
  let fixture: ComponentFixture<TemplateMenu>;
  const template = signal<ResumeTemplateId>('modern');
  const updateTemplate = vi.fn();

  beforeEach(async () => {
    vi.clearAllMocks();
    template.set('modern');

    await TestBed.configureTestingModule({
      imports: [TemplateMenu],
      providers: [
        { provide: ResumesStore, useValue: { ...mockResumesStore(), template, updateTemplate } },
        { provide: LUCIDE_ICONS, multi: true, useValue: new LucideIconProvider({ LayoutTemplate, CircleCheck }) },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TemplateMenu);
    await fixture.whenStable();
    fixture.detectChanges();
  });

  function trigger(): HTMLButtonElement {
    return fixture.nativeElement.querySelector('[data-testid="template-menu-trigger"]');
  }

  function items(): HTMLButtonElement[] {
    return Array.from(fixture.nativeElement.querySelectorAll('[role="menuitemradio"]'));
  }

  it('names the current template on the trigger', () => {
    expect(trigger().getAttribute('aria-label')).toBe('Template: Modern');
    template.set('classic');
    fixture.detectChanges();
    expect(trigger().getAttribute('aria-label')).toBe('Template: Classic');
  });

  it('opens on trigger click and lists every template', () => {
    expect(trigger().getAttribute('aria-expanded')).toBe('false');

    trigger().click();
    fixture.detectChanges();

    expect(trigger().getAttribute('aria-expanded')).toBe('true');
    expect(items().map(i => i.textContent?.trim())).toEqual(['Modern', 'Classic']);
    expect(items().map(i => i.getAttribute('aria-checked'))).toEqual(['true', 'false']);
  });

  it('saves the chosen template, closes and returns focus to the trigger', () => {
    trigger().click();
    fixture.detectChanges();

    items()[1].click();
    fixture.detectChanges();

    expect(updateTemplate).toHaveBeenCalledWith('classic');
    expect(trigger().getAttribute('aria-expanded')).toBe('false');
    expect(document.activeElement).toBe(trigger());
  });

  it('does not save when the current template is chosen again', () => {
    trigger().click();
    fixture.detectChanges();

    items()[0].click();

    expect(updateTemplate).not.toHaveBeenCalled();
  });

  it('closes on Escape', () => {
    trigger().click();
    fixture.detectChanges();

    fixture.nativeElement.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true }));
    fixture.detectChanges();

    expect(trigger().getAttribute('aria-expanded')).toBe('false');
  });

  it('closes on a click outside', () => {
    trigger().click();
    fixture.detectChanges();

    document.body.click();
    fixture.detectChanges();

    expect(trigger().getAttribute('aria-expanded')).toBe('false');
  });

  it('has no AXE violations while open', async () => {
    trigger().click();
    fixture.detectChanges();
    await expectNoAxeViolations(fixture);
  }, 20_000);
});
