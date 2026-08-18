type Primitive = string | number | boolean | bigint | symbol | null | undefined;

export type DeepReadonly<T> =
  T extends Primitive ? T :
  T extends Map<infer K, infer V> ? ReadonlyMap<DeepReadonly<K>, DeepReadonly<V>> :
  T extends Set<infer V> ? ReadonlySet<DeepReadonly<V>> :
  T extends readonly (infer U)[] ? ReadonlyArray<DeepReadonly<U>> :
  T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> } :
  T;

export type PathKeys<T> = {
  [K in keyof T & string]: T[K] extends Primitive
    ? K
    : T[K] extends ReadonlyArray<unknown>
      ? K
      : T[K] extends object
        ? `${K}.${PathKeys<T[K]>}`
        : K
}[keyof T & string];

export type EventMap = Record<string, unknown>;

type EventHandler<T> = (payload: T) => void;

export interface TypedEventEmitter<Events extends EventMap> {
  on<K extends keyof Events & string>(event: K, handler: EventHandler<Events[K]>): void;
  emit<K extends keyof Events & string>(event: K, payload: Events[K]): void;
  off<K extends keyof Events & string>(event: K, handler: EventHandler<Events[K]>): void;
}

export function createTypedEventEmitter<Events extends EventMap>(): TypedEventEmitter<Events> {
  const listeners: Partial<{ [K in keyof Events & string]: Set<EventHandler<Events[K]>> }> = {};

  return {
    on(event, handler) {
      const existing = listeners[event] ?? new Set<EventHandler<Events[typeof event]>>();
      existing.add(handler);
      listeners[event] = existing;
    },
    emit(event, payload) {
      const handlers = listeners[event];
      handlers?.forEach((handler) => {
        handler(payload);
      });
    },
    off(event, handler) {
      listeners[event]?.delete(handler);
    },
  };
}
