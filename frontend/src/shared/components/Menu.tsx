import { useId } from 'react'

export interface MenuItem {
  label: string
  onSelect: () => void
  /** When present the option is disabled and this text explains why. */
  disabledReason?: string | null
}

interface MenuProps {
  label: string
  items: MenuItem[]
}

/** Uses the native popover, so the browser closes it on Escape or when clicking outside. */
export function Menu({ label, items }: MenuProps) {
  const menuId = useId()

  return (
    <>
      <button type="button" className="menu-button" aria-label={label} popoverTarget={menuId}>
        ⋮
      </button>
      <ul id={menuId} className="menu" popover="auto">
        {items.map((item) => (
          <li key={item.label}>
            <button
              type="button"
              disabled={Boolean(item.disabledReason)}
              popoverTarget={menuId}
              popoverTargetAction="hide"
              onClick={item.onSelect}
            >
              {item.label}
              {item.disabledReason && <small>{item.disabledReason}</small>}
            </button>
          </li>
        ))}
      </ul>
    </>
  )
}
