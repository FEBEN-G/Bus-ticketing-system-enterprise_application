# Frontend integration guide

Use the **API Gateway** as the only backend entry point. Do not call microservice ports from the browser.

| Resource | URL |
|----------|-----|
| API base | `http://localhost:8000` |
| Runtime config | `GET http://localhost:8000/api/config` |
| Keycloak | `http://localhost:8080` |
| Realm | `bus-ticketing` |
| Public SPA client | `bus-ticketing-app` (PKCE) |

## Auth (Keycloak)

1. Login with Authorization Code + PKCE against:
   - Authority: `http://localhost:8080/realms/bus-ticketing`
   - Client ID: `bus-ticketing-app`
2. Send every API call with:
   ```http
   Authorization: Bearer <access_token>
   ```
3. Demo users (dev):

| Username | Password | Role |
|----------|----------|------|
| `passenger` | `passenger` | passenger |
| `provider` | `provider` | provider |
| `admin` | `admin` | admin |

### Token (dev only, password grant)

```bash
curl -s -X POST "http://localhost:8080/realms/bus-ticketing/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=bus-ticketing-app" \
  -d "username=passenger" \
  -d "password=passenger"
```

Use the `access_token` value in subsequent requests.

### Frontend env example

```env
VITE_API_BASE_URL=http://localhost:8000
VITE_KEYCLOAK_URL=http://localhost:8080
VITE_KEYCLOAK_REALM=bus-ticketing
VITE_KEYCLOAK_CLIENT_ID=bus-ticketing-app
```

CORS allows `localhost` / `127.0.0.1` on ports **3000**, **5173**, and **4200**.

## Gateway route map

Gateway path → downstream service path (prefix `/api` is stripped):

| Gateway | Service |
|---------|---------|
| `/api/bookings/*` | Booking `/bookings/*` |
| `/api/trips/*` | Trip `/trips/*` |
| `/api/bus-providers/*` | BusProvider `/bus-providers/*` |
| `/api/buses/*` | BusProvider `/buses/*` |
| `/api/routes/*` | BusProvider `/routes/*` |
| `/api/schedules/*` | BusProvider `/schedules/*` |
| `/api/payments/*` | Payment `/payments/*` |
| `/api/passengers/*` | Passenger `/passengers/*` |
| `/api/notifications/*` | Notification `/notifications/*` |
| `/api/disputes/*` | Dispute `/disputes/*` |
| `/api/ratings/*` | Rating `/ratings/*` |

## Roles and who can call what

| Policy | Roles | Typical FE use |
|--------|-------|----------------|
| `PassengerAccess` | passenger, admin | booking, payment, profile, disputes, ratings create |
| `ProviderAccess` | provider, admin | create trips, manage fleet/schedules |
| `AuthenticatedAccess` | passenger, provider, admin | browse providers, buses, routes, schedules, trip list |
| `AdminOnly` | admin | register providers, admin notifications |

## Passenger identity

`PassengerId` **is the Keycloak user `sub` (GUID)**.

1. Login as passenger → read `sub` from the access token (or call APIs that infer it).
2. `POST /api/passengers/` with Bearer token registers the profile under that `sub`.
3. `GET /api/passengers/me` returns the current profile.
4. Use that same GUID as `passengerId` when creating bookings.

## End-to-end booking flow

### A. Provider setup (role: provider / admin)

1. Admin: `POST /api/bus-providers` `{ "name", "email", "phoneNumber", "address" }`
2. Provider: `POST /api/buses` `{ "providerId", "busNumber", "busType", "seatCapacity" }`
3. Provider: `POST /api/routes` `{ "busId", "start", "end", "distanceKm" }`
4. Provider: `POST /api/trips`  
   ```json
   {
     "busId": "...",
     "routeId": "...",
     "departureDate": "2026-08-15",
     "departureTime": "08:00:00",
     "arrivalDate": "2026-08-15",
     "arrivalTime": "14:00:00",
     "price": 25.50
   }
   ```

### B. Passenger book + pay (role: passenger)

1. `POST /api/passengers/` — register profile (once)
2. `GET /api/trips` — list trips
3. `GET /api/trips/{tripId}/seats` — seat map
4. `POST /api/bookings`  
   ```json
   {
     "passengerId": "<keycloak-sub>",
     "tripId": "...",
     "travelDate": "2026-08-15",
     "totalAmount": 25.50,
     "currency": "USD",
     "seatNumbers": ["1"]
   }
   ```
5. `PUT /api/bookings/{id}/confirm`
6. Payment is created by the booking-confirmed event **or** manually:  
   `POST /api/payments` `{ "bookingId", "amount", "currency" }`
7. Optional: `POST /api/ratings`, `POST /api/disputes`

## Errors

APIs return RFC7807 **ProblemDetails** (`application/problem+json`) with `title`, `detail`, `status`, and `traceId` / correlation id where configured. Surface `detail` in the UI.

## Health

- Gateway: `GET /health/live`, `GET /health/ready`
- Per-service Swagger UI is available on each API container in Development (not via gateway by default)

## Keycloak realm refresh

Realm import runs on first Keycloak start. After changing `keycloak/realm-export.json`, recreate the Keycloak container/volume so the import re-applies:

```bash
docker compose up -d --force-recreate keycloak
```

If the realm already exists in a persisted volume, delete the Keycloak data volume or update clients manually in the admin console.
