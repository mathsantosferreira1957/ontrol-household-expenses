import { getToken } from "../storage/authStorage";

const BASE_URL = "https://localhost:7284/api";

export async function http<T>(url: string, options?: RequestInit): Promise<T> {
  const token = getToken();

  const headers = new Headers(options?.headers);

  if (!headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${BASE_URL}${url}`, {
    ...options,
    headers,
  });

  if (!response.ok) {
    let errorMessage = "Erro inesperado.";

    const contentType = response.headers.get("content-type") ?? "";

    try {
      if (contentType.includes("application/json")) {
        const data = await response.json();

        if (data?.errors) {
          const messages = Object.values(data.errors).flat().join(" ");
          errorMessage = messages || errorMessage;
        } else {
          errorMessage =
            data?.message ||
            data?.title ||
            data?.error ||
            errorMessage;
        }
      } else {
        const text = await response.text();
        if (text?.trim()) {
          errorMessage = text.trim();
        }
      }
    } catch {
      try {
        const text = await response.text();
        if (text?.trim()) {
          errorMessage = text.trim();
        }
      } catch {
        errorMessage = response.statusText || errorMessage;
      }
    }

    throw new Error(errorMessage);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  const contentType = response.headers.get("content-type") ?? "";

  if (contentType.includes("application/json")) {
    return response.json();
  }

  return undefined as T;
}