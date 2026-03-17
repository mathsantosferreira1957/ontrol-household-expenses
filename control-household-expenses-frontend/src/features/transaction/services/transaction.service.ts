import { http } from "../../../services/api/http";
import type {
  CreateTransactionRequest,
  GetTransactionsParams,
  TransactionByIdResponse,
  TransactionListResponse,
  TransactionTotalsResponse,
  UpdateTransactionRequest,
} from "../types/transaction.types";

export async function getTransactions(
  params: GetTransactionsParams
): Promise<TransactionListResponse> {
  const searchParams = new URLSearchParams();

  searchParams.append("PageNumber", String(params.pageNumber));
  searchParams.append("PageSize", String(params.pageSize));

  if (params.id !== undefined) {
    searchParams.append("Id", String(params.id));
  }

  if (params.description) {
    searchParams.append("Description", params.description);
  }

  if (params.minValue !== undefined) {
    searchParams.append("MinValue", String(params.minValue));
  }

  if (params.maxValue !== undefined) {
    searchParams.append("MaxValue", String(params.maxValue));
  }

  if (params.type !== undefined) {
    searchParams.append("Type", String(params.type));
  }

  if (params.categoryId !== undefined) {
    searchParams.append("CategoryId", String(params.categoryId));
  }

  if (params.peopleId !== undefined) {
    searchParams.append("PeopleId", String(params.peopleId));
  }

  return http<TransactionListResponse>(
    `/Transaction?${searchParams.toString()}`,
    {
      method: "GET",
    }
  );
}

export async function getTransactionById(
  id: number
): Promise<TransactionByIdResponse> {
  return http<TransactionByIdResponse>(`/Transaction/${id}`, {
    method: "GET",
  });
}

export async function getTransactionTotals(
  params: GetTransactionsParams
): Promise<TransactionTotalsResponse> {
  const searchParams = new URLSearchParams();

  searchParams.append("PageNumber", String(params.pageNumber));
  searchParams.append("PageSize", String(params.pageSize));

  if (params.id !== undefined) {
    searchParams.append("Id", String(params.id));
  }

  if (params.description) {
    searchParams.append("Description", params.description);
  }

  if (params.minValue !== undefined) {
    searchParams.append("MinValue", String(params.minValue));
  }

  if (params.maxValue !== undefined) {
    searchParams.append("MaxValue", String(params.maxValue));
  }

  if (params.type !== undefined) {
    searchParams.append("Type", String(params.type));
  }

  if (params.categoryId !== undefined) {
    searchParams.append("CategoryId", String(params.categoryId));
  }

  if (params.peopleId !== undefined) {
    searchParams.append("PeopleId", String(params.peopleId));
  }

  return http<TransactionTotalsResponse>(
    `/Transaction/totals?${searchParams.toString()}`,
    {
      method: "GET",
    }
  );
}

export async function createTransaction(
  data: CreateTransactionRequest
): Promise<void> {
  await http<void>("/Transaction", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export async function updateTransaction(
  id: number,
  data: UpdateTransactionRequest
): Promise<void> {
  await http<void>(`/Transaction/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export async function deleteTransaction(id: number): Promise<void> {
  await http<void>(`/Transaction/${id}`, {
    method: "DELETE",
  });
}