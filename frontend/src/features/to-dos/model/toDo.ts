export type ToDoStatus = 'NotStarted' | 'InProgress' | 'Finished' | 'Cancelled'

export interface ToDo {
  id: string
  title: string
  description: string | null
  status: ToDoStatus
  creationDate: string
  dueDate: string | null
  toDoParentId: string | null
}

export interface ToDoNode extends ToDo {
  children: ToDo[]
}

export const statusLabels: Record<ToDoStatus, string> = {
  NotStarted: 'Sin empezar',
  InProgress: 'En curso',
  Finished: 'Terminado',
  Cancelled: 'Cancelado',
}

/** Groups children under their parent. A child whose parent was deleted is shown as a root. */
export function buildToDoTree(toDos: ToDo[]): ToDoNode[] {
  const ids = new Set(toDos.map((toDo) => toDo.id))
  const oldestFirst = toDos.toSorted((a, b) => a.creationDate.localeCompare(b.creationDate))

  return oldestFirst
    .filter((toDo) => toDo.toDoParentId === null || !ids.has(toDo.toDoParentId))
    .map((toDo) => ({
      ...toDo,
      children: oldestFirst.filter((child) => child.toDoParentId === toDo.id),
    }))
    .reverse()
}

/** Mirrors ToDoEntity.EnsureCanBeSplit, only to explain why the option is disabled. */
export function getSplitBlocker(toDo: ToDo): string | null {
  if (toDo.status === 'Finished' || toDo.status === 'Cancelled') {
    return `No se puede dividir: está ${statusLabels[toDo.status].toLowerCase()}`
  }
  return isOverdue(toDo) ? 'No se puede dividir: la fecha límite ha pasado' : null
}

export function isOverdue(toDo: ToDo): boolean {
  return toDo.dueDate !== null && parseUtc(toDo.dueDate) < new Date()
}

/** The API returns UTC dates without the "Z" suffix, which the browser would read as local time. */
export function parseUtc(value: string): Date {
  return new Date(/(Z|[+-]\d{2}:\d{2})$/.test(value) ? value : `${value}Z`)
}

/** A due date is a whole day, so it is stored as the last second of that day (UTC). */
export function toDueDate(day: string): string | null {
  return day === '' ? null : `${day}T23:59:59Z`
}

export function toDay(dueDate: string | null): string {
  return dueDate?.slice(0, 10) ?? ''
}

export function formatDueDate(dueDate: string): string {
  return parseUtc(dueDate).toLocaleDateString('es-ES', { dateStyle: 'medium', timeZone: 'UTC' })
}

export function formatCreationDate(creationDate: string): string {
  return parseUtc(creationDate).toLocaleString('es-ES', { dateStyle: 'medium', timeStyle: 'short' })
}
