import { describe, expect, it } from 'vitest';
import type { DeepReadonly } from '@/shared/types/typescript-utilities';

type Sample = {
  name: string;
  tags: string[];
  meta: { active: boolean };
};

describe('DeepReadonly', () => {
  it('matches readonly nested structures at type level', () => {
    type ReadonlySample = DeepReadonly<Sample>;

    const value: ReadonlySample = {
      name: 'roof',
      tags: ['a'],
      meta: { active: true },
    };

    expect(value.name).toBe('roof');
  });
});
