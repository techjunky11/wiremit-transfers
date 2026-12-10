# Wiremit Transfers Service

A lightweight USD money transfer service built with **.NET 10**, **Entity Framework Core (SQLite)**, and **Blazor Interactive Server**.

Customers can send between **$10.00** and **$1,000.00 USD** to their saved recipients with a **3% fee (minimum $2.00)**, track transfer statuses (`PENDING`, `PAID`, `FAILED`, `CANCELLED`), and cancel `PENDING` transfers.

---

## Where We Chose to Focus & Why

Within the 4–6 hour practical budget, we focused on **correct domain rules, zero-friction startup, and end-to-end usability** rather than unnecessary extra features:

* **Backend & Domain Validation (`.NET 10`, EF Core, SQLite):** Prioritized accurate fee calculation (`max($2.00, 3%)`), `$10–$1,000` transfer limits, recipient ownership checks, self-transfer prevention, and `PENDING`-only cancellation rules, verified with automated unit and integration tests.
* **Database & Traceability:** Built the relational schema (`customers`, `recipients`, `transfers`) with constraints, sample seed data, and reporting queries (`schema.sql` and `queries.sql`), while surfacing human-readable trace codes (`WRM-000001`) and server-driven customer/recipient lookups.
* **Run Anywhere (`Docker`, `docker-compose.yml`, GitHub Actions):** Configured single-command startup over HTTP for local and container simplicity, environment-variable configuration via `.env.example`, and automated CI test runs on every push.
* **Focused One-Page Blazor UI:** Created a clean single-page interface (`Home.razor`) that pulls customers, recipients, and transfers directly from the API with live fee previews, status filtering, transfer ID lookup, and one-click cancellation.

---

## Prerequisites

* [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for one-command container startup), **or**
* [.NET 10 SDK](https://dotnet.microsoft.com/download) (to run or test locally without Docker)

---

## How to Start the Service

### Option 1: Docker Compose (Recommended)

1. Copy the example environment file:
```bash
cp .env.example .env

```


2. Build and start both the API and the Blazor Web UI together in a single container:
```bash
docker compose up --build

```


3. Access the running services:
* **Blazor Web UI:** `http://localhost:8081`
* **API Base URL:** `http://localhost:8080`
* **Health Check:** `http://localhost:8080/health`



To stop the container:

```bash
docker compose down

```

*(Use `docker compose down -v` to wipe the `wiremit-data` SQLite volume and start fresh.)*

### Option 2: Run Locally with .NET CLI

Start the API in one terminal:
```bash
dotnet run --project Wiremit.Api --launch-profile http
```

Start the Blazor Web UI in a second terminal:
```bash
dotnet run --project Wiremit.Web --launch-profile http
```

---

## How to Run the Tests

Run the full xUnit unit and API integration test suite from the repository root:

```bash
dotnet test
```

---

## API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/health` | Verifies API and SQLite database connectivity |
| `GET` | `/customers` | Lists available customers |
| `GET` | `/customers/{id}/recipients` | Lists saved recipients belonging to a customer |
| `GET` | `/customers/{id}/transfers` | Lists a customer's transfers (newest first), supports `?status=` |
| `POST` | `/transfers` | Creates a `PENDING` transfer after validating customer, recipient, and amount |
| `GET` | `/transfers/{id}` | Retrieves a single transfer by ID |
| `PATCH` | `/transfers/{id}/cancel` | Cancels a `PENDING` transfer (returns `409 Conflict` if not `PENDING`) |

---

## What We Would Do Next

* **Production Database & Migrations:** Move from SQLite to PostgreSQL in production with versioned EF Core migrations and optimistic concurrency / idempotency keys on transfer creation and cancellation.
* **Security & Edge TLS:** Add authentication/authorization (so customers can only view and initiate their own transfers) and terminate HTTPS/TLS at a reverse proxy in front of the containers.
* **Observability & Expanded Testing:** Add structured request logging with correlation/trace IDs and expand integration tests to cover additional boundary conditions and concurrent cancellation attempts.