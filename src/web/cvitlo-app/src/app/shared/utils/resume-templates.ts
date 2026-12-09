/** Template ids the API accepts; `modern` is what a resume gets when none is chosen. */
export type ResumeTemplateId = 'modern' | 'classic';

/** A template as the template cards and the preview's template menu show it. */
export interface ResumeTemplateOption {
  id: ResumeTemplateId;
  name: string;
  thumbnail: string;
  description: string;
}

export const RESUME_TEMPLATES: readonly ResumeTemplateOption[] = [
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
