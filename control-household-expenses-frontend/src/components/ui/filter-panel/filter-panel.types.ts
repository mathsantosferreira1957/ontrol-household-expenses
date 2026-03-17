export interface FilterOption {
  label: string;
  value: string | number;
}

export interface FilterField {
  name: string;
  label: string;
  type?: "text" | "number" | "select" | "date";
  placeholder?: string;
  options?: FilterOption[];
}

export interface FilterPanelProps {
  fields: FilterField[];
  values: Record<string, string>;
  onChange: (fieldName: string, value: string) => void;
  onSearch: () => void;
  onClear: () => void;
}