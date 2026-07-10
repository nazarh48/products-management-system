# Products Management System Architecture

This coding-test application is implemented as one Products service with an Angular client, ASP.NET Core API, EF Core, and a SQL Server LocalDB database. In a larger production estate, the same service can participate in an event-driven microservices architecture while retaining a separate database and a clear API boundary.

```mermaid
flowchart LR
    Client[Angular Frontend]
    Gateway[API Gateway]
    Identity[Identity Service]
    Products[Products Service]
    Orders[Orders Service]
    Payments[Payments Service]
    Notifications[Notification Service]
    Broker[(Message Broker)]
    ProductDb[(Products Database)]
    OrdersDb[(Orders Database)]
    PaymentsDb[(Payments Database)]

    Client -->|HTTPS| Gateway
    Gateway --> Identity
    Gateway --> Products
    Gateway --> Orders
    Gateway --> Payments

    Products --> ProductDb
    Orders --> OrdersDb
    Payments --> PaymentsDb

    Products -->|ProductCreated| Broker
    Products -->|ProductStockChanged| Broker
    Orders -->|OrderCreated| Broker
    Payments -->|PaymentCompleted or PaymentFailed| Broker

    Broker --> Orders
    Broker --> Payments
    Broker --> Notifications
```

## Service Boundaries

- Angular client: Calls an API Gateway over HTTPS and stores short-lived client auth state for this assessment.
- API Gateway: Central entry point for routing, TLS, throttling, request correlation, and cross-service policy.
- Identity service: Owns users, roles, token issuance, refresh tokens, and MFA in production.
- Products service: Owns product catalogue, stock quantities, product colours/categories, and product database.
- Orders service: Owns carts, orders, reservations, and order lifecycle.
- Payments service: Owns payment authorization, capture, refunds, and payment database.
- Notification service: Sends email, SMS, or in-app notifications from domain events.

Each service should own its database. Cross-service reads should use APIs, projections, or replicated read models rather than shared tables.

## Events

- ProductCreated: Published when a new product is added, allowing search indexes and catalog projections to update.
- ProductUpdated: Published when product metadata changes, including name, price, category, and active status.
- ProductStockChanged: Published when stock changes so ordering systems can update availability projections.
- OrderCreated: Published by Orders after order acceptance, often triggering stock reservation and payment authorization.
- PaymentCompleted: Published after a successful payment so Orders can confirm fulfillment.
- PaymentFailed: Published when payment fails so Orders can release reservations and Notifications can alert the customer.

## Messaging Reliability

RabbitMQ, Kafka, or Azure Service Bus can provide the message broker. For production reliability, use an outbox pattern in each service so database changes and event publication are atomic from the service perspective. Consumers should be idempotent because brokers may redeliver messages. Retry policies should use exponential backoff for transient failures. Poison messages should move to dead-letter queues with enough metadata for replay after remediation.

## Consistency And Observability

The architecture should embrace eventual consistency. For example, an order may be accepted before all downstream projections show reduced stock. Correlation IDs should flow from the Angular client through the gateway, services, and broker messages. Distributed tracing with OpenTelemetry, centralized structured logging, and metrics dashboards should connect HTTP requests, database calls, and event handling.
