import { useEffect, useRef, useState } from 'react'
import { definirAoReceberCredencial, desenharBotaoGoogle, googleConfigurado } from '../google.ts'

export default function BotaoGoogle({
  aoReceberCredencial,
}: {
  aoReceberCredencial: (credencial: string) => void
}) {
  const alvo = useRef<HTMLDivElement>(null)
  const [falhou, setFalhou] = useState(false)

  useEffect(() => definirAoReceberCredencial(aoReceberCredencial), [aoReceberCredencial])

  useEffect(() => {
    if (googleConfigurado && alvo.current)
      desenharBotaoGoogle(alvo.current).catch(() => setFalhou(true))
  }, [])

  // sem Client ID ou com o Google bloqueado, sobra o login por senha
  if (!googleConfigurado || falhou) return null

  return (
    <>
      <p className="acesso-ou">ou</p>
      <div ref={alvo} className="acesso-google" />
    </>
  )
}
