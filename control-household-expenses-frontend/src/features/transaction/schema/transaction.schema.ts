import { z } from "zod";

export const transactionSchema = z.object({
  description: z
    .string()
    .min(1, { error: "A descrição é obrigatória." })
    .max(400, { error: "A descrição deve ter no máximo 400 caracteres." }),

  value: z.coerce
    .number({ error: "O valor é obrigatório." })
    .positive({ error: "O valor deve ser maior que zero." }),

  type: z.coerce
    .number({ error: "O tipo é obrigatório." })
    .refine((value) => value === 0 || value === 1, {
      error: "O tipo é obrigatório.",
    }),

  categoryId: z.coerce
    .number({ error: "A categoria é obrigatória." })
    .positive({ error: "A categoria é obrigatória." }),

  peopleId: z.coerce
    .number({ error: "A pessoa é obrigatória." })
    .positive({ error: "A pessoa é obrigatória." }),
});

export type TransactionFormData = z.infer<typeof transactionSchema>;