import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { APP_ROUTES } from '../../core/routes/app-routes';
import { CvTemplateCard } from '../../shared/components/cv-template-card/cv-template-card';
import { RESUME_TEMPLATES } from '../../shared/utils/resume-templates';

@Component({
  selector: 'app-home',
  imports: [RouterLink, CvTemplateCard],
  templateUrl: './home.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'block' },
})
export class Home {
  // The resumes route is guarded: a signed-out visitor is sent to Keycloak's sign-in and back.
  protected readonly link = APP_ROUTES.resumes;
  protected readonly templates = RESUME_TEMPLATES;
}
