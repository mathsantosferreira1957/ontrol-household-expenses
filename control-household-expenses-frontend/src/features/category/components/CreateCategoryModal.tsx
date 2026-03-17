import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import Modal from "../../../components/ui/modal/Modal";
import {
  categorySchema,
  type CategoryFormData,
} from "../schema/category.schema";
import "../styles/category-modal.css";

type CategoryFormInput = z.input<typeof categorySchema>;

interface CreateCategoryModalProps {
  open: boolean;
  onClose: () => void;
  onSubmit?: (data: CategoryFormData) => void | Promise<void>;
  loading?: boolean;
}

function CreateCategoryModal({
  open,
  onClose,
  onSubmit,
  loading = false,
}: CreateCategoryModalProps) {
  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<CategoryFormInput, unknown, CategoryFormData>({
    resolver: zodResolver(categorySchema),
    defaultValues: {
      description: "",
      purpose: "" as unknown as number,
    },
  });

  async function submit(data: CategoryFormData) {
    await onSubmit?.(data);
    reset({
      description: "",
      purpose: "" as unknown as number,
    });
    onClose();
  }

  function handleClose() {
    reset({
      description: "",
      purpose: "" as unknown as number,
    });
    onClose();
  }

  return (
    <Modal
      open={open}
      onClose={handleClose}
      title="Adicionar Categoria"
      width="560px"
    >
      <form onSubmit={handleSubmit(submit)} className="category-modal-form">
        <div className="category-modal-grid">
          <div className="category-modal-field">
            <label htmlFor="category-description">Descrição</label>
            <input
              id="category-description"
              type="text"
              placeholder="Informe a descrição"
              {...register("description")}
            />
            {errors.description && (
              <span className="category-modal-error">
                {errors.description.message}
              </span>
            )}
          </div>

          <div className="category-modal-field">
            <label htmlFor="category-purpose">Finalidade</label>
            <select id="category-purpose" {...register("purpose")}>
              <option value="">Selecione</option>
              <option value="0">Despesa</option>
              <option value="1">Receita</option>
              <option value="2">Ambos</option>
            </select>
            {errors.purpose && (
              <span className="category-modal-error">
                {errors.purpose.message}
              </span>
            )}
          </div>
        </div>

        <div className="category-modal-actions">
          <button
            type="button"
            className="category-modal-button secondary"
            onClick={handleClose}
            disabled={loading}
          >
            Cancelar
          </button>

          <button
            type="submit"
            className="category-modal-button primary"
            disabled={loading}
          >
            {loading ? "Adicionando..." : "Adicionar"}
          </button>
        </div>
      </form>
    </Modal>
  );
}

export default CreateCategoryModal;