import { ChevronDown, ChevronRight, User } from "lucide-react";
import "../../styles/app-page-header.css";
import { getUser } from "../../services/storage/authStorage";

interface AppPageHeaderProps {
  title: string;
  currentPage: string;
  userName?: string;
}

function AppPageHeader({ title, currentPage, userName }: AppPageHeaderProps) {
  const user = getUser();

  const displayName = userName ?? user?.nome ?? "Usuário";

  return (
    <header className="app-page-header">
      <div className="app-page-header-left">
        <div className="app-breadcrumb">
          <span>Home</span>
          <ChevronRight size={14} />
          <span className="active">{currentPage}</span>
        </div>

        <h1>{title}</h1>
      </div>

      <div className="app-page-header-right">
        <button className="header-user-button" type="button">
          <User size={18} />
          <span>{displayName}</span>
          <ChevronDown size={16} />
        </button>
      </div>
    </header>
  );
}

export default AppPageHeader;