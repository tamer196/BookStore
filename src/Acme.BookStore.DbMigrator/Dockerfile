# syntax=docker/dockerfile:1
# DbMigrator: applies EF migrations, seeds OpenIddict clients and (optionally) demo data, then exits.
# Build from the repository root:
#   docker build -f src/Acme.BookStore.DbMigrator/Dockerfile -t bookstore-migrator .
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
WORKDIR /src
COPY global.json NuGet.Config common.props ./
COPY src/Acme.BookStore.Application.Contracts/*.csproj src/Acme.BookStore.Application.Contracts/
COPY src/Acme.BookStore.Domain/*.csproj src/Acme.BookStore.Domain/
COPY src/Acme.BookStore.Domain.Shared/*.csproj src/Acme.BookStore.Domain.Shared/
COPY src/Acme.BookStore.EntityFrameworkCore/*.csproj src/Acme.BookStore.EntityFrameworkCore/
COPY src/Acme.BookStore.DbMigrator/*.csproj src/Acme.BookStore.DbMigrator/
RUN dotnet restore src/Acme.BookStore.DbMigrator/Acme.BookStore.DbMigrator.csproj
COPY src/ src/
# appsettings.secrets.json is excluded by .dockerignore (local secrets never enter an image); the project expects the file to exist.
RUN printf '{}' > src/Acme.BookStore.DbMigrator/appsettings.secrets.json
RUN dotnet publish src/Acme.BookStore.DbMigrator/Acme.BookStore.DbMigrator.csproj \
    -c Release --no-restore -o /out -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS final
WORKDIR /app
ENV DOTNET_ENVIRONMENT=Production
COPY --from=build --chown=app:app /out ./
RUN mkdir -p /app/Logs && chown app:app /app/Logs
USER app
# A one-shot job with no listener: there is nothing to probe, and compose tracks it by its exit code.
HEALTHCHECK NONE
ENTRYPOINT ["dotnet", "Acme.BookStore.DbMigrator.dll"]
