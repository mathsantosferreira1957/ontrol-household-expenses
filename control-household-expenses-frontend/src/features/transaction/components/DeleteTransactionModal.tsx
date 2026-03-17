import { Trash2 } from "lucide-react";
import Modal from "../../../components/ui/modal/Modal";
import "../styles/transaction-modal.css";

interface DeleteTransactionModalProps {
  open: boolean;
  transactionDescription?: string;
  onClose: () => void;
  onConfirm?: () => void | Promise<void>;
  loading?: boolean;
}

function DeleteTransactionModal({
  open,
  transactionDescription,
  onClose,
  onConfirm,
  loading = false,
}: DeleteTransactionModalProps) {
  async function handleConfirm() {
    await onConfirm?.();
    onClose();
  }

  return (
    <Modal open={open} onClose={onClose} width="420px">
      <div className="delete-transaction-modal">
        <div className="delete-transaction-icon">
          <Trash2 size={28} />
        </div>

        <p className="delete-transaction-title">
          Deseja excluir a transação selecionada?
        </p>

        {transactionDescription ? (
          <p className="delete-transaction-subtitle">{transactionDescription}</p>
        ) : null}

        <div className="transaction-modal-actions">
          <button
            type="button"
            className="transaction-modal-button secondary"
            onClick={onClose}
            disabled={loading}
          >
            Cancelar
          </button>

          <button
            type="button"
            className="transaction-modal-button danger"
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

export default DeleteTransactionModal;