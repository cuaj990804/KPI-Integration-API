# KpisUpdateApi

`KpisUpdateApi` is an intermediate API that receives production scan events, applies basic business validations, and forwards valid data asynchronously to `Manufacturing-KPI-Platform` (`GDIKPI`) using Hangfire.

## Purpose

This project acts as an integration layer between the system that generates production scans and `Manufacturing-KPI-Platform`.

Its main responsibilities are:

- receive a scan from an external system,
- decide whether the scan should be processed,
- queue the work in the background,
- and forward the scan to `GDIKPI` over HTTP.

## Flow Diagram

```mermaid
flowchart TD
    A[External Scan Source] --> B[POST /api/kpi/scan]
    B --> C[API accepts payload]
    C --> D[Hangfire enqueues background job]
    D --> E[KpiService processes scan]
    E --> F{Valid scan?}
    F -- No --> G[Ignore request]
    F -- Yes --> H[POST to GDIKPI SaveScan endpoint]
    H --> I{HTTP success?}
    I -- Yes --> J[Processing completed]
    I -- No --> K[Throw exception]
    K --> L[Hangfire retries up to 3 times]
```

## How It Works

1. An external system sends a `POST` request to `/api/kpi/scan`.
2. The API receives the payload and immediately queues a Hangfire background job.
3. Hangfire executes `KpiService.ProcesarYEnviarAsync`.
4. The service validates the scan data.
5. If the scan passes validation, the API forwards it to:

`http://192.168.1.1:8084/api/ScannerProductionApi/SaveScan`

6. If the outbound request fails, Hangfire retries automatically up to 3 times.

## Validation Rules

Before forwarding the scan, the API applies these rules:

- `ProgramId` must be different from `0`.
- Scans from Saturday or Sunday are ignored.
- Only scans between `07:00` and `17:00` are processed.

If any validation fails, the scan is ignored and is not forwarded to the destination platform.

## Main Endpoint

### `POST /api/kpi/scan`

Receives a production scan payload.

Example request body:

```json
{
  "programId": 123,
  "fecha": "2026-05-26T00:00:00",
  "hora": "08:30:00",
  "lineId": 5,
  "scannerValue": "QR-ABC-123",
  "partNumber": "PN-001",
  "programDescription": "Sample program"
}
```

Expected response:

```json
{
  "mensaje": "Enviado a Hangfire"
}
```

## Health/Test Endpoint

### `GET /api/test/{nombre}`

Simple endpoint to confirm the API is running and responding.

## Main Components

- `Program.cs`: configures services, CORS, Swagger, Hangfire, and the HTTP endpoints.
- `Service/KpiService.cs`: contains the validation and forwarding logic.
- `Dto/ScanDto.cs`: defines the scan input contract.

## Technology Stack

- `.NET 8`
- `ASP.NET Core`
- `Hangfire`
- `Hangfire.MemoryStorage`
- `Swagger / OpenAPI`

## Current Runtime Configuration

### Allowed Origin

The API currently allows CORS requests from:

- `http://192.168.1.1:8084`

This matches the currently configured `GDIKPI` instance.

### Forwarding Target

Validated scans are sent to:

- `http://192.168.1.1:8084/api/ScannerProductionApi/SaveScan`

This URL is currently hardcoded in `KpiService`.

## Local Run

1. Restore dependencies:

```powershell
dotnet restore
```

2. Start the API:

```powershell
dotnet run --project KpisUpdateApi\KpisUpdateApi.csproj
```

3. In development, Swagger is available at:

- `http://localhost:5230/swagger`
- `https://localhost:7155/swagger`

## Important Notes

- Hangfire uses `MemoryStorage`, so queued jobs are lost when the application restarts.
- The destination URL is fixed in code; moving it to `appsettings.json` would make deployment safer and easier to maintain.
- The Hangfire dashboard is enabled and can be used to review completed and failed jobs.

## Summary

`KpisUpdateApi` is a lightweight bridge between a production scan source and `Manufacturing-KPI-Platform`. It decouples scan ingestion from downstream delivery, adds basic validation rules, and uses background processing to improve reliability.
