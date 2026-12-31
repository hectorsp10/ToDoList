import { useState } from 'react'
import { ErrorMessage } from '../../../shared/components/ErrorMessage'
import { useToDos } from '../hooks/useToDos'
import { ToDoForm } from './ToDoForm'
import { ToDoItem } from './ToDoItem'

export function ToDoList() {
  const { data: toDos, error, isPending, refetch } = useToDos()
  const [isCreating, setIsCreating] = useState(false)

  return (
    <main>
      <header>
        <h1>Mis todos</h1>
        <button type="button" className="primary" onClick={() => setIsCreating(true)}>
          Nuevo todo
        </button>
      </header>

      {isPending && <p role="status">Cargando…</p>}
      {error && (
        <>
          <ErrorMessage error={error} />
          <button type="button" onClick={() => void refetch()}>
            Reintentar
          </button>
        </>
      )}
      {toDos?.length === 0 && <p className="muted">No hay ningún todo. Crea el primero.</p>}
      <ul className="to-dos">
        {toDos?.map(({ children, ...toDo }) => (
          <ToDoItem key={toDo.id} toDo={toDo} subToDos={children} />
        ))}
      </ul>

      {isCreating && <ToDoForm onClose={() => setIsCreating(false)} />}
    </main>
  )
}
