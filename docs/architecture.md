# Architecture overview

## Bounded contexts

```mermaid
flowchart TB
    Gateway[YARP Gateway]
    Gateway --> Booking
    Gateway --> Trip
    Gateway --> BusProvider
    Gateway --> Payment
    Gateway --> Passenger
    Gateway --> Notification
    Gateway --> Dispute
    Gateway --> Rating

    Booking -->|HTTP JWT forward| Trip
    Booking -->|HTTP JWT forward| Passenger
    Trip -->|HTTP JWT forward| BusProvider

    Booking --> RMQ[(RabbitMQ)]
    Payment --> RMQ
    Trip --> RMQ
    Passenger --> RMQ
    Dispute --> RMQ
    BusProvider --> RMQ
    RMQ --> Notification
    RMQ --> Booking
    RMQ --> Payment
    RMQ --> Dispute
    RMQ --> Rating
```

## Booking confirmation flow

```mermaid
sequenceDiagram
    participant Client
    participant Booking
    participant Payment
    participant Notification
    participant RMQ as RabbitMQ

    Client->>Booking: Create booking
    Booking->>Booking: Persist + outbox
    Booking->>RMQ: booking.confirmed
    RMQ->>Payment: payment.booking-confirmed
    Payment->>Payment: Charge + outbox
    Payment->>RMQ: payment.completed
    RMQ->>Booking: booking.payment-completed
    Booking->>Booking: Complete booking
    RMQ->>Notification: notification.payment-completed
    Notification->>Notification: Persist notification
```

## Layering (per service)

```mermaid
classDiagram
    class Api {
        +Program.cs
        +Endpoints/Controllers
    }
    class Application {
        +Commands/Queries
        +Validators
        +ValidationBehavior
    }
    class Domain {
        +Aggregates
        +ValueObjects
        +DomainEvents
    }
    class Infrastructure {
        +DbContext
        +Repositories
        +Outbox/Inbox
        +Consumers
    }
    class BuildingBlocks {
        +Messaging
        +Auth
        +Health
        +Errors
    }

    Api --> Application
    Api --> Infrastructure
    Api --> BuildingBlocks
    Application --> Domain
    Application --> BuildingBlocks
    Infrastructure --> Application
    Infrastructure --> Domain
    Infrastructure --> BuildingBlocks
```
