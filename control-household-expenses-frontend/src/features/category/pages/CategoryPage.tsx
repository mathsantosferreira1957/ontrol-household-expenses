import { useState } from "react";
import { Pencil } from "lucide-react";
import toast from "react-hot-toast";
import AppPageHeader from "../../../components/layout/AppPageHeader";
import DataGrid from "../../../components/ui/data-grid/DataGrid";
import type { DataGridColumn } from "../../../components/ui/data-grid/data-grid.types";
import FilterPanel from "../../../components/ui/filter-panel/FilterPanel";
import type { FilterField } from "../../../components/ui/filter-panel/filter-panel.types";
import PageToolbar from "../../../components/ui/page-toolbar/PageToolbar";
import CreateCategoryModal from "../components/CreateCategoryModal";
import EditCategoryModal from "../components/EditCategoryModal";
import { useCategoriesQuery } from "../hooks/useCategoriesQuery";
import { useCreateCategoryMutation } from "../hooks/useCreateCategoriyMutation";
import { useUpdateCategoryMutation } from "../hooks/useUpdateCategoryMutation";
import type { CategoryItem } from "../types/category.types";
import "../styles/category.css";

function CategoryPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);

  const [filters, setFilters] = useState({
    id: "",
    description: "",
    purpose: "",
  });

  const [appliedFilters, setAppliedFilters] = useState({
    id: undefined as number | undefined,
    description: undefined as string | undefined,
    purpose: undefined as number | undefined,
  });

  const [createModalOpen, setCreateModalOpen] = useState(false);
  const [editModalOpen, setEditModalOpen] = useState(false);
  const [selectedCategory, setSelectedCategory] = useState<CategoryItem | null>(null);

  const { data, isLoading, isError } = useCategoriesQuery({
    pageNumber,
    pageSize,
    id: appliedFilters.id,
    description: appliedFilters.description,
    purpose: appliedFilters.purpose,
  });

  const createCategoryMutation = useCreateCategoryMutation();
  const updateCategoryMutation = useUpdateCategoryMutation();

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
      name: "purpose",
      label: "Finalidade",
      type: "select",
      options: [
        { label: "Despesa", value: "0" },
        { label: "Receita", value: "1" },
        { label: "Ambos", value: "2" },
      ],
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
      purpose: filters.purpose !== "" ? Number(filters.purpose) : undefined,
    });
  }

  function handleClear() {
    setFilters({
      id: "",
      description: "",
      purpose: "",
    });

    setPageNumber(1);

    setAppliedFilters({
      id: undefined,
      description: undefined,
      purpose: undefined,
    });
  }

  function handleOpenCreateModal() {
    setCreateModalOpen(true);
  }

  function handleCloseCreateModal() {
    setCreateModalOpen(false);
  }

  function handleOpenEditModal(category: CategoryItem) {
    setSelectedCategory(category);
    setEditModalOpen(true);
  }

  function handleCloseEditModal() {
    setEditModalOpen(false);
    setSelectedCategory(null);
  }

  async function handleCreateCategory(data: {
    description: string;
    purpose: number;
  }) {
    try {
      await createCategoryMutation.mutateAsync(data);
      toast.success("Categoria criada com sucesso!");
    } catch {
      toast.error("Não foi possível criar a categoria.");
      throw new Error();
    }
  }

  async function handleEditCategory(data: {
    description: string;
    purpose: number;
  }) {
    if (!selectedCategory) return;

    try {
      await updateCategoryMutation.mutateAsync({
        id: selectedCategory.id,
        data,
      });
      toast.success("Categoria atualizada com sucesso!");
      setSelectedCategory(null);
    } catch {
      toast.error("Não foi possível atualizar a categoria.");
      throw new Error();
    }
  }

  function getPurposeClass(purpose: number) {
    if (purpose === 0) return "expense";
    if (purpose === 1) return "income";
    return "both";
  }

  const columns: DataGridColumn<CategoryItem>[] = [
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
      key: "purposeDescription",
      header: "Finalidade",
      width: "180px",
      align: "center",
      render: (row) => (
        <span className={`purpose-badge ${getPurposeClass(row.purpose)}`}>
          {row.purposeDescription}
        </span>
      ),
    },
    {
      key: "actions",
      header: "Ações",
      width: "100px",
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
        </div>
      ),
    },
  ];

  return (
    <div className="category-container">
      <AppPageHeader title="Categorias" currentPage="Categorias" />

      <FilterPanel
        fields={filterFields}
        values={filters}
        onChange={handleFilterChange}
        onSearch={handleSearch}
        onClear={handleClear}
      />

      <PageToolbar addButtonLabel="Adicionar" onAdd={handleOpenCreateModal} />

      {isError ? (
        <div className="category-error">
          Não foi possível carregar as categorias.
        </div>
      ) : (
        <DataGrid
          columns={columns}
          data={data?.items ?? []}
          loading={isLoading}
          rowKey="id"
          emptyMessage="Nenhuma categoria encontrada."
          pagination={{
            pageNumber: data?.pageNumber ?? 1,
            pageSize: data?.pageSize ?? 10,
            totalRecords: data?.totalRecords ?? 0,
            totalPages: data?.totalPages ?? 1,
          }}
          onPageChange={setPageNumber}
        />
      )}

      <CreateCategoryModal
        open={createModalOpen}
        onClose={handleCloseCreateModal}
        onSubmit={handleCreateCategory}
        loading={createCategoryMutation.isPending}
      />

      {editModalOpen && (
        <EditCategoryModal
          open={editModalOpen}
          categoryId={selectedCategory?.id}
          onClose={handleCloseEditModal}
          onSubmit={handleEditCategory}
          loading={updateCategoryMutation.isPending}
        />
      )}
    </div>
  );
}

export default CategoryPage;