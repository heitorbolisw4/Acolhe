# Deploy na VPS

O Caddy (no host) serve o front e encaminha `/api` para a API. A API e o Postgres rodam no Docker.

Pré-requisitos: Docker com o plugin compose, DNS de `acolhe.heitorboli.io` apontando para a VPS e portas 80 e 443 liberadas.

## 1. Primeira vez

```bash
sudo git clone https://github.com/heitorbolisw4/Acolhe.git /opt/acolhe
sudo chown -R $USER /opt/acolhe
cd /opt/acolhe
(umask 077; echo "DB_PASSWORD=$(openssl rand -hex 32)" > .env)
```

A senha só vale na criação do banco. Trocar o `.env` depois não troca a senha no Postgres.

## 2. API e banco

```bash
docker compose -f docker-compose.prod.yml up -d --build
```

O serviço `migrate` aplica as migrations pendentes e termina. A API só sobe se ele der certo.

## 3. Front

O build roda num container, então a VPS não precisa de Node:

```bash
docker run --rm -v "$PWD/src/web:/web" -w /web -e VITE_API_URL=/api node:24 sh -c "npm ci && npm run build"
sudo mkdir -p /srv/acolhe
sudo cp -rT src/web/dist /srv/acolhe
```

## 4. Caddy

Adicione ao `/etc/caddy/Caddyfile`:

```caddyfile
acolhe.heitorboli.io {
	encode zstd gzip

	# handle_path remove o /api: as rotas da API são /login, /consultas...
	handle_path /api/* {
		reverse_proxy 127.0.0.1:8080
	}

	handle {
		root * /srv/acolhe
		try_files {path} /index.html
		file_server
	}
}
```

```bash
sudo caddy validate --config /etc/caddy/Caddyfile
sudo systemctl reload caddy
```

## 5. Conferir

```bash
curl -i https://acolhe.heitorboli.io/api/psicologo/pacientes
```

O esperado é `401`: a API respondeu e pediu login.

## Atualizar

`git pull` e repita os passos 2 e 3.

## Logs e backup

```bash
docker compose -f docker-compose.prod.yml logs -f api
docker compose -f docker-compose.prod.yml logs migrate
docker compose -f docker-compose.prod.yml exec -T db pg_dump -U acolhe acolhedb > acolhe-$(date +%F).sql
```

Nunca use `down -v` em produção: ele apaga o banco.
