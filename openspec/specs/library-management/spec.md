# Library Management Specification

## Purpose

Defines the HTTP API contract of the LibraryService for libraries, books, and JWT login: endpoint shapes, request/response DTO field names, status codes, and consistent error behavior. It also guarantees that persistence entities are never exposed over the wire.

## Requirements

### Requirement: Libraries management endpoints
The system SHALL expose CRUD endpoints for libraries under `/api/libraries`.

#### Scenario: List all libraries
- **WHEN** a client sends `GET /api/libraries`
- **THEN** the system responds `200 OK` with a JSON array of library objects, each containing `id`, `name`, and `location`

#### Scenario: Get a library by id
- **WHEN** a client sends `GET /api/libraries/{libraryId}` for an existing library
- **THEN** the system responds `200 OK` with a single library object containing `id`, `name`, and `location`

#### Scenario: Get a missing library
- **WHEN** a client sends `GET /api/libraries/{libraryId}` for a library that does not exist
- **THEN** the system responds `404 Not Found`

#### Scenario: Create a library
- **WHEN** a client sends `POST /api/libraries` with a JSON body containing `name` and `location`
- **THEN** the system creates the library and responds `200 OK` with the created library object

#### Scenario: Update a library
- **WHEN** a client sends `PUT /api/libraries/{libraryId}` with a JSON body containing the updated `name` and `location` for an existing library
- **THEN** the system updates the library and responds `204 No Content`

#### Scenario: Update a missing library
- **WHEN** a client sends `PUT /api/libraries/{libraryId}` for a library that does not exist
- **THEN** the system responds `404 Not Found`

#### Scenario: Delete a library
- **WHEN** a client sends `DELETE /api/libraries/{libraryId}` for an existing library
- **THEN** the system deletes the library (and its books via cascade) and responds `204 No Content`

#### Scenario: Delete a missing library
- **WHEN** a client sends `DELETE /api/libraries/{libraryId}` for a library that does not exist
- **THEN** the system responds `404 Not Found`

### Requirement: Books within a library
The system SHALL expose endpoints for the books of a library under `/api/libraries/{libraryId}/books`.

#### Scenario: List books of a library
- **WHEN** a client sends `GET /api/libraries/{libraryId}/books` for an existing library
- **THEN** the system responds `200 OK` with a JSON array of book objects, each containing `id`, `name`, `category`, and `libraryId`

#### Scenario: List books of a missing library
- **WHEN** a client sends `GET /api/libraries/{libraryId}/books` for a library that does not exist
- **THEN** the system responds `404 Not Found`

#### Scenario: Add a book to a library
- **WHEN** a client sends `POST /api/libraries/{libraryId}/books` with a JSON body containing `name` and optional `category` for an existing library
- **THEN** the system creates the book, assigns it to the given library, and responds `201 Created` with the created book object

#### Scenario: Add a book to a missing library
- **WHEN** a client sends `POST /api/libraries/{libraryId}/books` for a library that does not exist
- **THEN** the system responds `404 Not Found` and does not create a book

### Requirement: DTO-based API contract
The system SHALL expose request and response payloads as DTOs and SHALL NOT expose persistence entities to clients. JSON field names for libraries (`id`, `name`, `location`) and books (`id`, `name`, `category`, `libraryId`) MUST remain stable.

#### Scenario: Entities are never serialized
- **WHEN** a client calls any library or book endpoint
- **THEN** the response body contains only DTO fields and never includes persistence-entity-only members

#### Scenario: Field names remain stable
- **WHEN** a client calls any library or book endpoint
- **THEN** the JSON property names match the documented lowercase names (`id`, `name`, `location`, `category`, `libraryId`) regardless of internal refactoring

### Requirement: Consistent missing-resource handling
The system SHALL return `404 Not Found` whenever an operation targets a nonexistent library or book, and SHALL NOT return a `500` error for such requests.

#### Scenario: No server error for missing resources
- **WHEN** a client targets a nonexistent library or book with any operation (GET, PUT, DELETE, or child-book requests)
- **THEN** the system responds `404 Not Found` rather than any 5xx status

### Requirement: JWT login
The system SHALL expose `POST /login` accepting credentials and returning a signed JWT token, with the current hardcoded credentials (`admin` / `1234`) accepted.

#### Scenario: Valid credentials return a token
- **WHEN** a client sends `POST /login` with `email` equal to `admin` and `password` equal to `1234`
- **THEN** the system responds `200 OK` with a JSON body containing a non-empty `token` field

#### Scenario: Invalid credentials are rejected
- **WHEN** a client sends `POST /login` with credentials other than the accepted ones
- **THEN** the system responds `401 Unauthorized`

### Requirement: API documentation
The system SHALL expose Swagger interactive API documentation in the Development environment.

#### Scenario: Swagger is available in development
- **WHEN** the application runs in the Development environment and a client requests `/swagger`
- **THEN** the system responds with the Swagger UI listing the library, book, and login endpoints