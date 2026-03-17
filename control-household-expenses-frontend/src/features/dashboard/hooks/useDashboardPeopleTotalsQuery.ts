import { useQuery } from "@tanstack/react-query";
import { getTotalsByPeople } from "../services/dashboard.service";

export function useDashboardPeopleTotalsQuery() {
  return useQuery({
    queryKey: ["dashboard", "totals-by-people"],
    queryFn: getTotalsByPeople,
  });
}