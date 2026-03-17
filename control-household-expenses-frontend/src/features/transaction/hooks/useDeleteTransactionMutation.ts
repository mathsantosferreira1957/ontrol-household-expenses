import { useMutation, useQueryClient } from "@tanstack/react-query";
import { deleteTransaction } from "../services/transaction.service";

export function useDeleteTransactionMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: deleteTransaction,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["transactions"] });
      queryClient.invalidateQueries({ queryKey: ["transactions", "totals"] });
    },
  });
}