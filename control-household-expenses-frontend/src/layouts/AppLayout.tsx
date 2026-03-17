import { Outlet } from "react-router-dom";
import AppSidebar from "../components/layout/AppSidebar";
import "../styles/app-layout.css";

function AppLayout() {
  return (
    <div className="app-layout">
      <AppSidebar />

      <main className="app-layout-content">
        <Outlet />
      </main>
    </div>
  );
}

export default AppLayout;