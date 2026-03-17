import { http } from "../../../services/api/http";
import type {
  CreatePeopleRequest,
  GetPeopleParams,
  PeopleByIdResponse,
  PeopleListResponse,
  UpdatePeopleRequest,
} from "../types/people.types";

export async function getPeople(params: GetPeopleParams): Promise<PeopleListResponse> {
  const searchParams = new URLSearchParams();

  searchParams.append("pageNumber", String(params.pageNumber));
  searchParams.append("pageSize", String(params.pageSize));

  if (params.id !== undefined) {
    searchParams.append("id", String(params.id));
  }

  if (params.age !== undefined) {
    searchParams.append("age", String(params.age));
  }

  if (params.status !== undefined) {
    searchParams.append("status", String(params.status));
  }

  if (params.name) {
    searchParams.append("name", params.name);
  }

  return http<PeopleListResponse>(`/People?${searchParams.toString()}`, {
    method: "GET",
  });
}

export async function getPeopleById(id: number): Promise<PeopleByIdResponse> {
  return http<PeopleByIdResponse>(`/People/${id}`, {
    method: "GET",
  });
}

export async function createPeople(data: CreatePeopleRequest): Promise<void> {
  await http<void>("/People", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export async function updatePeople(id: number, data: UpdatePeopleRequest): Promise<void> {
  await http<void>(`/People/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export async function deletePeople(id: number): Promise<void> {
  await http<void>(`/People/${id}`, {
    method: "DELETE",
  });
}