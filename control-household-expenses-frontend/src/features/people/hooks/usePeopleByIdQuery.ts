import { useQuery } from "@tanstack/react-query";
import { getPeopleById } from "../services/people.service";

export function usePeopleByIdQuery(id?: number, enabled = true) {
  return useQuery({
    queryKey: ["people", "by-id", id],
    queryFn: () => getPeopleById(id as number),
    enabled: enabled && !!id,
  });
}