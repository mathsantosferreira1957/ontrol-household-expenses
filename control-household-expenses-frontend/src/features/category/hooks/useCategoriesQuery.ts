import { useQuery } from "@tanstack/react-query";
import { getCategories } from "../services/category.service";
import type { GetCategoriesParams } from "../types/category.types";

export function useCategoriesQuery(params: GetCategoriesParams) {
  return useQuery({
    queryKey: ["categories", params],
    queryFn: () => getCategories(params),
  });
}