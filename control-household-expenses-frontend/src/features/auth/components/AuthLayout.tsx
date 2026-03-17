import type { ReactNode } from "react";
import "../styles/auth.css";

interface AuthLayoutProps {
  children: ReactNode;
}

function AuthLayout({ children }: AuthLayoutProps) {
  return (
    <div className="auth-container">
      <div className="auth-left">
        <div className="auth-brand">
          <div className="auth-brand-logo">CHE</div>
          <span className="auth-brand-name">Control Household Expenses</span>
        </div>

        <div className="auth-left-content">
          <span className="auth-badge">Gestão financeira inteligente</span>

          <h1 className="auth-left-title">
            Organize suas finanças
            <br />
            com mais clareza
          </h1>

          <p className="auth-left-description">
            Centralize receitas, despesas e saldo em um único sistema.
            Acompanhe movimentações, cadastros e indicadores com uma experiência
            simples, moderna e eficiente.
          </p>

          <div className="auth-feature-list">
            <div className="auth-feature-card">
              <strong>Controle</strong>
              <span>Visualize receitas, despesas e saldo em tempo real.</span>
            </div>

            <div className="auth-feature-card">
              <strong>Organização</strong>
              <span>Gerencie pessoas, categorias e transações com facilidade.</span>
            </div>

            <div className="auth-feature-card">
              <strong>Visão rápida</strong>
              <span>Acesse resumos e indicadores importantes no dashboard.</span>
            </div>
          </div>
        </div>
      </div>

      <div className="auth-right">
        <div className="auth-content">{children}</div>
      </div>
    </div>
  );
}

export default AuthLayout;