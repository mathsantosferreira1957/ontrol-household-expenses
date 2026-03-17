import { z } from "zod";

export const categorySchema = z.object({
  description: z
    .string()
    .min(1, { error: "A descrição é obrigatória." })
    .max(400, { error: "A descrição deve ter no máximo 400 caracteres." }),

  purpose: z.coerce
    .number({ error: "A finalidade é obrigatória." })
    .refine((value) => [0, 1, 2].includes(value), {
      error: "A finalidade é obrigatória.",
    }),
});

export type CategoryFormData = z.infer<typeof categorySchema>;