# Deploy na VPS

Tudo roda no Docker. O Caddy fica em outro compose e acha a API e o front pela rede externa `edge`. O Postgres fica só na rede interna.

Pré-requisitos: Docker com o plugin compose, o container do Caddy na rede `edge`, DNS de `acolhe.heitorboli.io` apontando para a VPS e portas 80 e 443 liberadas.

## 1. Primeira vez

```bash
sudo git clone https://github.com/heitorbolisw4/Acolhe.git /opt/acolhe
sudo chown -R $USER /opt/acolhe
cd /opt/acolhe
(umask 077; echo "DB_PASSWORD=$(openssl rand -hex 32)" > .env)
```

Coloque também o Client ID do Google no `.env` (`CLIENT_ID=...`). A client secret não é usada.

A senha só vale na criação do banco. Trocar o `.env` depois não troca a senha no Postgres.

## 2. Subir

```bash
docker network inspect edge >/dev/null || docker network create edge
docker compose -f docker-compose.prod.yml up -d --build --remove-orphans
```

O serviço `migrate` aplica as migrations pendentes e termina. A API só sobe se ele der certo.

O front é buildado dentro da imagem, então a VPS não precisa de Node.

## 3. Caddy

No Caddyfile do container do Caddy:

```caddyfile
acolhe.heitorboli.io {
	encode zstd gzip

	# handle_path remove o /api: as rotas da API são /login, /consultas...
	handle_path /api/* {
		reverse_proxy acolhe-api:8080
	}

	handle {
		reverse_proxy acolhe-web:80
	}
}
```

```bash
docker exec edge-caddy-1 caddy validate --config /etc/caddy/Caddyfile
docker exec edge-caddy-1 caddy reload --config /etc/caddy/Caddyfile
```

## 4. Conferir

```bash
curl -i https://acolhe.heitorboli.io/api/psicologo/pacientes
```

O esperado é `401`: a API respondeu e pediu login.

## Atualizar

`git pull` e repita o passo 2.

## Logs e backup

```bash
docker compose -f docker-compose.prod.yml logs -f acolhe-api
docker compose -f docker-compose.prod.yml logs migrate
docker compose -f docker-compose.prod.yml exec -T db pg_dump -U acolhe acolhedb > acolhe-$(date +%F).sql
```

Nunca use `down -v` em produção: ele apaga o banco.
