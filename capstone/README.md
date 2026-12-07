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

### Running the Project

```bash
dotnet run
```

### Testing

API requests are stored in `AddisEats.Api.http`.

Swagger UI is available at:

`http://localhost:5066/swagger`

---

*This documentation describes the current Addis Eats API implementation and its REST API design conventions.*