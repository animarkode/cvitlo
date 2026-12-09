import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Home } from './home';

describe('Home', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        provideRouter([]),
      ],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(Home);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should lead to the resumes, whose guard handles signing in', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    const hrefs = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('a')).map((a) => a.getAttribute('href'));
    expect(hrefs).toContain('/resumes');
  });

  it('shows every template, each leading to the resumes', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    const cards = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('li a'));
    expect(cards.map(a => a.textContent)).toEqual([
      expect.stringContaining('Modern'),
      expect.stringContaining('Classic'),
    ]);
    expect(cards.every(a => a.getAttribute('href') === '/resumes')).toBe(true);
  });
});
