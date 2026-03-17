import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createTransaction } from "../services/transaction.service";

export function useCreateTransactionMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: createTransaction,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["transactions"] });
      queryClient.invalidateQueries({ queryKey: ["transactions", "totals"] });
    },
  });
}