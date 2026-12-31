import { useQuery } from '@tanstack/react-query'
import { proposeSubToDos } from '../api/toDosApi'

/**
 * Asks for proposals as soon as the component mounts and aborts the request on unmount.
 * The key does not start with "to-dos": adding a sub to-do reloads those queries, and the
 * proposals must not be generated again.
 */
export function useProposeSubToDos(toDoId: string) {
  return useQuery({
    queryKey: ['sub-to-do-proposals', toDoId],
    queryFn: ({ signal }) => proposeSubToDos(toDoId, signal),
    // The AI is slow: only ask again when the dialog is reopened or the user retries.
    staleTime: Infinity,
    gcTime: 0,
    retry: false,
  })
}
