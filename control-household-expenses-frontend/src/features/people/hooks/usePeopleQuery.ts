import { useQuery } from "@tanstack/react-query";
import { getPeople } from "../services/people.service";
import type { GetPeopleParams } from "../types/people.types";

export function usePeopleQuery(params: GetPeopleParams) {
  return useQuery({
    queryKey: ["people", params],
    queryFn: () => getPeople(params),
  });
}