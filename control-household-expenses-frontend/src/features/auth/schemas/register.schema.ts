import { z } from "zod";

export const registerSchema = z.object({
  nome: z
    .string()
    .min(1, "O nome é obrigatório")
    .max(100, "O nome deve ter no máximo 100 caracteres"),

  username: z
    .string()
    .min(1, "O username é obrigatório")
    .max(30, "O username deve ter no máximo 30 caracteres"),

  email: z
    .string()
    .min(1, "O e-mail é obrigatório")
    .email("Informe um e-mail válido")
    .max(100, "O e-mail deve ter no máximo 100 caracteres"),

  senha: z
    .string()
    .min(6, "A senha deve ter no mínimo 6 caracteres")
    .max(30, "A senha deve ter no máximo 30 caracteres"),
});

export type RegisterFormData = z.infer<typeof registerSchema>;