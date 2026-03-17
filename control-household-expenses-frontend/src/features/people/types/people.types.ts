export interface PeopleItem {
  id: number;
  name: string;
  age: number;
  createdAt: string;
  updatedAt: string | null;
  status: number;
  statusDescription: string;
}

export interface PeopleListResponse {
  items: PeopleItem[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalRecords: number;
}

export interface GetPeopleParams {
  pageNumber: number;
  pageSize: number;
  id?: number;
  age?: number;
  status?: number;
  name?: string;
}

export interface CreatePeopleRequest {
  name: string;
  age: number;
}

export interface UpdatePeopleRequest {
  name: string;
  age: number;
  status: number;
}

export interface PeopleByIdResponse {
  id: number;
  name: string;
  age: number;
  status: number;
  statusDescription: string;
  createdAt: string;
  updatedAt: string | null;
}