import { Dialog } from '../../../shared/components/Dialog'
import { ErrorMessage } from '../../../shared/components/ErrorMessage'
import type { SubToDoProposal } from '../api/toDosApi'
import { useProposeSubToDos } from '../hooks/useProposeSubToDos'
import { useCreateSubToDo } from '../hooks/useToDoMutations'
import type { ToDo } from '../model/toDo'

interface SubToDoProposalsProps {
  toDo: ToDo
  onClose: () => void
}

export function SubToDoProposals({ toDo, onClose }: SubToDoProposalsProps) {
  const { data: proposals, error, isFetching, refetch } = useProposeSubToDos(toDo.id)

  return (
    <Dialog title="Dividir en subtodos" onClose={onClose}>
      <p className="muted">{toDo.title}</p>

      {isFetching && (
        <p className="loading" role="status">
          Cargando… La IA puede tardar unos minutos.
        </p>
      )}
      {!isFetching && error && (
        <div className="proposals-error">
          <ErrorMessage error={error} />
          <button type="button" onClick={() => void refetch()}>
            Reintentar
          </button>
        </div>
      )}
      {proposals && (
        <ul className="proposals">
          {proposals.map((proposal, index) => (
            // The list never changes once loaded, so the index is a stable key.
            <ProposalItem key={index} proposal={proposal} />
          ))}
        </ul>
      )}

      <div className="dialog-actions">
        <button type="button" onClick={onClose}>
          {isFetching ? 'Cancelar' : 'Cerrar'}
        </button>
      </div>
    </Dialog>
  )
}

/** Each proposal has its own mutation, so its state and error do not affect the others. */
function ProposalItem({ proposal }: { proposal: SubToDoProposal }) {
  const { mutate, isPending, isSuccess, error } = useCreateSubToDo()

  function add() {
    mutate({
      title: proposal.title,
      description: proposal.description,
      toDoParentId: proposal.parentId,
    })
  }

  return (
    <li>
      <div className="proposal-content">
        <h3>{proposal.title}</h3>
        {proposal.description && <p>{proposal.description}</p>}
        <ErrorMessage error={error} />
      </div>
      <button type="button" onClick={add} disabled={isPending || isSuccess}>
        {isSuccess ? 'Añadido' : isPending ? 'Añadiendo…' : 'Añadir'}
      </button>
    </li>
  )
}
