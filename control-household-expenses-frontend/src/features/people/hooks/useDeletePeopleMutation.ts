import { useMutation, useQueryClient } from "@tanstack/react-query";
import { deletePeople } from "../services/people.service";

export function useDeletePeopleMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: deletePeople,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["people"] });
    },
  });
}