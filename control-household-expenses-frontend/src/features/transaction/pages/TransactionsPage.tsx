import { useState } from "react";
import { Pencil, Trash2 } from "lucide-react";
import toast from "react-hot-toast";
import AppPageHeader from "../../../components/layout/AppPageHeader";
import DataGrid from "../../../components/ui/data-grid/DataGrid";
import type { DataGridColumn } from "../../../components/ui/data-grid/data-grid.types";
import FilterPanel from "../../../components/ui/filter-panel/FilterPanel";
import type { FilterField } from "../../../components/ui/filter-panel/filter-panel.types";
import PageToolbar from "../../../components/ui/page-toolbar/PageToolbar";
import CreateTransactionModal from "../components/CreateTransactionModal";
import DeleteTransactionModal from "../components/DeleteTransactionModal";
import EditTransactionModal from "../components/EditTransactionModal";
import TransactionSummaryCards from "../components/TransactionSummaryCards";
import { useCreateTransactionMutation } from "../hooks/useCreateTransactionMutation";
import { useDeleteTransactionMutation } from "../hooks/useDeleteTransactionMutation";
import { useTransactionsQuery } from "../hooks/useTransactionsQuery";
import { useTransactionTotalsQuery } from "../hooks/useTransactionTotalsQuery";
import { useUpdateTransactionMutation } from "../hooks/useUpdateTransactionMutation";
import type { TransactionItem } from "../types/transaction.types";
import "../styles/transaction.css";

function TransactionsPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);

  const [filters, setFilters] = useState({
    id: "",
    description: "",
    minValue: "",
    maxValue: "",
    type: "",
    categoryId: "",
    peopleId: "",
  });

  const [appliedFilters, setAppliedFilters] = useState({
    id: undefined as number | undefined,
    description: undefined as string | undefined,
    minValue: undefined as number | undefined,
    maxValue: undefined as number | undefined,
    type: undefined as number | undefined,
    categoryId: undefined as number | undefined,
    peopleId: undefined as number | undefined,
  });

  const [createModalOpen, setCreateModalOpen] = useState(false);
  const [editModalOpen, setEditModalOpen] = useState(false);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [selectedTransaction, setSelectedTransaction] =
    useState<TransactionItem | null>(null);

  const { data, isLoading, isError } = useTransactionsQuery({
    pageNumber,
    pageSize,
    id: appliedFilters.id,
    description: appliedFilters.description,
    minValue: appliedFilters.minValue,
    maxValue: appliedFilters.maxValue,
    type: appliedFilters.type,
    categoryId: appliedFilters.categoryId,
    peopleId: appliedFilters.peopleId,
  });

  const totalsQuery = useTransactionTotalsQuery({
    pageNumber,
    pageSize,
    id: appliedFilters.id,
    description: appliedFilters.description,
    minValue: appliedFilters.minValue,
    maxValue: appliedFilters.maxValue,
    type: appliedFilters.type,
    categoryId: appliedFilters.categoryId,
    peopleId: appliedFilters.peopleId,
  });

  const createTransactionMutation = useCreateTransactionMutation();
  const updateTransactionMutation = useUpdateTransactionMutation();
  const deleteTransactionMutation = useDeleteTransactionMutation();

  const filterFields: FilterField[] = [
    {
      name: "id",
      label: "Código",
      type: "number",
      placeholder: "Digite o código",
    },
    {
      name: "description",
      label: "Descrição",
      type: "text",
      placeholder: "Digite a descrição",
    },
    {
      name: "minValue",
      label: "Valor mínimo",
      type: "number",
      placeholder: "Digite o valor mínimo",
    },
    {
      name: "maxValue",
      label: "Valor máximo",
      type: "number",
      placeholder: "Digite o valor máximo",
    },
    {
      name: "type",
      label: "Tipo",
      type: "select",
      options: [
        { label: "Despesa", value: "0" },
        { label: "Receita", value: "1" },
      ],
    },
    {
      name: "categoryId",
      label: "Categoria",
      type: "number",
      placeholder: "Digite o id da categoria",
    },
    {
      name: "peopleId",
      label: "Pessoa",
      type: "number",
      placeholder: "Digite o id da pessoa",
    },
  ];

  function handleFilterChange(fieldName: string, value: string) {
    setFilters((prev) => ({
      ...prev,
      [fieldName]: value,
    }));
  }

  function handleSearch() {
    setPageNumber(1);

    setAppliedFilters({
      id: filters.id ? Number(filters.id) : undefined,
      description: filters.description.trim()
        ? filters.description.trim()
        : undefined,
      minValue: filters.minValue ? Number(filters.minValue) : undefined,
      maxValue: filters.maxValue ? Number(filters.maxValue) : undefined,
      type: filters.type !== "" ? Number(filters.type) : undefined,
      categoryId: filters.categoryId ? Number(filters.categoryId) : undefined,
      peopleId: filters.peopleId ? Number(filters.peopleId) : undefined,
    });
  }

  function handleClear() {
    setFilters({
      id: "",
      description: "",
      minValue: "",
      maxValue: "",
      type: "",
      categoryId: "",
      peopleId: "",
    });

    setPageNumber(1);

    setAppliedFilters({
      id: undefined,
      description: undefined,
      minValue: undefined,
      maxValue: undefined,
      type: undefined,
      categoryId: undefined,
      peopleId: undefined,
    });
  }

  function handleOpenCreateModal() {
    setCreateModalOpen(true);
  }

  function handleCloseCreateModal() {
    setCreateModalOpen(false);
  }

  function handleOpenEditModal(transaction: TransactionItem) {
    setSelectedTransaction(transaction);
    setEditModalOpen(true);
  }

  function handleCloseEditModal() {
    setEditModalOpen(false);
    setSelectedTransaction(null);
  }

  function handleOpenDeleteModal(transaction: TransactionItem) {
    setSelectedTransaction(transaction);
    setDeleteModalOpen(true);
  }

  function handleCloseDeleteModal() {
    setDeleteModalOpen(false);
    setSelectedTransaction(null);
  }

  async function handleCreateTransaction(data: {
    description: string;
    value: number;
    type: number;
    categoryId: number;
    peopleId: number;
  }) {
    try {
      await createTransactionMutation.mutateAsync(data);
      toast.success("Transação criada com sucesso!");
    } catch (error) {
      const message =
        error instanceof Error ? error.message : "Não foi possível criar a transação.";
      toast.error(message);
      throw error;
    }
  }

  async function handleEditTransaction(data: {
    description: string;
    value: number;
    type: number;
    categoryId: number;
    peopleId: number;
  }) {
    if (!selectedTransaction) return;

    try {
      await updateTransactionMutation.mutateAsync({
        id: selectedTransaction.id,
        data,
      });
      toast.success("Transação atualizada com sucesso!");
      setSelectedTransaction(null);
    } catch (error) {
      const message =
        error instanceof Error ? error.message : "Não foi possível atualizar a transação.";
      toast.error(message);
      throw error;
    }
  }

  async function handleDeleteTransaction() {
    if (!selectedTransaction) return;

    try {
      await deleteTransactionMutation.mutateAsync(selectedTransaction.id);
      toast.success("Transação excluída com sucesso!");
      setSelectedTransaction(null);
    } catch (error) {
      const message =
        error instanceof Error ? error.message : "Não foi possível excluir a transação.";
      toast.error(message);
      throw error;
    }
  }

  function getTypeClass(type: number) {
    return type === 0 ? "expense" : "income";
  }

  const columns: DataGridColumn<TransactionItem>[] = [
    {
      key: "id",
      header: "Código",
      width: "120px",
    },
    {
      key: "description",
      header: "Descrição",
    },
    {
      key: "value",
      header: "Valor",
      width: "140px",
      align: "right",
      render: (row) =>
        new Intl.NumberFormat("pt-BR", {
          style: "currency",
          currency: "BRL",
        }).format(row.value),
    },
    {
      key: "typeDescription",
      header: "Tipo",
      width: "140px",
      align: "center",
      render: (row) => (
        <span className={`type-badge ${getTypeClass(row.type)}`}>
          {row.typeDescription}
        </span>
      ),
    },
    {
      key: "categoryName",
      header: "Categoria",
    },
    {
      key: "peopleName",
      header: "Pessoa",
    },
    {
      key: "actions",
      header: "Ações",
      width: "140px",
      align: "center",
      render: (row) => (
        <div className="table-actions">
          <button
            type="button"
            className="table-action-button edit"
            onClick={() => handleOpenEditModal(row)}
          >
            <Pencil size={16} />
            <span className="table-action-tooltip">Editar</span>
          </button>

          <button
            type="button"
            className="table-action-button delete"
            onClick={() => handleOpenDeleteModal(row)}
          >
            <Trash2 size={16} />
            <span className="table-action-tooltip">Excluir</span>
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="transaction-container">
      <AppPageHeader title="Transações" currentPage="Transações" />

      <TransactionSummaryCards
        totalIncome={totalsQuery.data?.totalIncomes ?? 0}
        totalExpense={totalsQuery.data?.totalExpenses ?? 0}
        balance={totalsQuery.data?.balance ?? 0}
      />

      <FilterPanel
        fields={filterFields}
        values={filters}
        onChange={handleFilterChange}
        onSearch={handleSearch}
        onClear={handleClear}
      />

      <PageToolbar addButtonLabel="Adicionar" onAdd={handleOpenCreateModal} />

      {isError ? (
        <div className="transaction-error">
          Não foi possível carregar as transações.
        </div>
      ) : (
        <DataGrid
          columns={columns}
          data={data?.items ?? []}
          loading={isLoading}
          rowKey="id"
          emptyMessage="Nenhuma transação encontrada."
          pagination={{
            pageNumber: data?.pageNumber ?? 1,
            pageSize: data?.pageSize ?? 10,
            totalRecords: data?.totalRecords ?? 0,
            totalPages: data?.totalPages ?? 1,
          }}
          onPageChange={setPageNumber}
        />
      )}

      <CreateTransactionModal
        open={createModalOpen}
        onClose={handleCloseCreateModal}
        onSubmit={handleCreateTransaction}
        loading={createTransactionMutation.isPending}
      />

      {editModalOpen && (
        <EditTransactionModal
          open={editModalOpen}
          transactionId={selectedTransaction?.id}
          onClose={handleCloseEditModal}
          onSubmit={handleEditTransaction}
          loading={updateTransactionMutation.isPending}
        />
      )}

      <DeleteTransactionModal
        open={deleteModalOpen}
        onClose={handleCloseDeleteModal}
        onConfirm={handleDeleteTransaction}
        transactionDescription={selectedTransaction?.description}
        loading={deleteTransactionMutation.isPending}
      />
    </div>
  );
}

export default TransactionsPage;