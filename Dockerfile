FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY global.json .
COPY src/api/api.csproj src/api/
RUN dotnet restore src/api
COPY src/api src/api
RUN dotnet publish src/api -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT [ "dotnet", "api.dll" ]