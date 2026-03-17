import { http } from "../../../services/api/http";
import type { RegisterRequest, RegisterResponse } from "../types/register.types";

export async function registerUser(
  data: RegisterRequest
): Promise<RegisterResponse> {
  return http<RegisterResponse>("/auth/register", {
    method: "POST",
    body: JSON.stringify(data),
  });
}