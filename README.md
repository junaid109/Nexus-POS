# Tillwise: self-checkout for supermarkets

A self-service supermarket checkout built with **.NET 10 and WPF**, using clean architecture (Domain, Application, Infrastructure, UI) and MVVM.

A customer can scan items, browse or search for anything without a barcode, add a loyalty card for member prices, deal with an "unexpected item in the bagging area", and pay by card or cash with a receipt at the end. Colleagues sign in with a PIN to approve the bagging area, empty the basket or reset the till.

![Tillwise home screen with a basket](docs/screenshots/02-basket.png)

## Try it

**Download:** grab `Tillwise-win-x64.zip` from the [Releases](../../releases) page, unzip it and run `Tillwise.exe`. It's a single file and runs on Windows 10/11 without installing anything. The app isn't code-signed, so Windows SmartScreen may warn you: choose *More info*, then *Run anyway*.

**Demo data:**
- Loyalty cards: `1234` (Alex) or `9999` (Sam)
- Colleague PIN: `1234`
- *Scan an Item* simulates a barcode scanner, and *DEMO · Unscanned item in bag* simulates an item placed in the bag without being scanned.

## Screens

| | |
|---|---|
| ![Home](docs/screenshots/01-home.png) **Home** | ![Category](docs/screenshots/03-category.png) **Browse a category** |
| ![Search](docs/screenshots/04-search.png) **Search with on-screen keyboard** | ![Unexpected item](docs/screenshots/05-unexpected-item.png) **Bagging-area alert** |
| ![Colleague PIN](docs/screenshots/06-colleague-pin.png) **Colleague sign-in** | ![Colleague menu](docs/screenshots/07-colleague-menu.png) **Colleague menu** |
| ![Loyalty card](docs/screenshots/08-loyalty-card.png) **Loyalty card** | ![Payment](docs/screenshots/09-payment.png) **Choose payment** |
| ![Card reader](docs/screenshots/10-card-reader.png) **Card reader** | ![Cash](docs/screenshots/11-cash.png) **Cash** |
| ![Receipt](docs/screenshots/12-thank-you.png) **Receipt** | |

## What it does

- **Basket and pricing:** quantity steppers, multi-buy offers (milk is 2 for £2.60), member prices once a loyalty card is added, the best price picked for each line, and live savings.
- **Browse and search:** 9 categories with illustrated tiles, plus search with an on-screen keyboard.
- **Bagging-area security:** the scale reading is checked against the expected basket weight. On a mismatch, payment is blocked until a colleague approves.
- **Payments:** card through a payment-terminal abstraction (the till never sees card numbers), or cash with running totals and change.
- **Colleague tools:** PIN sign-in, approve the bagging area, empty the basket, reset the till.
- **Motion:** screen transitions, basket rows that slide in, an "Added" toast, a pulse on the total, a sweeping scanner beam, and pop-in modals and tick.
- **Kiosk-ready:** designed on a 1920×1080 canvas and scaled to any screen. `--kiosk` runs it full screen.

## Architecture

```text
src/NexusPOS.Domain           Basket, BasketItem, Product (no dependencies)
src/NexusPOS.Application      CheckoutSession, PricingService, WeightValidationService,
                              ports: scanner, scale, catalogue, loyalty, payment terminal
src/NexusPOS.Infrastructure   Simulated hardware and back-office adapters
src/NexusPOS.Shell            WPF views, view models (CommunityToolkit.Mvvm), theme, illustrations
tests/NexusPOS.Tests          Executable test harness for pricing, weights and checkout
NexusPOS.AppHost              .NET Aspire orchestration entry point
NexusPOS.ServiceDefaults      Shared telemetry and resilience defaults
```

`CheckoutSession` owns one customer's visit: basket, member, bagging-area state and receipt. Hardware and external services sit behind interfaces, so the simulated versions can be swapped for real scanner, scale and payment SDK adapters without touching the UI.

## Develop

Requires the .NET 10 SDK on Windows.

```bash
dotnet run --project src/NexusPOS.Shell            # windowed
dotnet run --project src/NexusPOS.Shell -- --kiosk # full screen (F11 toggles, Esc leaves)
dotnet run --project tests/NexusPOS.Tests          # tests
```

The screenshots come from the app itself. This command walks through a scripted shop and saves every screen:

```bash
dotnet run --project src/NexusPOS.Shell -- --capture docs/screenshots
```

## Releasing

GitHub Actions builds and tests every push (`.github/workflows/ci.yml`). To publish a new download, push a version tag:

```bash
git tag v1.0.0
git push origin v1.0.0
```

`.github/workflows/release.yml` then builds a self-contained `Tillwise.exe` and attaches it to a GitHub Release. This is free for public repositories.

## Roadmap

- xUnit tests, including view-model tests.
- An ASP.NET Core API for the catalogue, prices, members and sales, with offline-first sync from the till (SQLite and an outbox).
- VAT per line, age-restricted items, coupons and receipt printing.
- A web demo (for example Blazor WebAssembly on GitHub Pages) so people can try it in a browser.

## Notes

This is a portfolio project. Tillwise and every product name in it are fictional.
