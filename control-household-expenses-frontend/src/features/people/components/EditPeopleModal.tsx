import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import Modal from "../../../components/ui/modal/Modal";
import { peopleSchema, type PeopleFormData } from "../schema/people.schema"
import { usePeopleByIdQuery } from "../hooks/usePeopleByIdQuery";
import { useEffect } from "react";
import "../styles/people-modal.css";

interface EditPeopleModalProps {
  open: boolean;
  personId?: number;
  onClose: () => void;
  onSubmit?: (data: { name: string; age: number; status: number }) => void | Promise<void>;
  loading?: boolean;
}

function EditPeopleModal({
  open,
  personId,
  onClose,
  onSubmit,
  loading = false,
}: EditPeopleModalProps) {
  const { data } = usePeopleByIdQuery(personId, open);

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<PeopleFormData>({
    resolver: zodResolver(peopleSchema),
  });

  useEffect(() => {
    if (data && open) {
      reset({
        name: data.name,
        age: data.age,
      });
    }
  }, [data, open, reset]);

  async function submit(values: PeopleFormData) {
    await onSubmit?.({
      ...values,
      status: data?.status ?? 1,
    });

    onClose();
  }

  return (
    <Modal open={open} onClose={onClose} title="Editar Pessoa">
      <form onSubmit={handleSubmit(submit)} className="people-modal-form">
        <div className="people-modal-grid two-columns">
          <div className="people-modal-field">
            <label>Nome</label>
            <input {...register("name")} />
            {errors.name && (
              <span className="people-modal-error">{errors.name.message}</span>
            )}
          </div>

          <div className="people-modal-field">
            <label>Idade</label>
            <input type="number" {...register("age", { valueAsNumber: true })} />
            {errors.age && (
              <span className="people-modal-error">{errors.age.message}</span>
            )}
          </div>
        </div>

        <div className="people-modal-actions">
          <button type="button" onClick={onClose} className="people-modal-button secondary">
            Cancelar
          </button>

          <button type="submit" className="people-modal-button primary" disabled={loading}>
            {loading ? "Salvando..." : "Salvar"}
          </button>
        </div>
      </form>
    </Modal>
  );
}

export default EditPeopleModal;