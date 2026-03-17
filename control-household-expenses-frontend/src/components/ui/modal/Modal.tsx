import type { ReactNode } from "react";
import { X } from "lucide-react";
import "./modal.css";

interface ModalProps {
  open: boolean;
  title?: string;
  children: ReactNode;
  onClose: () => void;
  width?: string;
}

function Modal({ open, title, children, onClose, width = "520px" }: ModalProps) {
  if (!open) return null;

  return (
    <div className="app-modal-overlay" onClick={onClose}>
      <div
        className="app-modal"
        style={{ maxWidth: width }}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="app-modal-header">
          {title ? <h2>{title}</h2> : <div />}
          <button type="button" className="app-modal-close" onClick={onClose}>
            <X size={20} />
          </button>
        </div>

        <div className="app-modal-body">{children}</div>
      </div>
    </div>
  );
}

export default Modal;