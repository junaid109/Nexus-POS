# NexusPOS

A self-service supermarket checkout built with **.NET 10 and WPF**, using clean architecture (Domain, Application, Infrastructure, Shell) and MVVM.

The till runs a complete customer visit: scan items or pick loose fruit, veg and bakery from the screen, add a member card for member prices, deal with an "unexpected item in the bagging area", pay by card or cash, and get a receipt. Colleagues sign in with a PIN to approve the bagging area, void the basket or reset the till.

The shop, **Nexus Market**, is a fictional brand created for this project.

![Scan screen with a member basket](docs/screenshots/03-scan-basket.png)

## Screens

| | |
|---|---|
| ![Welcome](docs/screenshots/01-welcome.png) **Welcome** | ![Empty basket](docs/screenshots/02-scan-empty.png) **Scan and look up items** |
| ![Unexpected item](docs/screenshots/04-unexpected-item.png) **Bagging-area alert** | ![Colleague PIN](docs/screenshots/05-colleague-pin.png) **Colleague sign-in** |
| ![Colleague menu](docs/screenshots/06-colleague-menu.png) **Colleague menu** | ![Member card](docs/screenshots/07-member-card.png) **Member card** |
| ![Payment](docs/screenshots/08-payment.png) **Choose payment** | ![Card reader](docs/screenshots/09-card-reader.png) **Card reader** |
| ![Cash](docs/screenshots/10-cash.png) **Cash** | ![Thank you](docs/screenshots/11-thank-you.png) **Receipt** |

## What it does

- **Basket and pricing**: multi-buy offers (milk is 2 for £2.60), member prices that apply once a member card is added, and the best price chosen per line. Savings show live on the basket and receipt.
- **Bagging-area security**: the scale reading is checked against the expected weight of the basket. On a mismatch, Pay is blocked until a colleague approves.
- **Member card**: on-screen keypad lookup. Prices update as soon as the card is added, and points are earned on payment.
- **Payments**: card through a payment-terminal abstraction (the till never sees card numbers), or cash with running "inserted" and "still to pay" totals and change due.
- **Colleague tools**: PIN sign-in, approve the bagging area, void the basket, reset the till.
- **Kiosk-ready UI**: designed on a 1920×1080 canvas and scaled to any screen, with large touch targets, a consistent theme, and an automatic return to the welcome screen after payment.

## Architecture

```text
NexusPOS.AppHost              .NET Aspire orchestration entry point
NexusPOS.ServiceDefaults      Shared telemetry, resilience and service defaults
src/NexusPOS.Domain           Basket, BasketItem, Product (no dependencies)
src/NexusPOS.Application      CheckoutSession, PricingService, WeightValidationService,
                              ports: scanner, scale, catalogue, loyalty, payment terminal
src/NexusPOS.Infrastructure   Simulated hardware and back-office adapters
src/NexusPOS.Shell            WPF views, view models (CommunityToolkit.Mvvm), theme
tests/NexusPOS.Tests          Executable test harness for pricing, weights and checkout
```

`CheckoutSession` owns one customer's visit: basket, member, bagging-area state and receipt. Every screen reads from it, so nothing is lost when moving between screens. Hardware and external services sit behind interfaces in the Application layer. The simulated versions in Infrastructure can be swapped for real scanner, scale and payment SDK adapters without touching the UI.

## Run

Requires the .NET 10 SDK on Windows.

```bash
dotnet run --project src/NexusPOS.Shell
```

- `--kiosk` starts full screen like a real till. Press `F11` to toggle, or `Esc` to leave.
- **Demo controls** on the scan screen stand in for hardware: *Simulate barcode scan* and *Put unscanned item in bag*. On the cash screen, tap a note or coin to "insert" it.
- **Demo data**: member cards `1234` (Alex) and `9999` (Sam); colleague PIN `1234`.

Or run through Aspire:

```bash
dotnet run --project NexusPOS.AppHost
```

## Test

```bash
dotnet run --project tests/NexusPOS.Tests
```

## Screenshots

The screenshots above come from the app itself, not from hand-made mock-ups. This command walks through a scripted shop and saves every screen as a PNG:

```bash
dotnet run --project src/NexusPOS.Shell -- --capture docs/screenshots
```

## Roadmap

- Replace the console harness with xUnit, and add view-model tests.
- An ASP.NET Core API for the catalogue, prices, members and sales, with the till syncing prices and posting completed sales.
- Offline-first storage on the till (SQLite) with an outbox for completed sales.
- VAT per line, age-restricted items with colleague approval, and coupons.
- A real card-terminal SDK in test mode, and receipt printing.

## Notes

This is a portfolio project. Nexus Market and all product names are fictional.
