import { DollarSign, TrendingDown, Wallet } from "lucide-react";
import "../styles/transaction.css";

interface TransactionSummaryCardsProps {
  totalIncome?: number;
  totalExpense?: number;
  balance?: number;
}

function formatCurrency(value: number) {
  return new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value);
}

function TransactionSummaryCards({
  totalIncome = 0,
  totalExpense = 0,
  balance = 0,
}: TransactionSummaryCardsProps) {
  return (
    <section className="transaction-summary-cards">
      <div className="transaction-summary-card">
        <h3>Receitas</h3>
        <strong>{formatCurrency(totalIncome)}</strong>
        <div className="card-icon receitas">
          <DollarSign size={18} />
        </div>
      </div>

      <div className="transaction-summary-card">
        <h3>Despesas</h3>
        <strong>{formatCurrency(totalExpense)}</strong>
        <div className="card-icon despesas">
          <TrendingDown size={18} />
        </div>
      </div>

      <div className="transaction-summary-card">
        <h3>Saldo</h3>
        <strong>{formatCurrency(balance)}</strong>
        <div className="card-icon saldo">
          <Wallet size={18} />
        </div>
      </div>
    </section>
  );
}

export default TransactionSummaryCards;