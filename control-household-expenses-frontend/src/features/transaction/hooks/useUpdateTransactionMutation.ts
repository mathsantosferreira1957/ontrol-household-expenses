import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updateTransaction } from "../services/transaction.service";
import type { UpdateTransactionRequest } from "../types/transaction.types";

interface UpdateTransactionPayload {
  id: number;
  data: UpdateTransactionRequest;
}

export function useUpdateTransactionMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: UpdateTransactionPayload) =>
      updateTransaction(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["transactions"] });
      queryClient.invalidateQueries({ queryKey: ["transactions", "totals"] });
    },
  });
}