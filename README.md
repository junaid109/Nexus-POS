# NexusPOS

NexusPOS is a .NET 10 point-of-sale prototype for a Tesco-scale self-service checkout. It is built as a thick WPF client with clean application, domain, and infrastructure layers, plus .NET Aspire orchestration for local development.

The current experience focuses on the core customer flow: welcome, scan basket, bagging-area validation, promotion-aware totals, and payment selection.

## UI Preview

### Welcome

![NexusPOS welcome screen](docs/screenshots/nexuspos-welcome.png)

### Scan Basket

![NexusPOS scan basket screen](docs/screenshots/nexuspos-scan.png)

### Payment Selection

![NexusPOS payment selection screen](docs/screenshots/nexuspos-payment.png)

## Features

- WPF self-checkout shell with touch-friendly screens and Tesco-inspired visual styling.
- MVVM navigation powered by `CommunityToolkit.Mvvm`.
- Domain basket model with products, basket lines, quantities, totals, and expected weights.
- Application pricing service with catalog lookup and a first multi-buy promotion rule.
- Bagging-area weight validation through scale and validation abstractions.
- Mock infrastructure services for scanner, product catalog, Clubcard, and scale integration.
- Lightweight executable test harness for pricing and weight validation behavior.
- .NET Aspire AppHost for local orchestration.

## Solution Layout

```text
NexusPOS.AppHost              Aspire orchestration entry point
NexusPOS.ServiceDefaults      Shared telemetry, resilience, and service defaults
src/NexusPOS.Shell            WPF presentation layer
src/NexusPOS.Application      Use cases and service contracts
src/NexusPOS.Domain           Basket and product domain model
src/NexusPOS.Infrastructure   Mock hardware and external service adapters
tests/NexusPOS.Tests          Lightweight executable test harness
```

## Requirements

- .NET 10 SDK
- Windows for the WPF Shell
- Visual Studio 2022 or VS Code
- Docker Desktop if running the Aspire AppHost with future services

## Run

Run the WPF checkout shell directly:

```bash
dotnet run --project src/NexusPOS.Shell/NexusPOS.Shell.csproj
```

Or run through Aspire:

```bash
dotnet run --project NexusPOS.AppHost/NexusPOS.AppHost.csproj
```

## Test

```bash
dotnet run --project tests/NexusPOS.Tests/NexusPOS.Tests.csproj
dotnet build NexusPOS.slnx
```

## Current Roadmap

- Add VAT/tax rules to the pricing service.
- Move promotions and product fixtures into configurable pricing data.
- Add a realistic card-terminal polling flow.
- Persist completed transactions to local storage for offline operation.
- Add staff approval flows for restricted items, coupons, and bagging-area exceptions.

## Notes

This is an educational retail POS prototype and is not affiliated with Tesco PLC. Tesco branding cues are used only to model a familiar UK supermarket checkout experience.
