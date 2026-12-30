import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { ToDoList } from './features/to-dos/components/ToDoList'

const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: 1 } },
})

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <ToDoList />
    </QueryClientProvider>
  )
}
