import { http } from "../../../services/api/http";
import type {
  CategoryByIdResponse,
  CategoryListResponse,
  CreateCategoryRequest,
  GetCategoriesParams,
  UpdateCategoryRequest,
} from "../types/category.types";

export async function getCategories(
  params: GetCategoriesParams
): Promise<CategoryListResponse> {
  const searchParams = new URLSearchParams();

  searchParams.append("PageNumber", String(params.pageNumber));
  searchParams.append("PageSize", String(params.pageSize));

  if (params.id !== undefined) {
    searchParams.append("Id", String(params.id));
  }

  if (params.description) {
    searchParams.append("Description", params.description);
  }

  if (params.purpose !== undefined) {
    searchParams.append("Purpose", String(params.purpose));
  }

  return http<CategoryListResponse>(`/Category?${searchParams.toString()}`, {
    method: "GET",
  });
}

export async function getCategoryById(id: number): Promise<CategoryByIdResponse> {
  return http<CategoryByIdResponse>(`/Category/${id}`, {
    method: "GET",
  });
}

export async function createCategory(data: CreateCategoryRequest): Promise<void> {
  await http<void>("/Category", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export async function updateCategory(
  id: number,
  data: UpdateCategoryRequest
): Promise<void> {
  await http<void>(`/Category/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}