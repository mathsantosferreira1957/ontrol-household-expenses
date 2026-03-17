import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updatePeople } from "../services/people.service";
import type { UpdatePeopleRequest } from "../types/people.types";

interface UpdatePeoplePayload {
  id: number;
  data: UpdatePeopleRequest;
}

export function useUpdatePeopleMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: UpdatePeoplePayload) => updatePeople(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["people"] });
    },
  });
}