import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createSubToDo, createToDo, deleteToDo, updateToDo } from '../api/toDosApi'
import { toDosQueryKey } from './useToDos'

/** Every change reloads the list, so the screen always shows what the API stored. */
function useToDoMutation<TInput, TResult>(mutationFn: (input: TInput) => Promise<TResult>) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: TInput) => mutationFn(input),
    onSettled: () => queryClient.invalidateQueries({ queryKey: toDosQueryKey }),
  })
}

export const useCreateToDo = () => useToDoMutation(createToDo)
export const useUpdateToDo = () => useToDoMutation(updateToDo)
export const useDeleteToDo = () => useToDoMutation(deleteToDo)
export const useCreateSubToDo = () => useToDoMutation(createSubToDo)
