import { z } from "zod";

export const peopleSchema = z.object({
  name: z
    .string()
    .min(1, "O nome é obrigatório.")
    .max(200, "O nome deve ter no máximo 200 caracteres."),

  age: z
    .number({ error: "A idade deve ser um número." })
    .positive({ error: "A idade deve ser maior que zero." }),
});

export type PeopleFormData = z.infer<typeof peopleSchema>;