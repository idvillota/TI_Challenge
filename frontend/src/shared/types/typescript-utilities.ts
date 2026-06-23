type Primitive = string | number | boolean | bigint | symbol | null | undefined;

export type DeepReadonly<T> =
  T extends Primitive ? T :
  T extends Map<infer K, infer V> ? ReadonlyMap<DeepReadonly<K>, DeepReadonly<V>> :
  T extends Set<infer V> ? ReadonlySet<DeepReadonly<V>> :
  T extends readonly (infer U)[] ? ReadonlyArray<DeepReadonly<U>> :
  T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> } :
  T;


type IsTuple<T> = T extends readonly unknown[]
  ? number extends T['length']
    ? false
    : true
  : false;

type PathKeysImpl<T, Prefix extends string = ''> =
  T extends Primitive ? never :
  IsTuple<T> extends true ? Prefix :
  T extends readonly (infer U)[] ? PathKeysImpl<U, Prefix> :
  {
    [K in keyof T & string]:
      T[K] extends Primitive
        ? `${Prefix}${K}`
        : `${Prefix}${K}` | PathKeysImpl<T[K], `${Prefix}${K}.`>
  }[keyof T & string];

export type PathKeys<T> = PathKeysImpl<T>;

export type EventMap = Record<string, unknown>;

type EventHandler<T> = (payload: T) => void;

export interface TypedEventEmitter<Events extends EventMap> {
  on<K extends keyof Events & string>(event: K, handler: EventHandler<Events[K]>): void;
  emit<K extends keyof Events & string>(event: K, payload: Events[K]): void;
  off<K extends keyof Events & string>(event: K, handler: EventHandler<Events[K]>): void;
}

export function createTypedEventEmitter<Events extends EventMap>(): TypedEventEmitter<Events> {
  const listeners = new Map<keyof Events & string, Set<EventHandler<Events[keyof Events & string]>>>();

  return {
    on(event, handler) {
      const handlers = listeners.get(event) ?? new Set();
      handlers.add(handler as EventHandler<Events[keyof Events & string]>);
      listeners.set(event, handlers);
    },
    emit(event, payload) {
      const handlers = listeners.get(event);
      handlers?.forEach((handler) => handler(payload as Events[keyof Events & string]));
    },
    off(event, handler) {
      listeners.get(event)?.delete(handler as EventHandler<Events[keyof Events & string]>);
    },
  };
}
