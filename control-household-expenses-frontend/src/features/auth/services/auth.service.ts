import { http } from "../../../services/api/http";
import type { LoginRequest, LoginResponse } from "../types/auth.types";

export async function loginUser(data: LoginRequest): Promise<LoginResponse> {
  return http<LoginResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify({
      login: data.login,
      senha: data.senha,
    }),
  });
}