import { request } from '../../../shared/api/httpClient'
import type { ToDo, ToDoStatus } from '../model/toDo'

export interface CreateToDoInput {
  title: string
  description: string | null
  dueDate: string | null
}

export interface UpdateToDoInput extends CreateToDoInput {
  id: string
  status: ToDoStatus
}

export interface CreateSubToDoInput {
  title: string
  description: string | null
  toDoParentId: string
}

export interface SubToDoProposal {
  title: string
  description: string | null
  parentId: string
}

// The API returns the status as text but expects the ToDoStatusEnum number on update.
const statusCodes: Record<ToDoStatus, number> = {
  NotStarted: 0,
  InProgress: 1,
  Finished: 2,
  Cancelled: 3,
}

export function getToDos(signal: AbortSignal): Promise<ToDo[]> {
  return request('/to-dos', { signal })
}

export function createToDo(input: CreateToDoInput): Promise<ToDo> {
  return request('/to-dos', { method: 'POST', body: input })
}

export function updateToDo({ id, status, ...input }: UpdateToDoInput): Promise<ToDo> {
  return request(`/to-dos/${id}`, {
    method: 'PUT',
    body: { ...input, status: statusCodes[status] },
  })
}

export function deleteToDo(id: string): Promise<unknown> {
  return request(`/to-dos/${id}`, { method: 'DELETE' })
}

export function proposeSubToDos(id: string, signal: AbortSignal): Promise<SubToDoProposal[]> {
  return request(`/to-dos/${id}/sub-to-dos/proposals`, { method: 'POST', signal })
}

export function createSubToDo(input: CreateSubToDoInput): Promise<ToDo> {
  return request('/to-dos/sub-to-do', { method: 'POST', body: input })
}
