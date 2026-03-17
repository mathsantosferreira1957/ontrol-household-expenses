import { http } from "../../../services/api/http";
import type {
  DashboardCategoryTotalsResponse,
  DashboardPeopleTotalsResponse,
} from "../types/dashboard.type";

export async function getTotalsByPeople(): Promise<DashboardPeopleTotalsResponse> {
  return http<DashboardPeopleTotalsResponse>("/Transaction/totals-by-people", {
    method: "GET",
  });
}

export async function getTotalsByCategory(): Promise<DashboardCategoryTotalsResponse> {
  return http<DashboardCategoryTotalsResponse>("/Transaction/totals-by-category", {
    method: "GET",
  });
}