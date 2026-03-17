import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import Modal from "../../../components/ui/modal/Modal";
import { useCategoryByIdQuery } from "../hooks/useCategoryByIdQuery";
import {
  categorySchema,
  type CategoryFormData,
} from "../schema/category.schema";
import "../styles/category-modal.css";

type CategoryFormInput = z.input<typeof categorySchema>;

interface EditCategoryModalProps {
  open: boolean;
  categoryId?: number;
  onClose: () => void;
  onSubmit?: (data: CategoryFormData) => void | Promise<void>;
  loading?: boolean;
}

function EditCategoryModal({
  open,
  categoryId,
  onClose,
  onSubmit,
  loading = false,
}: EditCategoryModalProps) {
  const { data, isLoading } = useCategoryByIdQuery(categoryId, open);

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

  useEffect(() => {
    if (data && open) {
      reset({
        description: data.description,
        purpose: data.purpose,
      });
    }
  }, [data, open, reset]);

  async function submit(values: CategoryFormData) {
    await onSubmit?.(values);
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
      title="Editar Categoria"
      width="560px"
    >
      {isLoading ? (
        <div className="category-modal-loading">Carregando dados...</div>
      ) : (
        <form onSubmit={handleSubmit(submit)} className="category-modal-form">
          <div className="category-modal-grid">
            <div className="category-modal-field">
              <label htmlFor="edit-category-description">Descrição</label>
              <input
                id="edit-category-description"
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
              <label htmlFor="edit-category-purpose">Finalidade</label>
              <select id="edit-category-purpose" {...register("purpose")}>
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
              {loading ? "Salvando..." : "Salvar"}
            </button>
          </div>
        </form>
      )}
    </Modal>
  );
}

export default EditCategoryModal;