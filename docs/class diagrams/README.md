# Class diagrams

Architecture and class-layer diagrams live in [architecture.md](../architecture.md).

That document covers:

- Bounded-context topology (gateway → services → Postgres/RabbitMQ/Keycloak)
- Booking confirmation sequence (outbox → RabbitMQ → consumers)
- Per-service Clean Architecture layering (`Api` / `Application` / `Domain` / `Infrastructure` + `BuildingBlocks`)
