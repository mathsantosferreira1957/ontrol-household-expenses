export interface DashboardPeopleTotalItem {
  peopleId: number;
  peopleName: string;
  totalExpenses: number;
  totalIncomes: number;
  balance: number;
}

export interface DashboardCategoryTotalItem {
  categoryId: number;
  categoryDescription: string;
  totalExpenses: number;
  totalIncomes: number;
  balance: number;
}

export interface DashboardTotalsSummary {
  totalExpenses: number;
  totalIncomes: number;
  balance: number;
}

export interface DashboardPeopleTotalsResponse {
  items: DashboardPeopleTotalItem[];
  total: DashboardTotalsSummary;
}

export interface DashboardCategoryTotalsResponse {
  items: DashboardCategoryTotalItem[];
  total: DashboardTotalsSummary;
}