# Deploy to Render (Blueprint)

This stack needs a **paid Render workspace** (private services). Free tier is not realistic.

There are **two git repos** — apply each Blueprint separately:

| Repo | Blueprint | What it deploys |
|------|-----------|-----------------|
| `enterprise-application-bus-ticketing-system` | [`render.yaml`](../render.yaml) | Postgres, Keycloak, 8 private APIs, gateway |
| `bus-ticketing-system` | [`render.yaml`](../../bus-ticketing-system/render.yaml) | Frontend (TanStack Start / Node) |

RabbitMQ is **not** on Render — use [CloudAMQP](https://www.cloudamqp.com/) (free Tiny plan).

```mermaid
flowchart LR
  Browser --> FE[bus-frontend]
  Browser --> KC[bus-keycloak]
  FE --> GW[bus-gateway]
  GW --> APIs[private_apis]
  APIs --> PG[(bus-ticketing-db)]
  APIs --> MQ[CloudAMQP]
  APIs --> KC
```

---

## 1. CloudAMQP

1. Create a free **Tiny** instance.
2. From the instance details, copy:
   - Host
   - User
   - Password
   - Vhost (often the username)
3. Use **AMQPS** port **5671** (Blueprint sets `RabbitMq__UseSsl=true`).

---

## 2. Backend Blueprint

1. Push `enterprise-application-bus-ticketing-system` to GitHub.
2. Render Dashboard → **New** → **Blueprint**.
3. Select that repo (Blueprint file: `render.yaml` at repo root).
4. When prompted for `sync: false` values, set:

| Variable | Example / notes |
|----------|-----------------|
| `KEYCLOAK_ADMIN` | `admin` |
| `KEYCLOAK_ADMIN_PASSWORD` | strong password |
| `KC_HOSTNAME` | `bus-keycloak.onrender.com` (no `https://`) — use the hostname Render assigns after first create, then update & redeploy Keycloak |
| `Keycloak__Authority` | `https://bus-keycloak.onrender.com/realms/bus-ticketing` |
| `Keycloak__ValidIssuer` | same as Authority |
| `RabbitMq__HostName` | CloudAMQP host |
| `RabbitMq__UserName` | CloudAMQP user |
| `RabbitMq__Password` | CloudAMQP password |
| `RabbitMq__VirtualHost` | CloudAMQP vhost |
| `Frontend__KeycloakAuthority` (gateway) | same as `Keycloak__Authority` |
| `Cors__AllowedOrigins__0` (gateway) | `https://bus-frontend.onrender.com` |

5. Apply the Blueprint and wait for Postgres + services.

### Create the 8 databases (one-time)

Render Postgres starts with a single database (`bus_ticketing`). Create the rest:

1. Open the database → **PSQL** / Shell, or connect with any Postgres client using the Render connection string.
2. Run [`docker/postgres-init.sql`](../docker/postgres-init.sql):

```sql
CREATE DATABASE booking_db;
CREATE DATABASE trip_db;
CREATE DATABASE busprovider_db;
CREATE DATABASE payment_db;
CREATE DATABASE passenger_db;
CREATE DATABASE notification_db;
CREATE DATABASE dispute_db;
CREATE DATABASE rating_db;
```

3. Redeploy the API private services so migrations run against the new DBs.

### Payment receipts disk

`payment-api` mounts a **1 GB persistent disk** at `/app/data/receipts` (`RECEIPT_STORAGE_PATH`). Receipt screenshots survive redeploys.

---

## 3. Frontend Blueprint

1. Push `bus-ticketing-system` to GitHub.
2. Render → **New** → **Blueprint** → that repo.
3. Set build/runtime env (also Docker build-args for Vite):

| Variable | Value |
|----------|--------|
| `VITE_API_BASE_URL` | `https://bus-gateway.onrender.com` |
| `VITE_KEYCLOAK_URL` | `https://bus-keycloak.onrender.com` |
| `VITE_KEYCLOAK_REALM` | `bus-ticketing` |
| `VITE_KEYCLOAK_CLIENT_ID` | `bus-ticketing-app` |

4. After the frontend URL is known, update gateway `Cors__AllowedOrigins__0` and redeploy **bus-gateway**.
5. Confirm Keycloak client redirects allow `https://*.onrender.com/*` (already in `keycloak/realm-export.json`). If login still fails, add the exact frontend URL in the Keycloak admin console → Clients → `bus-ticketing-app` → Valid redirect URIs.

---

## 4. Hostname chicken-and-egg

Keycloak and the frontend get hostnames only after the first deploy:

1. Deploy backend with a placeholder `KC_HOSTNAME` if needed.
2. Copy the real `bus-keycloak-….onrender.com` hostname into `KC_HOSTNAME`, `Keycloak__Authority`, `Keycloak__ValidIssuer`, gateway `Frontend__KeycloakAuthority`.
3. Redeploy Keycloak + APIs + gateway.
4. Deploy frontend with matching `VITE_*` URLs.
5. Set CORS to the real frontend URL; redeploy gateway.

---

## 5. Smoke checklist

1. Open frontend → Login works (Keycloak).
2. **provider** / **provider** → My fleet → create bus, route, **schedule**.
3. **passenger** / **passenger** → Trips → book seats → Confirm → Payment → Telebirr/bank + receipt upload.
4. **admin** / **admin** → Admin → Payments → see receipt → Approve.
5. Booking moves to completed / payment Confirmed.

Demo users come from the imported realm (`keycloak/realm-export.json`).

---

## 6. Cost note

Expect many Starter services (Keycloak + gateway + frontend + 8 private APIs) plus Postgres. That is the tradeoff for keeping microservices. Collapsing APIs later is a separate project.

---

## Local vs Render config

| Concern | Local (Docker Compose) | Render |
|---------|------------------------|--------|
| Auth issuer | `http://localhost:8080/...` | `https://bus-keycloak…/realms/…` |
| API | `http://localhost:8000` | `https://bus-gateway…` |
| RabbitMQ | compose service `:5672` | CloudAMQP `:5671` + SSL |
| Receipts | Docker volume | Persistent disk on `payment-api` |
