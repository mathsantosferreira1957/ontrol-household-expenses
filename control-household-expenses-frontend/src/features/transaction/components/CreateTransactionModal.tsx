import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import Modal from "../../../components/ui/modal/Modal";
import { useCategoriesQuery } from "../../category/hooks/useCategoriesQuery";
import { usePeopleQuery } from "../../people/hooks/usePeopleQuery";
import {
  transactionSchema,
  type TransactionFormData,
} from "../schema/transaction.schema";
import "../styles/transaction-modal.css";

type TransactionFormInput = z.input<typeof transactionSchema>;

interface CreateTransactionModalProps {
  open: boolean;
  onClose: () => void;
  onSubmit?: (data: TransactionFormData) => void | Promise<void>;
  loading?: boolean;
}

function CreateTransactionModal({
  open,
  onClose,
  onSubmit,
  loading = false,
}: CreateTransactionModalProps) {
  const peopleQuery = usePeopleQuery({
    pageNumber: 1,
    pageSize: 1000,
  });

  const categoriesQuery = useCategoriesQuery({
    pageNumber: 1,
    pageSize: 1000,
  });

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<TransactionFormInput, unknown, TransactionFormData>({
    resolver: zodResolver(transactionSchema),
    defaultValues: {
      description: "",
      value: "" as unknown as number,
      type: "" as unknown as number,
      categoryId: "" as unknown as number,
      peopleId: "" as unknown as number,
    },
  });

  async function submit(data: TransactionFormData) {
    await onSubmit?.(data);

    reset({
      description: "",
      value: "" as unknown as number,
      type: "" as unknown as number,
      categoryId: "" as unknown as number,
      peopleId: "" as unknown as number,
    });

    onClose();
  }

  function handleClose() {
    reset({
      description: "",
      value: "" as unknown as number,
      type: "" as unknown as number,
      categoryId: "" as unknown as number,
      peopleId: "" as unknown as number,
    });

    onClose();
  }

  return (
    <Modal
      open={open}
      onClose={handleClose}
      title="Adicionar Transação"
      width="700px"
    >
      <form onSubmit={handleSubmit(submit)} className="transaction-modal-form">
        <div className="transaction-modal-grid two-columns">
          <div className="transaction-modal-field">
            <label htmlFor="transaction-description">Descrição</label>
            <input
              id="transaction-description"
              type="text"
              placeholder="Informe a descrição"
              {...register("description")}
            />
            {errors.description && (
              <span className="transaction-modal-error">
                {errors.description.message}
              </span>
            )}
          </div>

          <div className="transaction-modal-field">
            <label htmlFor="transaction-value">Valor</label>
            <input
              id="transaction-value"
              type="number"
              step="0.01"
              placeholder="Informe o valor"
              {...register("value")}
            />
            {errors.value && (
              <span className="transaction-modal-error">
                {errors.value.message}
              </span>
            )}
          </div>
        </div>

        <div className="transaction-modal-grid two-columns">
          <div className="transaction-modal-field">
            <label htmlFor="transaction-type">Tipo</label>
            <select id="transaction-type" {...register("type")}>
              <option value="">Selecione</option>
              <option value="0">Despesa</option>
              <option value="1">Receita</option>
            </select>
            {errors.type && (
              <span className="transaction-modal-error">
                {errors.type.message}
              </span>
            )}
          </div>

          <div className="transaction-modal-field">
            <label htmlFor="transaction-people">Pessoa</label>
            <select id="transaction-people" {...register("peopleId")}>
              <option value="">Selecione</option>
              {peopleQuery.data?.items?.map((person) => (
                <option key={person.id} value={person.id}>
                  {person.name}
                </option>
              ))}
            </select>
            {errors.peopleId && (
              <span className="transaction-modal-error">
                {errors.peopleId.message}
              </span>
            )}
          </div>
        </div>

        <div className="transaction-modal-grid">
          <div className="transaction-modal-field">
            <label htmlFor="transaction-category">Categoria</label>
            <select id="transaction-category" {...register("categoryId")}>
              <option value="">Selecione</option>
              {categoriesQuery.data?.items?.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.description}
                </option>
              ))}
            </select>
            {errors.categoryId && (
              <span className="transaction-modal-error">
                {errors.categoryId.message}
              </span>
            )}
          </div>
        </div>

        <div className="transaction-modal-actions">
          <button
            type="button"
            className="transaction-modal-button secondary"
            onClick={handleClose}
            disabled={loading}
          >
            Cancelar
          </button>

          <button
            type="submit"
            className="transaction-modal-button primary"
            disabled={loading}
          >
            {loading ? "Adicionando..." : "Adicionar"}
          </button>
        </div>
      </form>
    </Modal>
  );
}

export default CreateTransactionModal;