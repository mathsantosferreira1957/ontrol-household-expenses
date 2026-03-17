import type { DataGridProps } from "./data-grid.types";
import "./data-grid.css";

function DataGrid<T>({
  columns,
  data,
  loading = false,
  emptyMessage = "Nenhum registro encontrado.",
  rowKey,
  pagination,
  onPageChange,
}: DataGridProps<T>) {
  function getRowKey(row: T, index: number) {
    if (typeof rowKey === "function") {
      return rowKey(row);
    }

    if (typeof rowKey === "string") {
      return String(row[rowKey]);
    }

    return index;
  }

  return (
    <div className="data-grid-wrapper">
      <table className="data-grid-table">
        <thead>
          <tr>
            {columns.map((column) => (
              <th
                key={String(column.key)}
                style={{
                  width: column.width,
                  textAlign: column.align ?? "left",
                }}
              >
                {column.header}
              </th>
            ))}
          </tr>
        </thead>

        <tbody>
          {loading ? (
            <tr>
              <td colSpan={columns.length} className="data-grid-empty">
                Carregando...
              </td>
            </tr>
          ) : data.length === 0 ? (
            <tr>
              <td colSpan={columns.length} className="data-grid-empty">
                {emptyMessage}
              </td>
            </tr>
          ) : (
            data.map((row, index) => (
              <tr key={getRowKey(row, index)}>
                {columns.map((column) => (
                  <td
                    key={String(column.key)}
                    style={{ textAlign: column.align ?? "left" }}
                  >
                    {column.render
                      ? column.render(row)
                      : String(row[column.key as keyof T] ?? "-")}
                  </td>
                ))}
              </tr>
            ))
          )}
        </tbody>
      </table>

      {pagination && (
        <div className="data-grid-footer">
          <div className="data-grid-footer-info">
            <span>
              Página <strong>{pagination.pageNumber}</strong> de{" "}
              <strong>{pagination.totalPages}</strong>
            </span>

            <span>
              Total de registros: <strong>{pagination.totalRecords}</strong>
            </span>
          </div>

          <div className="data-grid-pagination-buttons">
            <button
              type="button"
              disabled={pagination.pageNumber <= 1}
              onClick={() => onPageChange?.(pagination.pageNumber - 1)}
            >
              Anterior
            </button>

            <button
              type="button"
              disabled={pagination.pageNumber >= pagination.totalPages}
              onClick={() => onPageChange?.(pagination.pageNumber + 1)}
            >
              Próxima
            </button>
          </div>
        </div>
      )}
    </div>
  );
}

export default DataGrid;