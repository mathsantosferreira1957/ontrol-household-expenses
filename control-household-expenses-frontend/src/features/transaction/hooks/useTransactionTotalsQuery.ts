import { useQuery } from "@tanstack/react-query";
import { getTransactionTotals } from "../services/transaction.service";
import type { GetTransactionsParams } from "../types/transaction.types";

export function useTransactionTotalsQuery(params?: Partial<GetTransactionsParams>) {
  return useQuery({
    queryKey: ["transactions", "totals", params],
    queryFn: () =>
      getTransactionTotals({
        pageNumber: params?.pageNumber ?? 1,
        pageSize: params?.pageSize ?? 10,
        id: params?.id,
        description: params?.description,
        minValue: params?.minValue,
        maxValue: params?.maxValue,
        type: params?.type,
        categoryId: params?.categoryId,
        peopleId: params?.peopleId,
      }),
  });
}