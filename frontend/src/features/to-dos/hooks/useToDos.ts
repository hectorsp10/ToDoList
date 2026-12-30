import { useQuery } from '@tanstack/react-query'
import { getToDos } from '../api/toDosApi'
import { buildToDoTree } from '../model/toDo'

export const toDosQueryKey = ['to-dos']

export function useToDos() {
  return useQuery({
    queryKey: toDosQueryKey,
    queryFn: ({ signal }) => getToDos(signal),
    select: buildToDoTree,
  })
}
