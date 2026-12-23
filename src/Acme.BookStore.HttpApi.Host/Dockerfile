# syntax=docker/dockerfile:1
# HttpApi.Host (API + OpenIddict auth server). Build from the repository root:
#   docker build -f src/Acme.BookStore.HttpApi.Host/Dockerfile -t bookstore-api .

# --- client libraries (ABP "install-libs": the login pages need wwwroot/libs) ---
FROM node:24.23.0-bookworm-slim AS node
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS libs
COPY --from=node /usr/local /usr/local
COPY --from=node /opt /opt
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 PATH="$PATH:/root/.dotnet/tools"
RUN dotnet tool install -g Volo.Abp.Studio.Cli --version 3.1.6
WORKDIR /app
COPY src/Acme.BookStore.HttpApi.Host/package.json src/Acme.BookStore.HttpApi.Host/yarn.lock \
     src/Acme.BookStore.HttpApi.Host/abp.resourcemapping.js src/Acme.BookStore.HttpApi.Host/Acme.BookStore.HttpApi.Host.csproj ./
# no install scripts (ADR-013): the lockfile is installed first, then ABP copies the files it needs into wwwroot/libs
RUN yarn install --frozen-lockfile --ignore-scripts && abp install-libs

# --- build and publish ---
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
WORKDIR /src
COPY global.json NuGet.Config common.props ./
# project files first: the restore layer is cached until a dependency changes
COPY src/Acme.BookStore.Application/*.csproj src/Acme.BookStore.Application/
COPY src/Acme.BookStore.Application.Contracts/*.csproj src/Acme.BookStore.Application.Contracts/
COPY src/Acme.BookStore.Domain/*.csproj src/Acme.BookStore.Domain/
COPY src/Acme.BookStore.Domain.Shared/*.csproj src/Acme.BookStore.Domain.Shared/
COPY src/Acme.BookStore.EntityFrameworkCore/*.csproj src/Acme.BookStore.EntityFrameworkCore/
COPY src/Acme.BookStore.HttpApi/*.csproj src/Acme.BookStore.HttpApi/
COPY src/Acme.BookStore.HttpApi.Host/*.csproj src/Acme.BookStore.HttpApi.Host/
RUN dotnet restore src/Acme.BookStore.HttpApi.Host/Acme.BookStore.HttpApi.Host.csproj
COPY src/ src/
COPY --from=libs /app/wwwroot/libs src/Acme.BookStore.HttpApi.Host/wwwroot/libs
RUN dotnet publish src/Acme.BookStore.HttpApi.Host/Acme.BookStore.HttpApi.Host.csproj \
    -c Release --no-restore -o /out -p:UseAppHost=false

# --- runtime: non-root, port 8080 ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_gcServer=0
COPY --from=build --chown=app:app /out ./
RUN mkdir -p /app/Logs && chown app:app /app/Logs
USER app
EXPOSE 8080
HEALTHCHECK --interval=15s --timeout=5s --start-period=60s --retries=5 \
  CMD ["bash", "-c", "exec 3<>/dev/tcp/127.0.0.1/8080 && printf 'GET /health/live HTTP/1.0\r\n\r\n' >&3 && head -n1 <&3 | grep -q ' 200 '"]
ENTRYPOINT ["dotnet", "Acme.BookStore.HttpApi.Host.dll"]
