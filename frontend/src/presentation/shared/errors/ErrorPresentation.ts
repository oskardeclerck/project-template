export interface ErrorPresentation {
  title: string
  message: string
  fieldErrors: Record<string, string[]>
  generalErrors: string[]
  traceId?: string
}
