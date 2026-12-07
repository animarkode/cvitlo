import { ResumeTemplateId } from '../../resume-response';

export interface TemplateOption {
  id: ResumeTemplateId;
  name: string;
  thumbnail: string;
  description: string;
}

export const TEMPLATE_OPTIONS: readonly TemplateOption[] = [
  {
    id: 'modern',
    name: 'Modern',
    thumbnail: '/templates/modern.svg',
    description: 'Colourful header band with a two-tone layout.',
  },
  {
    id: 'classic',
    name: 'Classic',
    thumbnail: '/templates/classic.svg',
    description: 'Single-column black-on-white serif, ATS-friendly.',
  },
];
