# Bus Ticketing System — Enterprise Application

Event-driven .NET microservices backend: booking, trips, bus providers, payments, passengers, notifications, disputes, and ratings. YARP gateway, PostgreSQL (DB per service), RabbitMQ outbox/inbox, Keycloak JWT auth.

## Quick start (Docker)

```bash
cp .env.example .env
docker compose up --build
```

| Service | URL |
|---------|-----|
| API Gateway | http://localhost:8000 |
| Keycloak | http://localhost:8080 |
| RabbitMQ UI | http://localhost:15673 |
| Postgres | localhost:5433 |

Demo users: `admin`/`admin`, `passenger`/`passenger`, `provider`/`provider`.

## Deploy (Render)

See [docs/render-deploy.md](docs/render-deploy.md). Blueprint: [`render.yaml`](render.yaml).

Requires a paid Render workspace (private services) and a CloudAMQP RabbitMQ instance.

## Docs

- [Architecture](docs/architecture.md)
- [Frontend integration](docs/frontend-integration.md)
- [Render deploy](docs/render-deploy.md)
