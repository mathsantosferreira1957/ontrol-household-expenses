import { useQuery } from "@tanstack/react-query";
import { getTransactions } from "../services/transaction.service";
import type { GetTransactionsParams } from "../types/transaction.types";

export function useTransactionsQuery(params: GetTransactionsParams) {
  return useQuery({
    queryKey: ["transactions", params],
    queryFn: () => getTransactions(params),
  });
}