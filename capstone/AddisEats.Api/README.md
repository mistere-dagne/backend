# Addis Eats API - My Backend Capstone Project

## Overview

Addis Eats API is a backend project built with ASP.NET Core and C# as part of the IBT CodeOps Full Stack Software Development program.

## Day 55 – First API Endpoints

### Features

- Retrieve all restaurants.
- Retrieve a restaurant by ID.
- Retrieve menu items belonging to a restaurant.
- Filter menu items by category.

### API Endpoints

Base route: `/api/v1/restaurants`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/restaurants` | Retrieve all restaurants |
| GET | `/api/v1/restaurants/{id}` | Retrieve a restaurant by ID |
| GET | `/api/v1/restaurants/{id}/menu` | Retrieve a restaurant's menu |

### Query Parameters

**Get all restaurants**

| Parameter | Description | Current default |
|---|---|---|
| `address` | Filter restaurants by one address | None |
| `addresses` | Filter restaurants by multiple addresses | None |
| `name` | Filter by restaurant name | None |
| `isActive` | Filter by active status | None |
| `page` | Page number | 1 |
| `limit` | Number of results per page | 20 |
| `sort` | Sort by name or address | Name ascending |

**Get restaurant menu**

| Parameter | Description |
|---|---|
| `category` | Filter menu items by category |

## Day 56 – Routing, Filtering, Pagination and Orders

### Features

- Route constraints for restaurant and order IDs.
- Restaurant filtering using a query DTO.
- Filtering by multiple addresses.
- Pagination using page and limit.
- Structured paginated responses containing data, page, page size, and total count.
- Restaurant sorting by name and address in ascending or descending order.
- Retrieve an order by ID.
- Create a new order.
- Update an order's status using PATCH.
- Four order statuses: `Pending`, `Preparing`, `Delivered`, and `Cancelled`.

### Order API Endpoints

Base route: `/api/v1/orders`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/orders/{id}` | Retrieve an order by ID |
| POST | `/api/v1/orders` | Create a new order |
| PATCH | `/api/v1/orders/{id}/status` | Update an order's status |

**Order status update example**

PATCH `/api/v1/orders/1/status`

```json
{
  "status": "Preparing"
}
```

New orders are assigned the `Pending` status by default.

### Response Status Codes

| Status | Meaning |
|---|---|
| 200 OK | Request successful |
| 201 Created | Resource successfully created |
| 404 Not Found | Requested restaurant or order does not exist |

An existing restaurant with no menu items returns `200 OK` with an empty array.

## Day 57 – REST API Design

### REST API Conventions

- API versioning uses `/api/v1` in the route.
- Resource names use lowercase, plural nouns.
- Resource identifiers are included in route paths.
- Filters and pagination are passed through query parameters.
- Nested resources are limited to two levels.
- HTTP methods are used according to their purpose.
- Unknown query parameters are ignored.

### HTTP Methods

| Method | Purpose | Safe | Idempotent |
|---|---|---|---|
| GET | Retrieve resources | Yes | Yes |
| POST | Create resources | No | No |
| PUT | Replace a resource | No | Yes |
| PATCH | Partially update a resource | No | Not necessarily |
| DELETE | Delete a resource | No | Yes |

Only the methods required by the current API are implemented.

### Sorting and Pagination

The restaurant endpoint supports the following sorting values:

| Value | Description |
|---|---|
| `name` | Name ascending |
| `-name` | Name descending |
| `address` | Address ascending |
| `-address` | Address descending |

Pagination uses `page` and `limit`.

- Page numbers start at 1.
- The limit is between 1 and 50.
- The default limit is 20.
- Filtering is applied before counting and pagination.
- Empty collections return `200 OK`, not `404 Not Found`.

### Response Status Codes

| Status | Meaning |
|---|---|
| 200 OK | Request successful |
| 201 Created | Resource created successfully |
| 204 No Content | Request successful with no response body |
| 400 Bad Request | Invalid or malformed request |
| 401 Unauthorized | Missing or invalid authentication credentials |
| 403 Forbidden | Client does not have permission |
| 404 Not Found | Requested resource does not exist |
| 409 Conflict | Request conflicts with the current resource state |
| 422 Unprocessable Content | Request is understood but contains invalid data |
| 500 Internal Server Error | Unexpected server-side error |

A `201 Created` response includes a Location header identifying the newly created resource.

There is currently no endpoint returning `204 No Content`.

### Error Responses

The API uses ProblemDetails for custom not-found responses.

Example:

