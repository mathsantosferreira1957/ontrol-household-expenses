export interface TransactionItem {
  id: number;
  description: string;
  value: number;
  type: number;
  typeDescription: string;
  categoryId: number;
  categoryDescription: string;
  peopleId: number;
  peopleName: string;
}

export interface TransactionListResponse {
  items: TransactionItem[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalRecords: number;
}

export interface GetTransactionsParams {
  pageNumber: number;
  pageSize: number;
  id?: number;
  description?: string;
  minValue?: number;
  maxValue?: number;
  type?: number;
  categoryId?: number;
  peopleId?: number;
}

export interface CreateTransactionRequest {
  description: string;
  value: number;
  type: number;
  categoryId: number;
  peopleId: number;
}

export interface UpdateTransactionRequest {
  description: string;
  value: number;
  type: number;
  categoryId: number;
  peopleId: number;
}

export interface TransactionByIdResponse {
  id: number;
  description: string;
  value: number;
  type: number;
  typeDescription: string;
  categoryId: number;
  peopleId: number;
}

export interface TransactionTotalsResponse {
  totalExpenses: number;
  totalIncomes: number;
  balance: number;
}