import { DollarSign, TrendingDown, Wallet } from "lucide-react";
import { useTransactionTotalsQuery } from "../../transaction/hooks/useTransactionTotalsQuery";
import { useTransactionsQuery } from "../../transaction/hooks/useTransactionsQuery";

function formatCurrency(value: number) {
  return new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value);
}

function DashboardSummary() {
  const totalsQuery = useTransactionTotalsQuery({
    pageNumber: 1,
    pageSize: 10,
  });

  const latestTransactionsQuery = useTransactionsQuery({
    pageNumber: 1,
    pageSize: 5,
  });

  return (
    <>
      <section className="dashboard-cards">
        <div className="dashboard-card">
          <h3>Receitas</h3>
          <strong>
            {totalsQuery.isLoading
              ? "Carregando..."
              : formatCurrency(totalsQuery.data?.totalIncomes ?? 0)}
          </strong>

          <div className="card-icon receitas">
            <DollarSign size={18} />
          </div>
        </div>

        <div className="dashboard-card">
          <h3>Despesas</h3>
          <strong>
            {totalsQuery.isLoading
              ? "Carregando..."
              : formatCurrency(totalsQuery.data?.totalExpenses ?? 0)}
          </strong>

          <div className="card-icon despesas">
            <TrendingDown size={18} />
          </div>
        </div>

        <div className="dashboard-card">
          <h3>Saldo Atual</h3>
          <strong>
            {totalsQuery.isLoading
              ? "Carregando..."
              : formatCurrency(totalsQuery.data?.balance ?? 0)}
          </strong>

          <div className="card-icon saldo">
            <Wallet size={18} />
          </div>
        </div>
      </section>

      <section className="dashboard-section">
        <h2>Últimas transações</h2>

        {latestTransactionsQuery.isLoading ? (
          <p>Carregando transações...</p>
        ) : latestTransactionsQuery.isError ? (
          <p>Não foi possível carregar as transações.</p>
        ) : latestTransactionsQuery.data?.items?.length ? (
          <div className="dashboard-transactions-list">
            {latestTransactionsQuery.data.items.map((transaction) => (
              <div className="dashboard-transaction-item" key={transaction.id}>
                <div className="dashboard-transaction-main">
                  <span className="dashboard-transaction-description">
                    {transaction.description}
                  </span>

                  <span
                    className={`dashboard-transaction-type ${
                      transaction.type === 0 ? "expense" : "income"
                    }`}
                  >
                    {transaction.typeDescription}
                  </span>
                </div>

                <div className="dashboard-transaction-meta">
                  <span>{transaction.categoryDescription}</span>
                  <span>{transaction.peopleName}</span>
                  <strong>{formatCurrency(transaction.value)}</strong>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <p>Nenhuma transação encontrada.</p>
        )}
      </section>
    </>
  );
}

export default DashboardSummary;