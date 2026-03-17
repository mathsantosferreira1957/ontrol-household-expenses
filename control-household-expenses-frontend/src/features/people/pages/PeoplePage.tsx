import { useState } from "react";
import { Pencil, Trash2 } from "lucide-react";
import toast from "react-hot-toast";
import AppPageHeader from "../../../components/layout/AppPageHeader";
import DataGrid from "../../../components/ui/data-grid/DataGrid";
import type { DataGridColumn } from "../../../components/ui/data-grid/data-grid.types";
import FilterPanel from "../../../components/ui/filter-panel/FilterPanel";
import type { FilterField } from "../../../components/ui/filter-panel/filter-panel.types";
import PageToolbar from "../../../components/ui/page-toolbar/PageToolbar";
import CreatePeopleModal from "../components/CreatePeopleModal";
import DeletePeopleModal from "../components/DeletePeopleModal";
import EditPeopleModal from "../components/EditPeopleModal";
import { useCreatePeopleMutation } from "../hooks/useCreatePeopleMutation";
import { useDeletePeopleMutation } from "../hooks/useDeletePeopleMutation";
import { usePeopleQuery } from "../hooks/usePeopleQuery";
import { useUpdatePeopleMutation } from "../hooks/useUpdatePeopleMutation";
import type { PeopleItem } from "../types/people.types";
import "../styles/people.css";

function PeoplePage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);

  const [filters, setFilters] = useState({
    id: "",
    name: "",
    age: "",
    status: "",
  });

  const [appliedFilters, setAppliedFilters] = useState({
    id: undefined as number | undefined,
    name: undefined as string | undefined,
    age: undefined as number | undefined,
    status: undefined as number | undefined,
  });

  const [createModalOpen, setCreateModalOpen] = useState(false);
  const [editModalOpen, setEditModalOpen] = useState(false);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [selectedPerson, setSelectedPerson] = useState<PeopleItem | null>(null);

  const { data, isLoading, isError } = usePeopleQuery({
    pageNumber,
    pageSize,
    id: appliedFilters.id,
    age: appliedFilters.age,
    status: appliedFilters.status,
    name: appliedFilters.name,
  });

  const createPeopleMutation = useCreatePeopleMutation();
  const updatePeopleMutation = useUpdatePeopleMutation();
  const deletePeopleMutation = useDeletePeopleMutation();

  const filterFields: FilterField[] = [
    {
      name: "id",
      label: "Código",
      type: "number",
      placeholder: "Digite o código",
    },
    {
      name: "name",
      label: "Nome",
      type: "text",
      placeholder: "Digite o nome",
    },
    {
      name: "age",
      label: "Idade",
      type: "number",
      placeholder: "Digite a idade",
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
      name: filters.name.trim() ? filters.name.trim() : undefined,
      age: filters.age ? Number(filters.age) : undefined,
      status: filters.status !== "" ? Number(filters.status) : undefined,
    });
  }

  function handleClear() {
    setFilters({
      id: "",
      name: "",
      age: "",
      status: "",
    });

    setPageNumber(1);

    setAppliedFilters({
      id: undefined,
      name: undefined,
      age: undefined,
      status: undefined,
    });
  }

  function handleOpenCreateModal() {
    setCreateModalOpen(true);
  }

  function handleCloseCreateModal() {
    setCreateModalOpen(false);
  }

  function handleOpenEditModal(person: PeopleItem) {
    setSelectedPerson(person);
    setEditModalOpen(true);
  }

  function handleCloseEditModal() {
    setEditModalOpen(false);
    setSelectedPerson(null);
  }

  function handleOpenDeleteModal(person: PeopleItem) {
    setSelectedPerson(person);
    setDeleteModalOpen(true);
  }

  function handleCloseDeleteModal() {
    setDeleteModalOpen(false);
    setSelectedPerson(null);
  }

  async function handleCreatePerson(data: { name: string; age: number }) {
    try {
      await createPeopleMutation.mutateAsync(data);
      toast.success("Pessoa criada com sucesso!");
    } catch {
      toast.error("Não foi possível criar a pessoa.");
      throw new Error();
    }
  }

  async function handleEditPerson(data: {
    name: string;
    age: number;
    status: number;
  }) {
    if (!selectedPerson) return;

    try {
      await updatePeopleMutation.mutateAsync({
        id: selectedPerson.id,
        data,
      });
      toast.success("Pessoa atualizada com sucesso!");
      setSelectedPerson(null);
    } catch {
      toast.error("Não foi possível atualizar a pessoa.");
      throw new Error();
    }
  }

  async function handleDeletePerson() {
    if (!selectedPerson) return;

    try {
      await deletePeopleMutation.mutateAsync(selectedPerson.id);
      toast.success("Pessoa excluída com sucesso!");
      setSelectedPerson(null);
    } catch {
      toast.error("Não foi possível excluir a pessoa.");
      throw new Error();
    }
  }

  const columns: DataGridColumn<PeopleItem>[] = [
    {
      key: "id",
      header: "Código",
      width: "120px",
    },
    {
      key: "name",
      header: "Nome",
    },
    {
      key: "age",
      header: "Idade",
      width: "120px",
      align: "center",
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
    <div className="people-container">
      <AppPageHeader title="Pessoas" currentPage="Pessoas" />

      <FilterPanel
        fields={filterFields}
        values={filters}
        onChange={handleFilterChange}
        onSearch={handleSearch}
        onClear={handleClear}
      />

      <PageToolbar addButtonLabel="Adicionar" onAdd={handleOpenCreateModal} />

      {isError ? (
        <div className="people-error">
          Não foi possível carregar as pessoas.
        </div>
      ) : (
        <DataGrid
          columns={columns}
          data={data?.items ?? []}
          loading={isLoading}
          rowKey="id"
          emptyMessage="Nenhuma pessoa encontrada."
          pagination={{
            pageNumber: data?.pageNumber ?? 1,
            pageSize: data?.pageSize ?? 10,
            totalRecords: data?.totalRecords ?? 0,
            totalPages: data?.totalPages ?? 1,
          }}
          onPageChange={setPageNumber}
        />
      )}

      <CreatePeopleModal
        open={createModalOpen}
        onClose={handleCloseCreateModal}
        onSubmit={handleCreatePerson}
        loading={createPeopleMutation.isPending}
      />

      {editModalOpen && (
        <EditPeopleModal
          open={editModalOpen}
          personId={selectedPerson?.id}
          onClose={handleCloseEditModal}
          onSubmit={handleEditPerson}
          loading={updatePeopleMutation.isPending}
        />
      )}

      <DeletePeopleModal
        open={deleteModalOpen}
        onClose={handleCloseDeleteModal}
        onConfirm={handleDeletePerson}
        personName={selectedPerson?.name}
        loading={deletePeopleMutation.isPending}
      />
    </div>
  );
}

export default PeoplePage;