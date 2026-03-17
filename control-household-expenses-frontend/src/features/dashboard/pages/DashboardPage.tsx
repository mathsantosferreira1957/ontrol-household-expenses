import { useState } from "react";
import AppPageHeader from "../../../components/layout/AppPageHeader";
import DashboardTabs from "../components/DashboardTabs";
import DashboardSummary from "../components/DashboardSummary";
import DashboardPeopleTotals from "../components/DashboardPeopleTotals";
import DashboardCategoryTotals from "../components/DashboardCategoryTotals";
import "../styles/dashboard.css";

function DashboardPage() {
  const [activeTab, setActiveTab] = useState<"summary" | "people" | "category">(
    "summary"
  );

  return (
    <div className="dashboard-container">
      <AppPageHeader title="Dashboard" currentPage="Dashboard" />

      <DashboardTabs activeTab={activeTab} onChange={setActiveTab} />

      {activeTab === "summary" && <DashboardSummary />}
      {activeTab === "people" && <DashboardPeopleTotals />}
      {activeTab === "category" && <DashboardCategoryTotals />}
    </div>
  );
}

export default DashboardPage;