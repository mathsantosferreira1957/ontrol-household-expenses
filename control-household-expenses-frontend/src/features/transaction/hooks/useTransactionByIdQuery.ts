import { useQuery } from "@tanstack/react-query";
import { getTransactionById } from "../services/transaction.service";

export function useTransactionByIdQuery(id?: number, enabled = true) {
  return useQuery({
    queryKey: ["transaction", "by-id", id],
    queryFn: () => getTransactionById(id as number),
    enabled: enabled && !!id,
  });
}