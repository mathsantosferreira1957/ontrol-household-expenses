import { useQuery } from "@tanstack/react-query";
import { getCategoryById } from "../services/category.service";

export function useCategoryByIdQuery(id?: number, enabled = true) {
  return useQuery({
    queryKey: ["category", "by-id", id],
    queryFn: () => getCategoryById(id as number),
    enabled: enabled && !!id,
  });
}