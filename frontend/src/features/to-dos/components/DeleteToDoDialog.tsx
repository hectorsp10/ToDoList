import { Dialog } from '../../../shared/components/Dialog'
import { ErrorMessage } from '../../../shared/components/ErrorMessage'
import { useDeleteToDo } from '../hooks/useToDoMutations'
import type { ToDo } from '../model/toDo'

interface DeleteToDoDialogProps {
  toDo: ToDo
  hasChildren: boolean
  onClose: () => void
}

export function DeleteToDoDialog({ toDo, hasChildren, onClose }: DeleteToDoDialogProps) {
  const deleteToDo = useDeleteToDo()

  return (
    <Dialog title="Eliminar todo" onClose={onClose}>
      <p>¿Eliminar «{toDo.title}»?</p>
      {hasChildren && <p>Sus subtodos no se eliminarán: pasarán a verse en la lista principal.</p>}
      <ErrorMessage error={deleteToDo.error} />
      <div className="dialog-actions">
        <button type="button" onClick={onClose}>
          Cancelar
        </button>
        <button
          type="button"
          className="danger"
          disabled={deleteToDo.isPending}
          onClick={() => deleteToDo.mutate(toDo.id, { onSuccess: onClose })}
        >
          Eliminar
        </button>
      </div>
    </Dialog>
  )
}