```json
{
  "type": "about:blank",
  "title": "Restaurant not found",
  "status": 404,
  "detail": "Restaurant with ID 99 was not found.",
  "code": "RESTAURANT_NOT_FOUND"
}
```

The `code` property identifies the specific error.

ASP.NET Core also provides automatic validation error responses through the `[ApiController]` attribute.

### Error Catalogue

| Error Code | Status | Description |
|---|---|---|
| `RESTAURANT_NOT_FOUND` | 404 | Requested restaurant does not exist |
| `ORDER_NOT_FOUND` | 404 | Requested order does not exist |
| `VALIDATION_FAILED` | 400 | Request data fails validation |
| `INVALID_ORDER_STATUS` | 400 | Invalid order status value |
| `RESTAURANT_CLOSED` | 409 | Operation conflicts with restaurant availability |
| `ORDER_ALREADY_DELIVERED` | 409 | Attempt to change an already delivered order |
| `AMOUNT_INVALID` | 422 | Submitted amount is semantically invalid |
| `PAYMENT_DECLINED` | 402 | Payment could not be completed |

The catalogue includes both current API errors and design examples from the reading material. Payment and restaurant availability errors are not currently implemented.

### Choosing an API Architecture

| Use Case | Suitable API | Reason |
|---|---|---|
| Public mobile application API | REST | Standard HTTP methods and resource-based URLs |
| Internal service-to-service communication | gRPC | Efficient communication and contract-based development |
| Dashboard requiring data from multiple resources | GraphQL | Allows clients to request specific data in one query |

## JSON Serialization

The API is configured to:

- Use camelCase property names in JSON responses.
- Omit properties with null values.
- Serialize enum values as strings instead of numbers.

### Seed Data

- 12 restaurants.
- Menu items associated with restaurants.
- In-memory data storage.


### Project Structure

- `Controllers/` – Handles HTTP requests.
- `Services/` – Contains application logic.
- `Models/` – Contains domain entities.
- `DTOs/` – Contains data transfer objects.
- `Mappers/` – Converts entities into DTOs.
- `Data/` – Contains seed data.


## Day 58 – Validation and Error Handling

### Validation

The API uses multiple validation layers:

1. Route constraints validate resource identifiers.
2. Model binding converts incoming request data.
3. Data annotations validate individual DTO properties.
4. Business rules validate application state.
5. Database constraints protect persisted data.

### Request Validation

`CreateOrderDTO` uses:

- `[Range]` to validate restaurant ID, menu item ID, and quantity.
- `[Required]` to validate required customer information.
- `[StringLength]` to validate delivery address.
- `EthiopianMobileAttribute` to validate Ethiopian mobile numbers.
- `IValidatableObject` to validate scheduled orders requiring a scheduled date.

`AddRestaurantDTO` also validates required restaurant and owner information.

ASP.NET Core's `[ApiController]` automatically returns HTTP 400 when model validation fails.

The custom validation response includes:
- `title`
- `status`
- `errors`
- `code`
- `traceId`

### Custom Validation Attributes

Two custom attributes were implemented:

| Attribute | Purpose |
|---|---|
| `EthiopianMobileAttribute` | Validates Ethiopian mobile number formats |
| `ETBAmountAttribute` | Requires a positive decimal amount with at most two decimal places |

Validation tests:

| Test | Expected result | Actual result |
|---|---|---|
| 0912345678 | Valid | Passed |
| 0712345678 | Valid | Passed |
| +251912345678 | Valid | Passed |
| +251712345678 | Valid | Passed |
| 123456789 | Invalid | Passed |
| 0812345678 | Invalid | Passed |
| +251812345678 | Invalid | Passed |
| 091234567 | Invalid | Passed |
| 480.505 ETB | Invalid | Passed |
| 480.50 ETB | Valid | Passed |
| 0 ETB | Invalid | Passed |
| -1 ETB | Invalid | Passed |

The ETB attribute was tested directly because the current API does not accept a client-provided monetary amount. Order totals are calculated by the server.

### Business Rules and Result Pattern

Expected business failures are returned through `Result<T>` and `Error`, rather than being treated as unexpected exceptions.

Current business error codes include:

| Error Code | HTTP Status | Meaning |
|---|---:|---|
| `RESTAURANT_NOT_FOUND` | 404 | Restaurant does not exist |
| `RESTAURANT_NOT_ACTIVE` | 409 | Restaurant is not active |
| `MENU_ITEM_NOT_FOUND` | 404 | Menu item does not exist |
| `MENU_ITEM_MISMATCH` | 422 | Menu item does not belong to the selected restaurant |
| `ORDER_NOT_FOUND` | 404 | Order does not exist |

