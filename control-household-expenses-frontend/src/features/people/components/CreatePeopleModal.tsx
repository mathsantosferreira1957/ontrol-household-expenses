import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import Modal from "../../../components/ui/modal/Modal";
import { peopleSchema, type PeopleFormData } from "../schema/people.schema"
import "../styles/people-modal.css";

interface CreatePeopleModalProps {
  open: boolean;
  onClose: () => void;
  onSubmit?: (data: { name: string; age: number }) => void | Promise<void>;
  loading?: boolean;
}

function CreatePeopleModal({
  open,
  onClose,
  onSubmit,
  loading = false,
}: CreatePeopleModalProps) {
  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<PeopleFormData>({
    resolver: zodResolver(peopleSchema),
  });

  async function submit(data: PeopleFormData) {
    await onSubmit?.(data);
    reset();
    onClose();
  }

  function handleClose() {
    reset();
    onClose();
  }

  return (
    <Modal open={open} onClose={handleClose} title="Adicionar Pessoa" width="560px">
      <form onSubmit={handleSubmit(submit)} className="people-modal-form">
        <div className="people-modal-grid two-columns">
          <div className="people-modal-field">
            <label>Nome</label>
            <input
              type="text"
              placeholder="Informe o nome"
              {...register("name")}
            />
            {errors.name && (
              <span className="people-modal-error">
                {errors.name.message}
              </span>
            )}
          </div>

          <div className="people-modal-field">
            <label>Idade</label>
            <input
              type="number"
              placeholder="Informe a idade"
              {...register("age", { valueAsNumber: true })}
            />
            {errors.age && (
              <span className="people-modal-error">
                {errors.age.message}
              </span>
            )}
          </div>
        </div>

        <div className="people-modal-actions">
          <button
            type="button"
            className="people-modal-button secondary"
            onClick={handleClose}
          >
            Cancelar
          </button>

          <button
            type="submit"
            className="people-modal-button primary"
            disabled={loading}
          >
            {loading ? "Adicionando..." : "Adicionar"}
          </button>
        </div>
      </form>
    </Modal>
  );
}

export default CreatePeopleModal;