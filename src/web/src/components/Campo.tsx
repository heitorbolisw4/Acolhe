import type { ReactNode } from 'react'
import { IconeAlerta } from './Icones.tsx'

// Rótulo, controle e a mensagem de erro do campo (quando houver).
export default function Campo({
  rotulo,
  erro,
  children,
}: {
  rotulo: string
  erro?: string
  children: ReactNode
}) {
  return (
    <label className={erro ? 'campo campo-invalido' : 'campo'}>
      <span>{rotulo}</span>
      {children}
      {erro && (
        <span className="campo-erro">
          <IconeAlerta width={15} height={15} /> {erro}
        </span>
      )}
    </label>
  )
}
