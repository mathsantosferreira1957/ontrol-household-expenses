export interface RegisterRequest {
  nome: string;
  username: string;
  email: string;
  senha: string;
}

export interface RegisterResponse {
  message?: string;
}