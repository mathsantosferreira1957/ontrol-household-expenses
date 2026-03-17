import DataGrid from "../../../components/ui/data-grid/DataGrid";
import type { DataGridColumn } from "../../../components/ui/data-grid/data-grid.types";
import { useDashboardCategoryTotalsQuery } from "../hooks/useDashboardCategoryTotalsQuery";
import type { DashboardCategoryTotalItem } from "../types/dashboard.type";

function formatCurrency(value: number) {
  return new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value);
}

function DashboardCategoryTotals() {
  const { data, isLoading, isError } = useDashboardCategoryTotalsQuery();

  const columns: DataGridColumn<DashboardCategoryTotalItem>[] = [
    {
      key: "categoryId",
      header: "Código",
      width: "120px",
    },
    {
      key: "categoryDescription",
      header: "Categoria",
    },
    {
      key: "totalIncomes",
      header: "Receitas",
      align: "right",
      width: "180px",
      render: (row) => formatCurrency(row.totalIncomes),
    },
    {
      key: "totalExpenses",
      header: "Despesas",
      align: "right",
      width: "180px",
      render: (row) => formatCurrency(row.totalExpenses),
    },
    {
      key: "balance",
      header: "Saldo",
      align: "right",
      width: "180px",
      render: (row) => formatCurrency(row.balance),
    },
  ];

  if (isError) {
    return (
      <section className="dashboard-section">
        <h2>Totais por Categoria</h2>
        <p>Não foi possível carregar os totais por categoria.</p>
      </section>
    );
  }

  return (
    <section className="dashboard-section">
      <h2>Totais por Categoria</h2>

      <DataGrid
        columns={columns}
        data={data?.items ?? []}
        loading={isLoading}
        rowKey="categoryId"
        emptyMessage="Nenhum total por categoria encontrado."
      />

      <div className="dashboard-total-summary">
        <div className="dashboard-total-summary-item">
          <span>Total Receitas</span>
          <strong>{formatCurrency(data?.total.totalIncomes ?? 0)}</strong>
        </div>

        <div className="dashboard-total-summary-item">
          <span>Total Despesas</span>
          <strong>{formatCurrency(data?.total.totalExpenses ?? 0)}</strong>
        </div>

        <div className="dashboard-total-summary-item">
          <span>Saldo Líquido</span>
          <strong>{formatCurrency(data?.total.balance ?? 0)}</strong>
        </div>
      </div>
    </section>
  );
}

export default DashboardCategoryTotals;