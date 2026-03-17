import { z } from 'zod';

export const loginSchema = z.object({
  login: z.string().min(1, 'O login é obrigatório'),
  senha: z
    .string()
    .min(1, 'A senha é obrigatória')
    .min(6, 'A senha deve ter pelo menos 6 caracteres'),
});

export type LoginFormData = z.infer<typeof loginSchema>;