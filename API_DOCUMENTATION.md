# API Documentation - IpBlocker

This document contains comprehensive documentation for all API endpoints in the IpBlocker system.

## Base Information

- **Base URL**: `https://localhost:5001/api` (or `http://localhost:5000/api` for HTTP)
- **Content-Type**: `application/json`
- **API Version**: v1

---

## IP Endpoints

### 1. IP Location Lookup

Look up geographic location information for a specific IP address.

**Endpoint:** `GET /api/ip/lookup`

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| ipAddress | string | No | IP address to lookup. If not provided, client IP will be used |

**Response Codes:**
- `200 OK` - Lookup successful
- `400 Bad Request` - Invalid or missing IP address
- `404 Not Found` - Location information not found
- `500 Internal Server Error` - Server error

**Example Request:**
```http
GET /api/ip/lookup?ipAddress=8.8.8.8 HTTP/1.1
Host: localhost:5001
```

**Example Response (200 OK):**
```json
{
  "ip": "8.8.8.8",
  "countryCode": "US",
  "countryName": "United States",
  "city": "Mountain View",
  "region": "California",
  "org": "Google LLC"
}
```

**Example Response (400 Bad Request):**
```json
{
  "message": "Invalid IP address format: invalid-ip"
}
```

**Example Response (404 Not Found):**
```json
{
  "message": "Could not find location information for IP: 8.8.8.8"
}
```

---

### 2. Check Block Status

Check if the current IP address is blocked or not.

**Endpoint:** `GET /api/ip/check-block`

**Headers:**
| Header | Type | Required | Description |
|--------|------|----------|-------------|
| X-Forwarded-For | string | No | Real IP address when using Proxy |
| X-Real-IP | string | No | Real IP address |

**Response Codes:**
- `200 OK` - Check successful
- `400 Bad Request` - Invalid or missing IP address
- `500 Internal Server Error` - Server error

**Example Request:**
```http
GET /api/ip/check-block HTTP/1.1
Host: localhost:5001
X-Forwarded-For: 8.8.8.8
```

**Example Response when Allowed (200 OK):**
```
Access allowed
```

**Example Response when Blocked (200 OK):**
```
Access denied: Your country (United States) is currently blocked
```

**Example Response when Country Cannot be Determined:**
```
Could not determine country from IP address
```

**Notes:**
- All access attempts are automatically logged
- System automatically detects IP address from headers or direct connection

---

### 3. View Logs

Display log of all access attempts.

**Endpoint:** `GET /api/ip/logs`

**Query Parameters:**
| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| pageNumber | integer | No | 1 | Page number |
| pageSize | integer | No | 10 | Number of items per page |

**Response Codes:**
- `200 OK` - Request successful

**Example Request:**
```http
GET /api/ip/logs?pageNumber=1&pageSize=20 HTTP/1.1
Host: localhost:5001
```

**Example Response (200 OK):**
```json
{
  "data": [
    {
      "ipAddress": "8.8.8.8",
      "timestamp": "2024-01-15T10:30:00Z",
      "countryCode": "US",
      "isBlocked": true,
      "userAgent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64)"
    },
    {
      "ipAddress": "1.1.1.1",
      "timestamp": "2024-01-15T10:29:00Z",
      "countryCode": "EG",
      "isBlocked": false,
      "userAgent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7)"
    }
  ],
  "totalCount": 150
}
```

---

## Countries Endpoints

### 1. Block Country

Add a country to the permanently blocked countries list.

**Endpoint:** `POST /api/countries/block`

