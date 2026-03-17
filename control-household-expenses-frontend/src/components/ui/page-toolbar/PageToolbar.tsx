import { Plus } from "lucide-react";
import "./page-toolbar.css";

interface PageToolbarProps {
  addButtonLabel?: string;
  onAdd?: () => void;
}

function PageToolbar({
  addButtonLabel = "Adicionar",
  onAdd,
}: PageToolbarProps) {
  return (
    <div className="page-toolbar">
      <div />
      <button type="button" className="page-toolbar-add-button" onClick={onAdd}>
        <Plus size={18} />
        <span>{addButtonLabel}</span>
      </button>
    </div>
  );
}

export default PageToolbar;