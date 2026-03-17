import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createPeople } from "../services/people.service";

export function useCreatePeopleMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: createPeople,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["people"] });
    },
  });
}