**Request Body:**
```json
{
  "countryCode": "US"
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| countryCode | string | Yes | Country code (2 letters) according to ISO 3166-1 alpha-2 |

**Response Codes:**
- `201 Created` - Block successful
- `400 Bad Request` - Invalid country code
- `409 Conflict` - Country is already blocked
- `500 Internal Server Error` - Server error

**Example Request:**
```http
POST /api/countries/block HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "countryCode": "US"
}
```

**Example Response (400 Bad Request):**
```json
{
  "message": "Country code must be a 2-letter ISO code (e.g., US, GB, EG)"
}
```

**Example Response (409 Conflict):**
```json
{
  "message": "Country US is already blocked"
}
```

**Notes:**
- Country code must be exactly 2 letters (e.g., US, GB, EG)
- Block is permanent until manually removed

---

### 2. Unblock Country

Remove a country from the blocked countries list.

**Endpoint:** `DELETE /api/countries/block/{countryCode}`

**Path Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| countryCode | string | Yes | Country code (2 letters) |

**Response Codes:**
- `200 OK` - Unblock successful
- `400 Bad Request` - Invalid country code
- `404 Not Found` - Country not found in blocked list
- `500 Internal Server Error` - Server error

**Example Request:**
```http
DELETE /api/countries/block/US HTTP/1.1
Host: localhost:5001
```

**Example Response (200 OK):**
```json
{
  "message": "Country US has been unblocked"
}
```

**Example Response (404 Not Found):**
```json
{
  "message": "Country US is not in the blocked list"
}
```

---

### 3. View Blocked Countries

Display all blocked countries with search and filter capabilities.

**Endpoint:** `GET /api/countries/blocked`

**Query Parameters:**
| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| filter | string | No | "" | Text to search in country names or codes |
| pageNumber | integer | No | 1 | Page number |
| pageSize | integer | No | 10 | Number of items per page |

**Response Codes:**
- `200 OK` - Request successful

**Example Request:**
```http
GET /api/countries/blocked?filter=United&pageNumber=1&pageSize=10 HTTP/1.1
Host: localhost:5001
```

**Example Response (200 OK):**
```json
{
  "data": [
    {
      "countryCode": "US",
      "countryName": "United States"
    },
    {
      "countryCode": "GB",
      "countryName": "United Kingdom"
    }
  ],
  "totalCount": 5
}
```

**Notes:**
- Search is case-insensitive
- Can search in country name or code

---

### 4. Temporal Block Country

Add a country to the blocked countries list temporarily.

**Endpoint:** `POST /api/countries/temporal-block`

**Request Body:**
```json
{
  "countryCode": "US",
  "durationMinutes": 60
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| countryCode | string | Yes | Country code (2 letters) |
| durationMinutes | integer | Yes | Block duration in minutes (1 to 1440) |

**Response Codes:**
- `201 Created` - Temporal block successful
- `400 Bad Request` - Invalid data
- `409 Conflict` - Country is already blocked (permanent or temporal)
- `500 Internal Server Error` - Server error

**Example Request:**
```http
POST /api/countries/temporal-block HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "countryCode": "US",
  "durationMinutes": 60
}
```

**Example Response (400 Bad Request):**
```json
{
  "message": "Duration must be between 1 and 1440 minutes (24 hours)"
}
```

**Example Response (409 Conflict) - Existing Temporal Block:**
```json
{
  "message": "Country US is already temporarily blocked until 2024-01-15 12:30:00 UTC"
}
```

**Example Response (409 Conflict) - Existing Permanent Block:**
```json
{
  "message": "Country US is permanently blocked. Remove the permanent block first."
}
```

**Notes:**
- Duration must be between 1 and 1440 minutes (24 hours)
- Temporal blocks are automatically removed when expired
- Cannot add temporal block to a permanently blocked country

---

## Data Models

### GeoLocationResponse
```json
{
  "ip": "string",
  "countryCode": "string",
  "countryName": "string",
  "city": "string",
  "region": "string",
  "org": "string"
}
```

### BlockedCountryDto
```json
{
  "countryCode": "string",
  "countryName": "string"
}
```

### BlockedAttemptLog
```json
{
  "ipAddress": "string",
  "timestamp": "2024-01-15T10:30:00Z",
  "countryCode": "string",
  "isBlocked": true,
  "userAgent": "string"
}
```

### PaginatedResponse\<T\>
```json
{
  "data": [/* Array of T */],
  "totalCount": 0
}
```

---

## Error Handling

All errors are returned in the following format:

```json
{
  "message": "Error message description",
  "error": "Detailed error information (optional)"
}
```

### Common Status Codes

- **200 OK**: Request successful
- **201 Created**: Resource created successfully
- **400 Bad Request**: Invalid request data
- **404 Not Found**: Requested resource not found
- **409 Conflict**: Conflict (e.g., trying to block an already blocked country)
- **500 Internal Server Error**: Server error

---

## Rate Limiting

The system supports Rate Limiting for the GeoLocation API:
- When reaching the maximum limit, IP is stored for a specified duration in `RateLimitDurationMinutes`
- During the Rate Limit period, no new requests will be made for the same IP

---

## Usage Examples

### Block Country and Verify Block

```bash
# Block United States
curl -X POST https://localhost:5001/api/countries/block \
  -H "Content-Type: application/json" \
  -d '{"countryCode": "US"}'

# Check block status
curl -X GET https://localhost:5001/api/ip/check-block \
  -H "X-Forwarded-For: 8.8.8.8"
```

### Temporarily Block Country

```bash
# Temporary block for one hour
curl -X POST https://localhost:5001/api/countries/temporal-block \
  -H "Content-Type: application/json" \
  -d '{"countryCode": "GB", "durationMinutes": 60}'
```

### View Logs

```bash
# View first page (10 items)
curl -X GET "https://localhost:5001/api/ip/logs?pageNumber=1&pageSize=10"
```

---

## Swagger UI

You can access the interactive Swagger UI at:

```
https://localhost:5001/swagger
```

Swagger provides:
- List of all endpoints
- Ability to test API directly
- Automatic documentation for all models
- Request and response examples