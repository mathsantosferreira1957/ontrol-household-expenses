import { useQuery } from "@tanstack/react-query";
import { getTotalsByCategory } from "../services/dashboard.service";

export function useDashboardCategoryTotalsQuery() {
  return useQuery({
    queryKey: ["dashboard", "totals-by-category"],
    queryFn: getTotalsByCategory,
  });
}