FROM node:24 AS build
WORKDIR /web
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
# o Vite grava a URL dentro do JS na hora do build; mudar depois, no container, não tem efeito
ARG VITE_API_URL=/api
ARG VITE_GOOGLE_CLIENT_ID=
RUN VITE_API_URL=$VITE_API_URL VITE_GOOGLE_CLIENT_ID=$VITE_GOOGLE_CLIENT_ID npm run build

FROM caddy:2-alpine
COPY Caddyfile /etc/caddy/Caddyfile
COPY --from=build /web/dist /srv
