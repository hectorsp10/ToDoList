import { Dialog } from '../../../shared/components/Dialog'
import { ErrorMessage } from '../../../shared/components/ErrorMessage'
import { useCreateToDo, useUpdateToDo } from '../hooks/useToDoMutations'
import { statusLabels, toDay, toDueDate, type ToDo, type ToDoStatus } from '../model/toDo'

interface ToDoFormProps {
  /** When present the form edits it; otherwise it creates a new one. */
  toDo?: ToDo
  onClose: () => void
}

export function ToDoForm({ toDo, onClose }: ToDoFormProps) {
  const createToDo = useCreateToDo()
  const updateToDo = useUpdateToDo()
  const isPending = createToDo.isPending || updateToDo.isPending

  function save(form: FormData) {
    const input = {
      title: String(form.get('title')).trim(),
      description: String(form.get('description')).trim() || null,
      dueDate: toDueDate(String(form.get('dueDate'))),
    }

    if (toDo) {
      const status = form.get('status') as ToDoStatus
      updateToDo.mutate({ ...input, id: toDo.id, status }, { onSuccess: onClose })
    } else {
      createToDo.mutate(input, { onSuccess: onClose })
    }
  }

  return (
    <Dialog title={toDo ? 'Editar todo' : 'Nuevo todo'} onClose={onClose}>
      <form
        onSubmit={(event) => {
          event.preventDefault()
          save(new FormData(event.currentTarget))
        }}
      >
        <label>
          Título
          <input name="title" defaultValue={toDo?.title} required maxLength={200} />
        </label>
        <label>
          Descripción
          <textarea
            name="description"
            defaultValue={toDo?.description ?? ''}
            rows={4}
            maxLength={1000}
          />
        </label>
        <div className="form-row">
          <label>
            Fecha límite
            <input name="dueDate" type="date" defaultValue={toDay(toDo?.dueDate ?? null)} />
          </label>
          {toDo && (
            <label>
              Estado
              <select name="status" defaultValue={toDo.status}>
                {Object.entries(statusLabels).map(([status, label]) => (
                  <option key={status} value={status}>
                    {label}
                  </option>
                ))}
              </select>
            </label>
          )}
        </div>
        <ErrorMessage error={createToDo.error ?? updateToDo.error} />
        <div className="dialog-actions">
          <button type="button" onClick={onClose}>
            Cancelar
          </button>
          <button type="submit" className="primary" disabled={isPending}>
            {isPending ? 'Guardando…' : 'Guardar'}
          </button>
        </div>
      </form>
    </Dialog>
  )
}
