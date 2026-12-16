import { useState, type InputHTMLAttributes } from 'react'
import { IconeOlho, IconeOlhoFechado } from './Icones.tsx'

type Props = Omit<InputHTMLAttributes<HTMLInputElement>, 'type'>

// Campo de senha com o botão de mostrar/ocultar.
export default function CampoSenha(props: Props) {
  const [visivel, setVisivel] = useState(false)

  return (
    <span className="campo-senha">
      <input {...props} type={visivel ? 'text' : 'password'} />
      <button
        type="button"
        className="campo-senha-botao"
        onClick={() => setVisivel((v) => !v)}
        aria-label={visivel ? 'Ocultar senha' : 'Mostrar senha'}
      >
        {visivel ? <IconeOlhoFechado /> : <IconeOlho />}
      </button>
    </span>
  )
}
