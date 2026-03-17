import type { FilterPanelProps } from "./filter-panel.types";
import "./filter-panel.css";

function FilterPanel({
  fields,
  values,
  onChange,
  onSearch,
  onClear,
}: FilterPanelProps) {
  return (
    <div className="filter-panel">
      <div className="filter-panel-fields">
        {fields.map((field) => (
          <div className="filter-field" key={field.name}>
            <label htmlFor={field.name}>{field.label}</label>

            {field.type === "select" ? (
              <select
                id={field.name}
                value={values[field.name] ?? ""}
                onChange={(e) => onChange(field.name, e.target.value)}
              >
                <option value="">Selecione</option>

                {field.options?.map((option) => (
                  <option key={String(option.value)} value={String(option.value)}>
                    {option.label}
                  </option>
                ))}
              </select>
            ) : (
              <input
                id={field.name}
                type={field.type ?? "text"}
                placeholder={field.placeholder}
                value={values[field.name] ?? ""}
                onChange={(e) => onChange(field.name, e.target.value)}
              />
            )}
          </div>
        ))}
      </div>

      <div className="filter-panel-actions">
        <button
          type="button"
          className="filter-button secondary"
          onClick={onClear}
        >
          Limpar
        </button>

        <button
          type="button"
          className="filter-button primary"
          onClick={onSearch}
        >
          Buscar
        </button>
      </div>
    </div>
  );
}

export default FilterPanel;