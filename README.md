# Acme.BookStore

## About this solution

This is a layered startup solution based on [Domain Driven Design (DDD)](https://docs.abp.io/en/abp/latest/Domain-Driven-Design) practises. All the fundamental ABP modules are already installed. Check the [Application Startup Template](https://abp.io/docs/latest/startup-templates/application/index) documentation for more info.

### Pre-requirements

* [.NET 10 SDK (10.0.100 or newer)](https://dotnet.microsoft.com/download/dotnet)
* [Node v18 or 20](https://nodejs.org/en)

### Run it with Docker (one command)

Needs Docker with Compose v2 and about 3 GB of free memory (SQL Server takes 2 GB).

```bash
scripts/init-env.sh              # once: creates .env with random secrets (git-ignored)
docker compose up --build        # SQL Server -> DbMigrator (migrations + seed) -> HttpApi.Host
```

* Order and health: `db` (healthcheck) -> `certgen` (creates the OpenIddict certificate once) -> `migrator` (applies the EF migrations, seeds, exits) -> `api` (healthcheck on `/health/ready`). The first start of SQL Server can take several minutes on a slow disk (it upgrades its system databases before it accepts logins); later starts take seconds.
* API and Swagger: <http://localhost:3051/swagger> (change the host port with `API_PORT`). OpenAPI JSON: `/swagger/v1/swagger.json`. Probes: `/health/live` (process) and `/health/ready` (process + database).
* Sign in with the users the seed created (passwords are the values in your `.env`): `admin` (`admin@example.com`, `Seed__AdminPassword`) and the read-only `reader` (`reader@example.com`, `Seed__ReaderPassword`). The OpenIddict password flow: `POST /connect/token` with `grant_type=password`, `client_id=BookStore_App`, `scope=BookStore`.
* Demo data: 12 invented authors and 35 invented books of several types, loaded when `Seed__DemoData=true` (set in `.env.example` for local use). **Never expose a stack seeded with demo data.** With `Seed__DemoData` off (the default of the images) only the administrator and the OpenIddict clients are created.
* Several stacks on one machine: `COMPOSE_PROJECT_NAME=bookstore-<name> API_PORT=<free port> docker compose up`. Stop and delete the data with `docker compose down -v`.
* The images are built from `src/Acme.BookStore.HttpApi.Host/Dockerfile` and `src/Acme.BookStore.DbMigrator/Dockerfile` (build context: the repository root; non-root user, pinned base images).
* The API listens on plain HTTP inside the compose network for local use. Put TLS in front of it and set `AuthServer__RequireHttpsMetadata=true` for anything else.
* `.env` must come from `scripts/init-env.sh`: a plain copy of `.env.example` is rejected on purpose, because every `change-me-...` placeholder makes the services refuse to start.
* Multi-tenancy: a tenant's administrator is created from the same `Seed__AdminPassword` (unless the tenant is created with its own password). The API logs an error and skips the tenant database setup when it is not set, so keep `Seed__AdminPassword` configured on the API container as well if you create tenants.

### Published images

Every merge to `master` publishes two images to GitHub Container Registry (built once, with provenance and an SBOM; `latest` moves only after Trivy scanned the pushed digest):

| Image | Contents |
|---|---|
| `ghcr.io/tamer196/bookstore` | HttpApi.Host (API and auth server), port 8080 |
| `ghcr.io/tamer196/bookstore-migrator` | DbMigrator: applies migrations, seeds, exits |

Tags: `sha-<short commit>` (pin this one) and `latest`. Run them with the same environment variables as in the table below and a SQL Server of your own; the migrator must complete before the API starts.

### Authors and books API

| Endpoint | Permission | Notes |
|---|---|---|
| `GET /api/app/author` | `BookStore.Authors` | Paged (`skipCount`, `maxResultCount`), `filter` on the name, `sorting` = `name` or `birthDate` (+ ` desc`); `totalCount` is the filtered count. Any other sorting falls back to the name. |
| `GET /api/app/author/{id}` | `BookStore.Authors` | |
| `POST /api/app/author` | `BookStore.Authors.Create` | `name` (required, up to 64), `birthDate` (required), `shortBio` (optional, up to 512). |
| `PUT /api/app/author/{id}` | `BookStore.Authors.Edit` | Same body. |
| `DELETE /api/app/author/{id}` | `BookStore.Authors.Delete` | Refused while the author still has books. |
| `GET /api/app/book/author-lookup` | | Id and name of every author, for the book form's author picker. |

Domain rule violations answer **409 Conflict** with ABP's error body (`error.code`, localized `error.message`, `error.data`):

* `BookStore:00001`: an author with this name already exists (`data.name`).
* `BookStore:00002`: the author still has books and cannot be deleted (`data.name`, `data.bookCount`, `data.titles` = up to five titles).

The seeded `reader` role gets the view permissions of Books and Authors only. Endpoint authorization for the Books service is PORT-37.

### Configuration

No secret and no connection string is stored in the repository. Everything comes from environment variables (see `.env.example`):

| Variable | Used by | Meaning |
|---|---|---|
| `ConnectionStrings__Default` | API, DbMigrator | SQL Server connection string (compose builds it from `MSSQL_SA_PASSWORD`). Required outside `Development`. |
| `StringEncryption__DefaultPassPhrase` | API | ABP string encryption. Required outside `Development`. |
| `OpenIddict__CertificatePassPhrase` | API | Passphrase of `openiddict.pfx`. Required outside `Development`. |
| `OpenIddict__CertificatePath` | API | Path of `openiddict.pfx` (default `openiddict.pfx` in the app folder). |
| `Seed__AdminPassword` | DbMigrator | Password of the administrator. Required, no default. |
| `Seed__AdminEmail` | DbMigrator | E-mail of the administrator (default `admin@example.com`). |
| `Seed__DemoData` | DbMigrator | `true` seeds invented authors/books and the read-only user (default `false`). |
| `Seed__ReaderPassword` | DbMigrator | Password of `reader`. Required when `Seed__DemoData=true`. |
| `App__SelfUrl`, `AuthServer__Authority`, `App__CorsOrigins`, `App__RedirectAllowedUrls` | API | Public URLs, CORS and redirects. |

* **Fail closed:** the API and the DbMigrator refuse to start, with an error naming the variable (never the value), when a required value is missing, empty or still a `change-me-...` placeholder.
* Without Docker: set the variables in your shell or with `dotnet user-secrets` (`cd src/Acme.BookStore.HttpApi.Host && dotnet user-secrets set "ConnectionStrings:Default" "<connection string>"`), then run the DbMigrator and the host. `dotnet ef` reads `ConnectionStrings__Default` from the environment too (`dotnet tool restore` installs the pinned `dotnet-ef`).
* In `Development` the two passphrases are optional: ABP's development certificate is used and string encryption keeps ABP's built-in default.
* The passphrases that were committed to this repository earlier are public for good. Do not use them anywhere.

### Tests

```bash
docker compose -f compose.test.yaml run --rm tests          # restore, build (NuGet audit) and every test project
docker compose -f compose.test.yaml run --rm fail-closed    # the host refuses to start without valid secrets
```

CI additionally runs the migrations on a real SQL Server (`Database (SQL Server)`: old schema + revoked OpenIddict rows -> DbMigrator -> assertions, twice), starts the whole compose stack and smoke-tests it (`Docker stack`), and scans the repository and both images with Trivy (`Security scan`).

### Before running the application (without Docker)

* Run `abp install-libs` command on your solution folder to install client-side package dependencies. This step is automatically done when you create a new solution, if you didn't especially disabled it. However, you should run it yourself if you have first cloned this solution from your source control, or added a new client-side package dependency to your solution.
* Run `Acme.BookStore.DbMigrator` to create the initial database. This step is also automatically done when you create a new solution, if you didn't especially disabled it. This should be done in the first run. It is also needed if a new database migration is added to the solution later.

#### Generating a Signing Certificate

In the production environment, you need to use a production signing certificate. ABP Framework sets up signing and encryption certificates in your application and expects an `openiddict.pfx` file in your application.

To generate a signing certificate, you can use the following command:

```bash
dotnet dev-certs https -v -ep openiddict.pfx -p "$OpenIddict__CertificatePassPhrase"
```

> `docker compose` generates this certificate for you on first start. Otherwise generate your own random passphrase and export it as `OpenIddict__CertificatePassPhrase` (see [Secrets](#secrets)). Never commit the passphrase or the `.pfx` file, and never reuse a value that was ever committed to this repository.

It is recommended to use **two** RSA certificates, distinct from the certificate(s) used for HTTPS: one for encryption, one for signing.

For more information, please refer to: https://documentation.openiddict.com/configuration/encryption-and-signing-credentials.html#registering-a-certificate-recommended-for-production-ready-scenarios

> Also, see the [Configuring OpenIddict](https://docs.abp.io/en/abp/latest/Deployment/Configuring-OpenIddict#production-environment) documentation for more information.

### Solution structure

This is a layered monolith application that consists of the following applications:

* `Acme.BookStore.DbMigrator`: A console application which applies the migrations and also seeds the initial data. It is useful on development as well as on production environment.
** `Acme.BookStore.HttpApi.Host`: ASP.NET Core API application that is used to expose the APIs to the clients.
* `angular`: Angular application.

## Deploying the application

Deploying an ABP application is not different than deploying any .NET or ASP.NET Core application. However, there are some topics that you should care about when you are deploying your applications. You can check ABP's [Deployment documentation](https://docs.abp.io/en/abp/latest/Deployment/Index) and ABP Commercial's [Deployment documentation](https://abp.io/docs/latest/startup-templates/application/deployment?UI=MVC&DB=EF&Tiered=No) before deploying your application.

### Additional resources

You can see the following resources to learn more about your solution and the ABP Framework:

* [Web Application Development Tutorial](https://abp.io/docs/latest/tutorials/book-store/part-1)
* [Application Startup Template](https://abp.io/docs/latest/startup-templates/application/index)
