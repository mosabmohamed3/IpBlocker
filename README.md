# IpBlocker - Geographic IP Blocking System

## Overview

**IpBlocker** is a web application built on **ASP.NET Core 9.0** that provides a comprehensive system for blocking access based on IP geographic location. The system identifies the location of any IP address using a GeoLocation API and then checks against a list of blocked countries to prevent access from specific regions.

## Key Features

### 1. IP Location Lookup
- Search for geographic location information for any IP address
- Display country, city, region, and organization information
- Support for looking up your own IP or any other IP

### 2. Block Check
- Automatic IP address check to verify blocking status
- Log all access attempts in a comprehensive log
- Return clear message to user (allowed/blocked)

### 3. Blocked Countries Management
- **Permanent Block**: Block a country permanently
- **Temporal Block**: Block a country for a specific duration (from 1 minute to 24 hours)
- **Unblock**: Remove a country from the blocked list
- **View List**: Display all blocked countries with search and filter capabilities

### 4. Logs
- Log all access attempts
- View logs with pagination support
- Track information: IP, country, time, User-Agent, and block status

### 5. Automatic Cleanup
- Background service that automatically cleans up expired temporal blocks
- Runs every 5 minutes to remove expired temporal blocks

## Architecture

The project follows **Clean Architecture** principles with clear separation between layers:

```
IpBlocker/
├── Controllers/          # API endpoints
│   ├── IpController.cs
│   └── CountriesController.cs
├── Services/             # Business logic
│   ├── ClientIPService.cs
│   ├── GeoLocationService.cs
│   └── CountryService.cs
├── Repositories/         # Data management
│   ├── CountryRepository.cs
│   └── LogRepository.cs
├── Interfaces/           # Contract definitions
├── Models/               # Data models
│   ├── Entities/
│   ├── DTOs/
│   └── DTOs/Settings/
├── BackgroundServices/   # Background services
│   └── TemporalBlockedCountriesCleanupService.cs
└── Helper/               # Utility classes
```

## Technologies Used

- **.NET 9.0** - Core framework
- **ASP.NET Core Web API** - API framework
- **Swagger/OpenAPI** - Interactive API documentation
- **HttpClient** - For connecting to GeoLocation API
- **Dependency Injection** - For dependency management
- **Background Services** - For background processing

## Installation and Setup

### Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022 or Visual Studio Code (optional)

### Installation Steps

1. **Clone the project**
```bash
git clone <repository-url>
cd IpBlocker
```

2. **Install packages**
```bash
dotnet restore
```

3. **Configure settings**
Edit the `appsettings.json` file:

```json
{
  "GeoLocationAPI": {
    "BaseUrl": "https://ipapi.co/{0}/json/",
    "RateLimitDurationMinutes": 1
  },
  "LocalTestIP": {
    "IP": "212.58.224.1",
    "Enabled": true
  }
}
```

4. **Run the project**
```bash
dotnet run
```

5. **Access the application**
- API: `https://localhost:5001` or `http://localhost:5000`
- Swagger UI: `https://localhost:5001/swagger`

## Unit Tests

The project includes comprehensive unit tests using **xUnit**, **Moq**, and **FluentAssertions**.

### Running Tests

```bash
cd IpBlocker.Tests
dotnet test
```

### Test Coverage

Tests cover:
- ✅ All Services
- ✅ All Repositories
- ✅ All Controllers
- ✅ Background Services

**Total: 70+ unit tests**

## API Endpoints

### IP Endpoints

#### 1. IP Lookup
```http
GET /api/ip/lookup?ipAddress={ip}
```

**Example:**
```http
GET /api/ip/lookup?ipAddress=8.8.8.8
```

**Response:**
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

#### 2. Check Block
```http
GET /api/ip/check-block
```

**Response when allowed:**
```
Access allowed
```

**Response when blocked:**
```
Access denied: Your country (United States) is currently blocked
```

#### 3. View Logs
```http
GET /api/ip/logs?pageNumber=1&pageSize=10
```

### Countries Endpoints

#### 1. Block Country
```http
POST /api/countries/block
Content-Type: application/json

{
  "countryCode": "US"
}
```

#### 2. Unblock Country
```http
DELETE /api/countries/block/{countryCode}
```

#### 3. View Blocked Countries
```http
GET /api/countries/blocked?filter=&pageNumber=1&pageSize=10
```

#### 4. Temporal Block
```http
POST /api/countries/temporal-block
Content-Type: application/json

{
  "countryCode": "US",
  "durationMinutes": 60
}
```

For detailed API documentation, see [API_DOCUMENTATION.md](API_DOCUMENTATION.md).

## Configuration

### GeoLocationAPI Settings
- **BaseUrl**: API endpoint for location lookup (supports {0} as placeholder for IP)
- **RateLimitDurationMinutes**: Rate limit duration when maximum requests reached

### LocalTestIP Settings
- **Enabled**: Enable/disable test mode
- **IP**: Test IP address (used when test mode is enabled)

## Error Handling

- **Rate Limiting**: When reaching maximum requests, IP is stored in a limited list for a specified duration
- **Validation**: Validates IP address format before processing
- **Error Logging**: Logs all errors for review

## Security

- Validates IP addresses (rejects private and local IPs)
- Supports headers like `X-Forwarded-For` and `X-Real-IP` for proxies
- Logs all access attempts for audit