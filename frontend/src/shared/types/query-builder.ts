type WhereOperator = 'eq' | 'neq' | 'gt' | 'lt';

type QueryShape<TSelected extends string> = {
  selected: TSelected[];
  wheres: string[];
  orders: string[];
  params: unknown[];
  limitValue?: number;
};

export class QueryBuilder<
  T,
  TSelected extends keyof T & string = keyof T & string,
> {
  private readonly shape: QueryShape<TSelected>;

  constructor(shape?: QueryShape<TSelected>) {
    this.shape = shape ?? { selected: [] as TSelected[], wheres: [], orders: [], params: [] };
  }

  select<K extends keyof T & string>(...fields: K[]): QueryBuilder<T, K> {
    return new QueryBuilder<T, K>({
      selected: fields,
      wheres: [],
      orders: [],
      params: [],
      limitValue: this.shape.limitValue,
    });
  }

  where<K extends TSelected>(
    field: K,
    operator: WhereOperator,
    value: T[K] extends Date ? Date : T[K],
  ): QueryBuilder<T, TSelected> {
    return new QueryBuilder<T, TSelected>({
      ...this.shape,
      wheres: [...this.shape.wheres, `${field} ${operator} ?`],
      params: [...this.shape.params, value],
    });
  }

  orderBy<K extends TSelected>(field: K, direction: 'asc' | 'desc'): QueryBuilder<T, TSelected> {
    return new QueryBuilder<T, TSelected>({
      ...this.shape,
      orders: [...this.shape.orders, `${field} ${direction.toUpperCase()}`],
    });
  }

  limit(count: number): QueryBuilder<T, TSelected> {
    return new QueryBuilder<T, TSelected>({
      ...this.shape,
      limitValue: count,
    });
  }

  build(): {
    query: `SELECT ${string}`;
    params: unknown[];
  } {
    const fields = this.shape.selected.length > 0 ? this.shape.selected.join(', ') : '*';
    const whereClause = this.shape.wheres.length > 0 ? ` WHERE ${this.shape.wheres.join(' AND ')}` : '';
    const orderClause = this.shape.orders.length > 0 ? ` ORDER BY ${this.shape.orders.join(', ')}` : '';
    const limitClause = this.shape.limitValue ? ` LIMIT ${this.shape.limitValue}` : '';
    const sql: `SELECT ${string}` = `SELECT ${fields} FROM jobs${whereClause}${orderClause}${limitClause}`;

    return { query: sql, params: this.shape.params };
  }
}
