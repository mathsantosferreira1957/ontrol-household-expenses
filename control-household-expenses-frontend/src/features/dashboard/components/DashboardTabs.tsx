interface DashboardTabsProps {
  activeTab: "summary" | "people" | "category";
  onChange: (tab: "summary" | "people" | "category") => void;
}

function DashboardTabs({ activeTab, onChange }: DashboardTabsProps) {
  return (
    <div className="dashboard-tabs">
      <button
        type="button"
        className={activeTab === "summary" ? "active" : ""}
        onClick={() => onChange("summary")}
      >
        Resumo
      </button>

      <button
        type="button"
        className={activeTab === "people" ? "active" : ""}
        onClick={() => onChange("people")}
      >
        Por Pessoa
      </button>

      <button
        type="button"
        className={activeTab === "category" ? "active" : ""}
        onClick={() => onChange("category")}
      >
        Por Categoria
      </button>
    </div>
  );
}

export default DashboardTabs;