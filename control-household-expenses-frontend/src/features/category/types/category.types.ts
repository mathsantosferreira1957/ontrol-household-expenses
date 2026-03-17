export interface CategoryItem {
  id: number;
  description: string;
  purpose: number;
  purposeDescription: string;
}

export interface CategoryListResponse {
  items: CategoryItem[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalRecords: number;
}

export interface GetCategoriesParams {
  pageNumber: number;
  pageSize: number;
  id?: number;
  description?: string;
  purpose?: number;
}

export interface CreateCategoryRequest {
  description: string;
  purpose: number;
}

export interface UpdateCategoryRequest {
  description: string;
  purpose: number;
}

export interface CategoryByIdResponse {
  id: number;
  description: string;
  purpose: number;
  purposeDescription: string;
}