FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY global.json .
COPY src/api/api.csproj src/api/
RUN dotnet restore src/api
COPY src/api src/api
RUN dotnet publish src/api -c Release -o /out

# Gera o executável que aplica as migrations (só é usado pelo docker-compose.prod.yml)
FROM build AS bundle
# mesma versão do EntityFrameworkCore.Design no api.csproj
RUN dotnet tool install dotnet-ef --version 10.0.16 --tool-path /tools
# o ef executa o Program.cs para achar o DbContext; esta conexão nunca é aberta
RUN ConnectionStrings__Default="Host=build" \
    /tools/dotnet-ef migrations bundle --project src/api --configuration Release -o /efbundle

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrate
WORKDIR /app
# o bundle também lê os appsettings
COPY --from=build /out .
COPY --from=bundle /efbundle .
USER $APP_UID
ENTRYPOINT [ "./efbundle" ]

# Último estágio = o padrão do "docker build"
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
# chaves que assinam os tokens de login; a pasta precisa existir com o dono certo para o volume herdar
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R $APP_UID /home/app/.aspnet
USER $APP_UID
ENTRYPOINT [ "dotnet", "api.dll" ]
