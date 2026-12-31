import { useState } from 'react'
import { Menu, type MenuItem } from '../../../shared/components/Menu'
import {
  formatDueDate,
  getSplitBlocker,
  isOverdue,
  statusLabels,
  type ToDo,
} from '../model/toDo'
import { DeleteToDoDialog } from './DeleteToDoDialog'
import { SubToDoProposals } from './SubToDoProposals'
import { ToDoForm } from './ToDoForm'

interface ToDoItemProps {
  toDo: ToDo
  subToDos?: ToDo[]
}

export function ToDoItem({ toDo, subToDos = [] }: ToDoItemProps) {
  const [openDialog, setOpenDialog] = useState<'edit' | 'delete' | 'split' | null>(null)
  const [isExpanded, setIsExpanded] = useState(true)

  const closeDialog = () => setOpenDialog(null)
  const isActive = toDo.status === 'NotStarted' || toDo.status === 'InProgress'
  const finishedCount = subToDos.filter(({ status }) => status === 'Finished').length

  const menuItems: MenuItem[] = [
    { label: 'Editar', onSelect: () => setOpenDialog('edit') },
    { label: 'Eliminar', onSelect: () => setOpenDialog('delete') },
  ]
  if (toDo.toDoParentId === null) {
    menuItems.push({
      label: 'Dividir',
      onSelect: () => setOpenDialog('split'),
      disabledReason: getSplitBlocker(toDo),
    })
  }

  return (
    <li className="to-do">
      <article>
        <div className={isActive ? 'to-do-header' : 'to-do-header closed'}>
          <div className="to-do-content">
            <h3>{toDo.title}</h3>
            {toDo.description && <p>{toDo.description}</p>}
            <div className="to-do-meta">
              <span className={`status status-${toDo.status}`}>{statusLabels[toDo.status]}</span>
              {toDo.dueDate && (
                <span className={isActive && isOverdue(toDo) ? 'overdue' : undefined}>
                  Vence el {formatDueDate(toDo.dueDate)}
                </span>
              )}
            </div>
          </div>
          <Menu label={`Opciones de «${toDo.title}»`} items={menuItems} />
        </div>

        {subToDos.length > 0 && (
          <>
            <button
              type="button"
              className="toggle"
              aria-expanded={isExpanded}
              onClick={() => setIsExpanded(!isExpanded)}
            >
              {isExpanded ? '▾' : '▸'} Subtodos: {finishedCount} de {subToDos.length} terminados
            </button>
            {isExpanded && (
              <ul className="sub-to-dos">
                {subToDos.map((subToDo) => (
                  <ToDoItem key={subToDo.id} toDo={subToDo} />
                ))}
              </ul>
            )}
          </>
        )}
      </article>

      {openDialog === 'edit' && <ToDoForm toDo={toDo} onClose={closeDialog} />}
      {openDialog === 'delete' && (
        <DeleteToDoDialog toDo={toDo} hasChildren={subToDos.length > 0} onClose={closeDialog} />
      )}
      {openDialog === 'split' && <SubToDoProposals toDo={toDo} onClose={closeDialog} />}
    </li>
  )
}
