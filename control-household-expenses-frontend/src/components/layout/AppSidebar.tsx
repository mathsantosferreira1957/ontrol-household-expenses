import { NavLink, useNavigate } from "react-router-dom";
import {
  LayoutDashboard,
  ArrowLeftRight,
  Tags,
  Users,
  LogOut,
} from "lucide-react";
import { removeToken } from "../../services/storage/authStorage";
import "../../styles/app-sidebar.css";

function AppSidebar() {
  const navigate = useNavigate();

  function handleLogout() {
    removeToken();
    navigate("/", { replace: true });
  }

  return (
    <aside className="app-sidebar">
      <div className="app-sidebar-top">
        <div className="app-sidebar-logo">CHE</div>

        <nav className="app-sidebar-nav">
          <NavLink
            to="/dashboard"
            className={({ isActive }) =>
              isActive ? "sidebar-item active" : "sidebar-item"
            }
          >
            <LayoutDashboard size={20} />
            <span className="sidebar-tooltip">Dashboard</span>
          </NavLink>

          <NavLink
            to="/transactions"
            className={({ isActive }) =>
              isActive ? "sidebar-item active" : "sidebar-item"
            }
          >
            <ArrowLeftRight size={20} />
            <span className="sidebar-tooltip">Transações</span>
          </NavLink>

          <NavLink
            to="/categories"
            className={({ isActive }) =>
              isActive ? "sidebar-item active" : "sidebar-item"
            }
          >
            <Tags size={20} />
            <span className="sidebar-tooltip">Categorias</span>
          </NavLink>

          <NavLink
            to="/people"
            className={({ isActive }) =>
              isActive ? "sidebar-item active" : "sidebar-item"
            }
          >
            <Users size={20} />
            <span className="sidebar-tooltip">Pessoas</span>
          </NavLink>
        </nav>
      </div>

      <button className="sidebar-logout" onClick={handleLogout}>
        <LogOut size={20} />
        <span className="sidebar-tooltip">Sair</span>
      </button>
    </aside>
  );
}

export default AppSidebar;