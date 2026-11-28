# Retail Order Management & Cloud DevOps Platform

Interview demonstration project: a small order API with persistent storage, automated verification, infrastructure planning and observability. No real customer data is needed.

## Quick start (Windows, macOS or Linux)
Install Docker with Compose, Git, Python 3 and optionally .NET 10 SDK and Terraform. From this directory:

```sh
docker compose up -d --build
docker compose ps
python3 scripts/smoke.py
python3 scripts/generate-traffic.py
```
On Windows use `py` instead of `python3` if needed. Open Swagger at http://localhost:8080/swagger, Prometheus at http://localhost:9090/targets and Grafana at http://localhost:3000 (admin / local-demo-only). Select Dashboards > Retail API. Allow a minute for rate metrics. Use `docker compose logs api db` to diagnose startup. Stop with `docker compose down`; adding `-v` deletes order data.

## Architecture
API -> application storage interface -> EF Core/PostgreSQL; domain owns validation and status transitions. Prometheus scrapes /metrics; Grafana queries Prometheus. CI builds the API image, runs domain tests and HTTP smoke tests against PostgreSQL, and validates Terraform. Local ports bind to loopback only. Order listing is capped at 100; completed/cancelled orders cannot be changed or deleted. Status concurrency token prevents conflicting transitions.

## Tests
`dotnet test tests/Retail.UnitTests -c Release` checks domain rules. `python3 scripts/smoke.py` checks real HTTP and database-backed behavior. CI runs both. Tests have not been executed in the authoring environment (no .NET SDK or Docker).

## Terraform (optional Azure foundation)
Install Azure CLI and Terraform. Run `az login`, select your subscription, set `ARM_SUBSCRIPTION_ID` to its ID. From terraform/ run:

```sh
terraform init
terraform fmt
terraform validate
terraform plan -var="prefix=retaildemo12345"
```
Choose a globally unique lowercase alphanumeric prefix for ACR. The foundation provisions resource group, ACR, Log Analytics, Container Apps environment and managed identity with pull permissions. Apply only with permission and a budget; destroy after testing. This is deliberately a foundation, not a complete Azure application deployment: cloud PostgreSQL, Key Vault, app revision, remote state and deployment workflow remain future work. No cloud apply is required for the interview. State is local; never commit it.

## GitHub
Create an empty repository and run `git remote add origin <your-repository-url>` then `git push -u origin main`. Review the CI run. The included history reflects generated implementation stages; do not present it as your own historical work. Make genuine changes and commits as you test and understand the project.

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