The controller converts failed results into ProblemDetails responses.

### Server-Side Order Calculation

The client submits the restaurant ID, menu item ID, and quantity.

The server calculates the order total using the menu item's price, including VAT, multiplied by the requested quantity.

The client cannot submit or control `TotalAmount`.

### Global Exception Handling

`ExceptionHandlingMiddleware` handles unexpected exceptions centrally.

It:

- Logs the exception and stack trace on the server.
- Records the HTTP method, request path, and trace identifier.
- Returns ProblemDetails responses.
- Avoids exposing internal exception details for unexpected HTTP 500 errors.

Current exception mappings:

| Exception | HTTP Status | Error Code |
|---|---:|---|
| `ArgumentException` | 400 | `BAD_ARGUMENT` |
| `UnauthorizedAccessException` | 403 | `FORBIDDEN` |
| Other unhandled exceptions | 500 | `INTERNAL_ERROR` |

The middleware is registered early in the HTTP request pipeline.

### Error Response Structure

API-generated validation and business error responses include a machine-readable error code and request trace identifier.

Example structure:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "CustomerPhone": [
      "Enter a valid Ethiopian mobile number."
    ]
  },
  "code": "VALIDATION_FAILED",
  "traceId": "<request-trace-id>"
}
```

The trace identifier helps correlate client errors with server logs.

### Scope Limitations

Payment gateway failures, TeleBirr payment declines, and database connectivity failures are not implemented integrations in the current project. They are not represented as completed API scenarios.



## Day 59 – Middleware and HTTP Request Pipeline

### Middleware Overview

Middleware components process HTTP requests in the ASP.NET Core request pipeline.

- Requests pass through middleware in registration order.
- Responses return through middleware in reverse order.
- Middleware can perform operations before and after calling the next component.
- Middleware can short-circuit the pipeline by not calling the next component.

### Middleware Implementations

| Middleware | Responsibility |
|---|---|
| `ExceptionHandlingMiddleware` | Handles unhandled exceptions and returns standardized ProblemDetails responses. |
| `CorrelationIdMiddleware` | Reads or generates a correlation ID, stores it in `HttpContext.TraceIdentifier`, and returns it in the response header. |
| `RequestTimingMiddleware` | Measures request processing time and logs the method, path, status code, and elapsed milliseconds. |

### Inline Middleware

Two inline middleware components were added in `Program.cs` following the instructor's demonstration.

They demonstrate incoming request execution and reverse response execution.

### Request Timing and Logging

`RequestTimingMiddleware` uses `Stopwatch` to measure the time taken by the downstream pipeline.

| Condition | Log Level |
|---|---|
| More than 1000 ms | Warning |
| 1000 ms or less | Information |

The correlation ID is added to the logging scope so downstream log entries can be associated with the same request.

### Pipeline Configuration

The pipeline demonstrates:

- Exception handling registered early.
- Correlation ID before request timing.
- Inline middleware execution.
- Swagger in Development.
- HTTPS redirection, routing, and CORS.

Middleware registration order determines request execution order and response unwinding.

### Testing

The API was run and tested using Swagger and HTTP requests.

Verified behavior:

- Inline middleware executes in the expected order.
- Request timing logs include method, path, status code, and duration.
- Slow requests produce warnings.
- Faster requests produce information logs.
- Requests returning 404 are also timed.

## Day 60 – Logging & API Documentation

### Structured Logging

The API uses ASP.NET Core's built-in `ILogger<T>` for application logging.

Structured logging uses named message-template placeholders instead of string interpolation or concatenation. This keeps log data searchable and allows individual values to be queried.

### Logging Configuration

The logging levels are configured by category in `appsettings.json`.

| Category | Minimum Log Level |
|---|---|
| Default | Information |
| Microsoft.AspNetCore | Warning |
| Microsoft.EntityFrameworkCore | Warning |
| AddisEats | Debug |

Console logging includes scopes to make correlation information available in log output.

### Logging Policy

| Event | Log Level |
|---|---|
| Successful request completion | Information |
| Order successfully placed | Information |
| Request takes more than 1000 ms | Warning |
| Validation rejected | Information |
| Business rule rejected | Information |
| TeleBirr payment declined | Warning |
| TeleBirr service unreachable | Error |
| Unhandled exception | Error |
| Database unreachable | Critical |

Payment and database connectivity events describe the logging policy for future integrations; they are not implemented integrations in the current project.

### Sensitive Information

Logs must not expose passwords, authentication tokens, full phone numbers, payment details, connection strings, or full request bodies containing personal information.

The API logs relevant identifiers and operational information instead of sensitive customer data.

### Correlation IDs

`CorrelationIdMiddleware` reads an incoming correlation ID or generates one when it is missing.

The identifier is stored in `HttpContext.TraceIdentifier`, returned in the response header, and included in the logging scope. This helps associate log entries with the same HTTP request.

### API Documentation

The API uses Swagger and OpenAPI documentation.

Documentation features include:

- API title and description through `OpenApiInfo`.
- Controller tags to organize endpoints.
- XML documentation summaries and response descriptions.
- `ProducesResponseType` attributes to document HTTP response codes and response body types.
- Realistic examples for DTO properties and query parameters.

Swagger UI is available in the Development environment.

### OpenAPI Specification

The generated OpenAPI specification is exported to:

`docs/openapi.json`

The JSON file documents the API routes, request parameters, request bodies, response status codes, and response schemas. It can be imported into API testing tools such as Postman.

### API Documentation Testing

The generated OpenAPI JSON was exported and checked to verify that the documented endpoints and response schemas reflect the API implementation.

## Day 61 – JWT Authentication and Authorization

### Authentication Features

The API implements JWT-based authentication using access tokens and refresh tokens.

- User registration with full name, phone number, and password.
- Password hashing and verification using ASP.NET Core `PasswordHasher`.
- JWT access tokens with a 15-minute lifetime.
- Opaque refresh tokens with a 14-day lifetime.
- Refresh-token rotation and replay detection.
- Logout through refresh-token revocation.
- Authentication middleware and protected API endpoints.

### Authentication Endpoints

Base route: `/api/v1/auth`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a new customer |
| POST | `/api/v1/auth/login` | Authenticate and receive tokens |
| POST | `/api/v1/auth/refresh` | Exchange a valid refresh token for new tokens |
| POST | `/api/v1/auth/logout` | Revoke a refresh token |

### JWT Configuration

The API validates:

- Token issuer.
- Token audience.
- Signing key.
- Token lifetime.

The JWT contains user identity and authorization claims, including subject, token ID, name, and role.

Access tokens are validated using JWT Bearer authentication.

### Refresh Token Security

- Refresh tokens are stored as SHA-256 hashes rather than plaintext.
- A successful refresh operation revokes the previous token and issues a replacement.
- Reuse of a revoked refresh token triggers revocation of the user's remaining refresh tokens.
- Logout revokes the supplied refresh token.
- Existing access tokens remain valid until expiration after logout.

### Authorization

The API uses `[Authorize]` to protect endpoints that require authentication.

- All order endpoints require authentication.
- Selected restaurant endpoints require authentication.
- Unauthorized requests receive HTTP 401.
- User roles are included in JWT claims, but role-specific authorization policies are not yet implemented.

### Testing

Authentication was tested through Swagger UI and HTTP requests.

Verified scenarios include:

- Successful login and token generation.
- Successful refresh-token rotation.
- Rejection of expired, invalid, and revoked refresh tokens.
- Replay detection and revocation.
- Successful logout.
- Rejection of refresh-token reuse after logout.
- Continued validity of an existing access token until expiration.
- Successful customer registration.

### Current Implementation Limitations

- Users and refresh tokens are stored in memory and are not persisted across application restarts.
- Authentication uses demo user data for classroom exercises.
- The JWT signing key currently uses temporary development configuration and must be replaced with secure secret management before production deployment.
- Production authentication requires persistent storage, secure configuration, and additional security hardening.


## Error Catalogue

The API uses consistent error codes to identify common failure scenarios.

| Error Code | HTTP Status | Description |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | The request failed model validation. |
| `BAD_ARGUMENT` | 400 | The request contains an invalid argument. |
| `FORBIDDEN` | 403 | The operation is not authorized. |
| `RESTAURANT_NOT_FOUND` | 404 | The requested restaurant does not exist. |
| `MENU_ITEM_NOT_FOUND` | 404 | The requested menu item does not exist. |
| `ORDER_NOT_FOUND` | 404 | The requested order does not exist. |
| `RESTAURANT_NOT_ACTIVE` | 409 | The restaurant is not active and cannot accept orders. |
| `MENU_ITEM_MISMATCH` | 422 | The selected menu item does not belong to the specified restaurant. |
| `INTERNAL_ERROR` | 500 | An unexpected server error occurred. |

**Note:** These codes represent the error responses currently implemented in the API. 


### Running the Project

```bash
dotnet run
```

### Testing

API requests are stored in `AddisEats.Api.http`.

Swagger UI is available at:

`http://localhost:5066/swagger`

---