import { useEffect, type ReactNode } from 'react'
import { IconeFechar } from './Icones.tsx'

interface Props {
  sobretitulo: string
  titulo: string
  descricao: string
  aoFechar: () => void
  children: ReactNode
}

export default function Modal({ sobretitulo, titulo, descricao, aoFechar, children }: Props) {
  useEffect(() => {
    const aoTeclar = (e: KeyboardEvent) => e.key === 'Escape' && aoFechar()
    window.addEventListener('keydown', aoTeclar)
    return () => window.removeEventListener('keydown', aoTeclar)
  }, [aoFechar])

  return (
    <div className="modal-fundo" onMouseDown={(e) => e.target === e.currentTarget && aoFechar()}>
      <section className="modal" role="dialog" aria-modal="true" aria-label={titulo}>
        <div className="modal-cabecalho">
          <div>
            <p className="sobretitulo">{sobretitulo}</p>
            <h2>{titulo}</h2>
          </div>
          <button type="button" className="botao botao-icone" onClick={aoFechar} aria-label="Fechar">
            <IconeFechar width={16} height={16} />
          </button>
        </div>
        <p className="modal-descricao">{descricao}</p>
        {children}
      </section>
    </div>
  )
}
