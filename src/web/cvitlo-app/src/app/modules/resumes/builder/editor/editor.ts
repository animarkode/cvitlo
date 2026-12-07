import { ChangeDetectionStrategy, Component } from '@angular/core';
import { SectionList } from '../section-list/section-list';
import { TemplatePicker } from '../template-picker/template-picker';

@Component({
  selector: 'app-editor',
  imports: [SectionList, TemplatePicker],
  templateUrl: './editor.html',
  styleUrl: './editor.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Editor {}
