import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updateCategory } from "../services/category.service";
import type { UpdateCategoryRequest } from "../types/category.types";

interface UpdateCategoryPayload {
  id: number;
  data: UpdateCategoryRequest;
}

export function useUpdateCategoryMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: UpdateCategoryPayload) =>
      updateCategory(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["categories"] });
    },
  });
}