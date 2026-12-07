# Retail Order Management & Cloud DevOps Platform

Interview demonstration project: a small order API with persistent storage, automated verification, infrastructure planning and observability. It shows a service lifecycle end to end without pretending to be a production retail platform. No real customer data is needed.

## Quick start (Windows, macOS or Linux)
Install Docker with Compose, Git and Python 3. On Windows, start Docker Desktop before running the commands. The .NET 10 SDK and Terraform are optional for local checks. From this directory:

```sh
docker info
docker compose up -d --build
docker compose ps
py scripts/smoke.py
py scripts/generate-traffic.py
```
On macOS or Linux, use `python3` instead of `py`. Open Swagger at http://localhost:8080/swagger, Prometheus at http://localhost:9090/targets and Grafana at http://localhost:3000 (admin / local-demo-only). Select Dashboards > Retail API. Allow a minute for rate metrics. Use `docker compose logs api db` to diagnose startup. Stop with `docker compose down`; adding `-v` deletes order data.

## Project structure

```text
src/
  Retail.Api/             HTTP endpoints, dependency setup and Swagger
  Retail.Application/     Order storage interface
  Retail.Domain/          Order model and business rules
  Retail.Infrastructure/  EF Core and PostgreSQL implementation
tests/
  Retail.UnitTests/       Domain unit tests
scripts/                  HTTP smoke test and traffic generator
monitoring/               Prometheus and Grafana configuration/dashboard
terraform/                Azure infrastructure foundation
  main.tf                 Azure resource definitions
  .terraform.lock.hcl     Pinned provider selection
.github/workflows/        CI workflow
```

## Architecture
API -> application storage interface -> EF Core/PostgreSQL; domain owns validation and status transitions. Prometheus scrapes /metrics; Grafana queries Prometheus. CI builds the API image, runs domain tests and HTTP smoke tests against PostgreSQL, and validates Terraform. Local ports bind to loopback only. Order listing is capped at 100; completed/cancelled orders cannot be changed or deleted. Status concurrency token prevents conflicting transitions.

## Tests
`dotnet test tests/Retail.UnitTests -c Release` checks domain rules. Start the Compose stack before running `py scripts/smoke.py`; it checks real HTTP and database-backed behavior. The GitHub Actions workflow runs both checks and validates Terraform. Check the Actions tab for the result on the commit you plan to present.

## Terraform (optional Azure foundation)
Install Azure CLI and Terraform. Run `az login`, select your subscription, set `ARM_SUBSCRIPTION_ID` to its ID. From terraform/ run:

```sh
terraform init
terraform fmt
terraform validate
terraform plan -var="prefix=retaildemo12345"
```
Choose a globally unique lowercase alphanumeric prefix for ACR. The foundation provisions resource group, ACR, Log Analytics, Container Apps environment and managed identity with pull permissions. Apply only with permission and a budget; destroy after testing. This is deliberately a foundation, not a complete Azure application deployment: cloud PostgreSQL, Key Vault, app revision, remote state and deployment workflow remain future work. No cloud apply is required for the interview. Commit `.terraform.lock.hcl` to keep provider selection consistent; never commit Terraform state.

## GitHub and commit history

This project is public at [github.com/joydeep19/retail-devops-platform](https://github.com/joydeep19/retail-devops-platform); CI runs on pushes and pull requests. The existing history includes generated implementation stages, so do not present those commits as your own development process. Make new, focused commits only for work you have genuinely reviewed, tested and can explain. Do not rewrite the earlier history to make it appear different.

## Limitations and improvements
Demo uses EnsureCreated rather than production migrations; no authentication, TLS termination, pagination, distributed tracing, alert rules or production secret management. Grafana counters reset on process restart; scrape availability is not an end-to-end uptime SLA. Use a dedicated database readiness probe and external synthetic checks for production. Local credentials are demonstration-only. Cloud deployment and monitoring are not configured end to end. Package/image compatibility and metric names need runtime verification.

## Interview (10 minutes)
1. Minute 0–1: explain retail order problem and scope.
2. Minute 1–3: explain domain rules, dependency inversion and database persistence.
3. Minute 3–5: create an order in Swagger, complete it, try a second transition (409).
4. Minute 5–6: show Compose services and smoke checks.
5. Minute 6–7: show Grafana after generating traffic.
6. Minute 7–8: show Terraform validation/plan (prepare beforehand).
7. Minute 8–9: show Git history and CI results.
8. Minute 9–10: discuss actual challenges and improvements.

Prepare answers on Compose vs Kubernetes, optimistic concurrency, state and drift, pull identity, histogram quantiles, CI vs CD, migrations and rollback. Only claim results you have personally verified.
