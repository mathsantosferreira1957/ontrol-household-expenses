import { Trash2 } from "lucide-react";
import Modal from "../../../components/ui/modal/Modal";
import "../styles/people-modal.css";

interface DeletePeopleModalProps {
  open: boolean;
  personName?: string;
  onClose: () => void;
  onConfirm?: () => void | Promise<void>;
  loading?: boolean;
}

function DeletePeopleModal({
  open,
  personName,
  onClose,
  onConfirm,
  loading = false,
}: DeletePeopleModalProps) {
  async function handleConfirm() {
    await onConfirm?.();
    onClose();
  }

  return (
    <Modal open={open} onClose={onClose} width="420px">
      <div className="delete-people-modal">
        <div className="delete-people-icon">
          <Trash2 size={28} />
        </div>

        <p className="delete-people-title">Deseja excluir o item selecionado?</p>

        {personName ? (
          <p className="delete-people-subtitle">{personName}</p>
        ) : null}

        <div className="people-modal-actions">
          <button
            type="button"
            className="people-modal-button secondary"
            onClick={onClose}
            disabled={loading}
          >
            Cancelar
          </button>

          <button
            type="button"
            className="people-modal-button danger"
            onClick={handleConfirm}
            disabled={loading}
          >
            {loading ? "Excluindo..." : "Excluir"}
          </button>
        </div>
      </div>
    </Modal>
  );
}

export default DeletePeopleModal;