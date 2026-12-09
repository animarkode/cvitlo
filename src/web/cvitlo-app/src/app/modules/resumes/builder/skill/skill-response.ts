import { Orderly } from '../../orderly';

export interface Skill extends Orderly {
  name: string;
  category: string | null;
  level: string;
}
