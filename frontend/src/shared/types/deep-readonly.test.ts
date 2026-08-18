import { describe, expectTypeOf, it } from 'vitest';
import type { DeepReadonly, PathKeys } from '@/shared/types/typescript-utilities';

type Sample = {
  name: string;
  tags: string[];
  meta: { active: boolean };
};

describe('DeepReadonly', () => {
  it('recursively freezes objects, arrays, maps, and sets', () => {
    expectTypeOf<DeepReadonly<Sample>>().toEqualTypeOf<{
      readonly name: string;
      readonly tags: ReadonlyArray<string>;
      readonly meta: { readonly active: boolean };
    }>();

    expectTypeOf<DeepReadonly<Map<string, { n: number }>>>().toEqualTypeOf<
      ReadonlyMap<string, { readonly n: number }>
    >();

    expectTypeOf<DeepReadonly<Set<{ n: number }>>>().toEqualTypeOf<ReadonlySet<{ readonly n: number }>>();
  });
});

describe('PathKeys', () => {
  it('emits only leaf dot paths', () => {
    expectTypeOf<PathKeys<{ a: { b: string; c: { d: number } } }>>().toEqualTypeOf<'a.b' | 'a.c.d'>();
  });
});
