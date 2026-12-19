# Event-Driven Microservices

[![ci](https://github.com/ozShpigel/event-driven-microservices/actions/workflows/ci.yaml/badge.svg)](https://github.com/ozShpigel/event-driven-microservices/actions/workflows/ci.yaml)
[![codeql](https://github.com/ozShpigel/event-driven-microservices/actions/workflows/codeql.yaml/badge.svg)](https://github.com/ozShpigel/event-driven-microservices/actions/workflows/codeql.yaml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

Two .NET microservices that talk through events, packaged with **Docker**, deployed with **Helm** to Kubernetes and with **Terraform** to Azure, automated end-to-end with **GitHub Actions**.

When a customer changes their name, the Customer service publishes an event. The Order service picks it up and updates that customer's orders. The services share no database and don't call each other directly.

![demo](docs/images/demo.gif)

## Architecture

```mermaid
flowchart LR
    U([Client]) --> C[Customer API]
    U --> O[Order API]
    C --> CDB[(Customer DB)]
    O --> ODB[(Order DB)]
    C -- "CustomerUpdated event" --> Q{{Message queue}}
    Q --> O
```

The same code runs in three environments:

| | Local (Docker Compose) | Kubernetes (Helm) | Azure (Terraform) |
|---|---|---|---|
| APIs | containers | Deployments + probes | App Service (containers) |
| Database | SQL Server container | SQL Server pod | Azure SQL |
| Messaging | RabbitMQ | RabbitMQ | Service Bus + Azure Function |

## Run locally

Requires Docker.

```bash
docker compose up --build -d
./scripts/demo.sh            # runs the flow shown above (needs curl + jq)
```

| | URL |
|---|---|
| Customer API | http://localhost:5001/swagger |
| Order API | http://localhost:5002/swagger |
| RabbitMQ UI | http://localhost:15672 (user / password) |

<details>
<summary>Screenshots</summary>

![Swagger](docs/images/swagger-customer-api.png)
![RabbitMQ](docs/images/rabbitmq-queues.png)

</details>

## CI/CD

```mermaid
flowchart LR
    A[Push / PR] --> T[Unit tests + coverage]
    A --> V[Terraform validate<br/>Helm lint + schema check]
    T & V --> I[Build images<br/>Trivy scan]
    T & V --> K[Deploy to Kubernetes kind<br/>health check]
    I -- main only --> R[(GitHub Container Registry)]
    R -. manual .-> Z[Terraform apply to Azure]
```

| Workflow | What it does |
|---|---|
| [`ci`](.github/workflows/ci.yaml) | Runs tests, validates the infrastructure code, builds and scans the images, smoke-tests the Helm chart on a real cluster, and pushes images on `main` |
| [`codeql`](.github/workflows/codeql.yaml) | Static security analysis of the C# code |
| [`deploy-azure`](.github/workflows/deploy-azure.yaml) | Manual `terraform apply` / `destroy` of the whole Azure environment |

## Deploy

**Kubernetes** (e.g. Minikube):

```bash
helm install demo helm/charts --set sqlserver.password='<strong-password>'
```

**Azure**: run the `deploy-azure` workflow. Terraform creates everything in one resource group (Azure SQL, Service Bus, App Service, Function App). The required secrets are listed at the top of [`deploy-azure.yaml`](.github/workflows/deploy-azure.yaml).

## Tech stack

- **Services:** .NET 10, ASP.NET Core, EF Core, CQRS (MediatR), FluentValidation, xUnit
- **Messaging & data:** RabbitMQ, Azure Service Bus, Azure Functions, SQL Server / Azure SQL
- **DevOps:** Docker, Kubernetes / Helm, Terraform, GitHub Actions, Trivy, CodeQL

## Project structure

```
CustomerApi/      Customer service (API, domain, data, messaging, tests)
OrderApi/         Order service (API, domain, data, messaging, tests)
AzureFunctions/   Service Bus listener that updates orders in Azure
helm/             Kubernetes Helm chart
terraform/        Azure infrastructure
scripts/demo.sh   End-to-end demo
```

## Credits

Based on original work by Meysam Hadeli, used under the MIT License.

## License

[MIT](LICENSE)
