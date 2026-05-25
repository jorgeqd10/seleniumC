# Raffle UI Tests – Copilot & Contributor Guide

## Project Overview

This is a **Selenium-based UI test suite** for the St. Jude Raffle application, built on **.NET 8** with **xUnit** as the test runner.
The application under test is a web-based raffle management system hosted at `https://services.qa.stjude.org/raffle`.

---

## Solution Structure

```
src/
├── Common/                         # Shared utilities and configuration
│   └── variables.json              # Runtime configuration (URLs, test data, polling settings)
├── Infrastructure/
│   └── Selenium/
│       ├── Drivers/                # WebDriver implementations (e.g. ChromeDriver)
│       └── Extensions/             # IWebDriver and IWebElement extension methods
├── PageObjectModels/               # Page Object Model layer
│   ├── xpathconfig.json            # All XPath selectors (centralised)
│   ├── XPathConfig.cs              # Typed accessor for xpathconfig.json
│   ├── CommonPageObject.cs         # Shared UI elements (popups, close buttons)
│   └── Main/
│       ├── Widgets/                # Widget-level page objects (Main page widgets)
│       ├── ConstituentLookUp/      # Constituent look-up and overview page objects
│       ├── CreditCardPurchasePageObject.cs
│       └── PrintingPagePageObject.cs
├── Services/
│   ├── Models/                     # Domain models used across tests (Constituent, CreditCard)
│   ├── Api/
│   │   ├── Raffle/                 # API clients (InventoriesApi, ApiBase)
│   │   └── Models/Commands/        # API request command objects
│   ├── RandomService.cs            # Random data generators
│   └── IDriverProvider.cs / DriverProvider.cs / UsersRegister.cs
├── Steps/
│   ├── StepsBase.cs                # Abstract base for all step classes
│   ├── DriverActionsSteps.cs       # Navigation and browser control steps
│   ├── RaffleCreateSteps.cs        # API-driven raffle creation steps
│   ├── Basic/                      # Atomic, single-page step classes
│   │   ├── CommonPageSteps.cs
│   │   ├── MainPageSteps.cs
│   │   ├── ConstituentLookUpPageSteps.cs
│   │   ├── ConstituentOverviewPageSteps.cs
│   │   ├── CreditCardPurchasePageSteps.cs
│   │   └── PrintingPageSteps.cs
│   └── Composite/                  # Multi-page orchestration step classes
│       ├── CreditCardPurchaseCompositeSteps.cs
│       ├── ConstituentManagementCompositeSteps.cs
│       └── PrintingCompositeSteps.cs
└── Tests/
    ├── Startup.cs                   # DI container configuration (xUnit + Xunit.DependencyInjection)
    ├── Setup/
    │   └── TestBase.cs             # Abstract base for all test classes
    └── Constituents/               # Test classes grouped by feature area
        ├── SearchAndFiltering/
        └── ConstituentOverview/
```

---

## General Coding Rules

- Do **not** add comments to code. The only exception is when a comment is truly unavoidable (e.g. explaining a mandatory `Thread.Sleep`); in that case the comment **must be written in English**.

---

## Architecture & Design Patterns

### Three-Layer Architecture

The test suite follows a strict three-layer architecture. Every layer has a single responsibility.

| Layer | Namespace | Responsibility |
|---|---|---|
| **Page Object Model (POM)** | `UiTests.PageObjectModels` | Encapsulates all Selenium interactions; exposes strongly-typed methods to interact with a single page or widget. Never contains assertions. |
| **Steps** | `UiTests.Steps` | Orchestrates POM calls into meaningful test actions. Steps are split into **Basic** (single-page, single-action) and **Composite** (multi-action workflows that may span multiple pages). Assertions (`Shouldly`) live here. |
| **Tests** | `UiTests.Tests` | xUnit test classes. Contain only test method bodies that chain step calls. No direct Selenium or POM usage. |

### Page Object Model rules

- Each page object inherits from `PageObjectBase`.
- All XPath selectors are stored **exclusively** in `src/PageObjectModels/xpathconfig.json`. Never hard-code XPath strings inside C# files.
- XPaths are retrieved via `XPathConfig.GetValue("Section:Key")`.
- Dynamic XPaths use `TOKEN_` prefixed placeholders (e.g. `TOKEN_TAB_NAME`, `TOKEN_PURCHASE_NUMBER`) replaced with `.Replace(...)` at runtime.

#### xpathconfig.json key naming

Key names must include a type prefix that reflects the element type:

| Prefix | Element type |
|---|---|
| `Text{ElementIdentificator}` | Any text-bearing element (div, p, span, etc.) |
| `Select{ElementIdentificator}` | Dropdown / select elements |
| `Input{ElementIdentificator}` | Input fields |
| `Button{ElementIdentificator}` | Buttons and clickable controls |
| `Table{ElementIdentificator}` | Tables (including div-based tables) |
| `Label{ElementIdentificator}` | Label elements |

The rule of thumb is to follow the convention above; exceptions are allowed after review.

#### C# property and method naming in page objects

- The **property name** (the `private` XPath-backed field) must match the **most-nested key** in `xpathconfig.json`.
  - Example: key `Main:Widgets:ConstituentLookUp:SelectSearchBy` → property name `SelectSearchBy`.
- Public method names follow the pattern **`{ElementInteracted}{Action}`**, where `{Action}` is one of:

| Action suffix | Meaning / implementation |
|---|---|
| `Click` | Clicks the element. Always use the `ClickManaged()` extension method — it handles scroll-to-element and transient exceptions (e.g. element not yet interactable after page load). |
| `GetText` | Reads display text, typically via `.GetAttribute("innerHTML")!`; may also be used to read a select's selected option text via `select.SelectedOption.Text`. |
| `GetValue` | Reads the element's value attribute, typically via `.GetAttribute("value")`. |
| `Enter` | Types text into an input using `SendTextWithClear(string text)`. |

- Additional action suffixes already in use: `SelectByText`, `Displayed` (returns `bool`). Follow the same `{ElementInteracted}{Action}` pattern for any new actions.
- Element properties are `private`; only the public action methods are exposed.

### Steps rules

- All step classes inherit from `StepsBase`.
- Step method names follow the **Given / When / Then** convention as a prefix:
  - `GivenXxx` — preconditions (rarely used; most setup is done via API)
  - `WhenXxx` — actions / interactions
  - `ThenXxx` — assertions using `Shouldly`
- **Basic steps** (in `Steps/Basic/`) operate on a single page object only.
- **Composite steps** (in `Steps/Composite/`) group multiple actions into a single reusable workflow. While they often span multiple pages, the defining characteristic is that they encapsulate a sequence of actions that would otherwise be repeated inline across tests (e.g. "make a phone purchase", "add and complete a task").
- Composite step classes compose Basic step instances directly in their constructor.
- Step methods within a class are grouped under `#region When` and `#region Then`.

### Test class rules

- All test classes inherit from `TestBase`.
- `TestBase` owns and initialises all step class instances. Tests never instantiate steps directly.
- Test methods use only the step objects already provided by `TestBase`.
- Use `[Fact]` for single-scenario tests and `[Theory]` + `[InlineData]` for data-driven tests.
- Optionally annotate tests with `[Description("...")]` to describe the expected behaviour in plain English.
- Tests that depend on pre-existing seeded data must be decorated with `[Trait("ExistingDataDependency", "true")]`.
- Never add `Thread.Sleep` without an inline comment explaining why it is unavoidable.

---

## Configuration

### variables.json (`src/Common/variables.json`)

Runtime configuration loaded via `Variables.GetValue("Key:SubKey")`:

| Key | Purpose |
|---|---|
| `Environment:RaffleBaseUrl` | Base URL of the application under test |
| `Environment:PreCreateRaffleIds:*` | GUIDs for pre-seeded raffles used by data-dependent tests |
| `DriverSetup:Headless` | Run Chrome headless (`true`/`false`) |
| `DriverSetup:UserUserDataDir` | Whether to use a custom Chrome user data directory |
| `TestData:CreditCard:Visa:Number` | Test Visa card number |
| `TestData:Constituent:Tennessee:ZipCode` | Zip code for Tennessee-based constituents |
| `Polling:SelectPopulateDefaultTimeout` | Timeout (ms) for dropdown population polling |
| `Polling:SelectPopulatePollingInterval` | Interval (ms) for dropdown population polling |
| `Api:RaffleApi:BaseUrl` | Raffle REST API base URL |
| `Api:BasicClient:*` | OAuth2 client credentials config for API authentication |

### xpathconfig.json (`src/PageObjectModels/xpathconfig.json`)

Hierarchical JSON file that maps control names to XPath expressions.
Key structure:

```
OktaLogin         → login-page controls
Common            → shared UI elements (popups, close button)
Main
  Widgets         → CreditCardPurchase, PrintingOverview, ConstituentLookUp widgets
  CreditCardPurchase → full purchase form
  PrintingPage    → printing workflow controls
  ConstituentLookUp → constituent table and filter controls
    ConstituentOverview → constituent detail page controls
```

### Startup.cs (`src/Tests/Startup.cs`)

DI is configured via `Xunit.DependencyInjection`. Services registered:

- `IUsersRegister` → `UsersRegister` (Singleton) — manages user credentials for Okta login
- `IDriverProvider` → `DriverProvider` (Scoped) — manages WebDriver lifecycle per test
- `InventoriesApi` (Singleton) — REST API client for raffle inventory operations

> **Local secrets**: Environment variables are **never** hard-coded in `Startup.cs`. See [Local Development Setup](#local-development-setup) below.

---

## Local Development Setup

Environment variables required by the test suite (e.g. passwords, API client credentials) are **never** stored in source-controlled files. The pipeline injects them automatically; for local runs a gitignored override file is used instead.

### Files

| File | Committed | Purpose |
|---|---|---|
| `src/Tests/appsettings.json` | ✅ Yes | Template — defines all keys with `"FILL_ENV_VAR"` as placeholder values and sets `"UseLocalSettings": false` |
| `src/Tests/appsettings.Local.json` | ❌ No (gitignored) | Developer-local override — contains real secret values and sets `"UseLocalSettings": true` |

### First-time setup

1. Copy `src/Tests/appsettings.json` → `src/Tests/appsettings.Local.json`.
2. Replace every `"FILL_ENV_VAR"` value with the real secret.
3. `appsettings.Local.json` is already listed in `.gitignore` — **never force-add it**.

### How it works

`Startup.cs` loads both files via `IConfiguration` (the local file is optional and overrides the base). When `UseLocalSettings` resolves to `true`, every entry under `LocalEnvVariables` is written to `Environment` before the DI container is built:

```json
// appsettings.Local.json
{
  "UseLocalSettings": true,
  "LocalEnvVariables": {
    "SvctemPassword": "<real value>",
    "ApiBasicClientId": "<real value>",
    "ApiBasicClientSecret": "<real value>"
  }
}
```

> **Never set `UseLocalSettings: true` in `appsettings.json`** — that would cause the suite to fail in CI/CD where the local file does not exist.

### Adding a new secret

1. Add the key with `"FILL_ENV_VAR"` as value to `appsettings.json` under `LocalEnvVariables`.
2. Add the same key with the real value to your local `appsettings.Local.json`.
3. Consume it in code via `Environment.GetEnvironmentVariable("YourKey")`.

---

## Infrastructure

### WebDriver Extensions (`Infrastructure/Selenium/Extensions/`)

Never use raw Selenium `FindElement` or `Click` in page objects. Always use the extension methods:

| Extension | Description |
|---|---|
| `driver.FindElement(string xpath)` | Polls up to 40 s for element to appear |
| `driver.Displayed(string xpath, int timeoutMs)` | Returns `bool`; never throws |
| `driver.WaitForDisplayed(string xpath, int timeoutMs)` | Throws if element not visible within timeout |
| `driver.WaitForNotDisplayed(string xpath)` | Waits for element to disappear |
| `element.ClickManaged()` | Scrolls to element, retries on transient Selenium exceptions |
| `element.SendTextWithClear(string text)` | Ctrl+A, Backspace, then types; scrolls first |
| `element.SendDate(DateTime date)` | Types a date into a date-picker input |
| `element.SetCheckDataCheckedAttributeElement(bool check)` | Sets checkbox state via `data-checked` attribute |
| `element.ScrollIntoView()` | Scrolls element to centre of viewport |

### Polling (`PollingUtils.WaitUntil`)

Use `PollingUtils.WaitUntil(action, condition, timeoutMs, intervalMs)` for any retry loop.
It is used internally by the WebDriver extensions and can also be called directly in step classes for complex polling scenarios (e.g. waiting for a table row to appear after a background job completes). Polling steps that wait for backend processing should include a `WhenRefreshPage()` call inside the loop.

---

## Domain Models

### `Constituent`

Created via the static factory method:

```csharp
Constituent constituent = Constituent.Create("Tennessee");
```

Generates random `FirstName`, `LastName`, `PhoneNumber`, and `StreetAddress`. Uses the state-specific `ZipCode` from `variables.json`.

### `CreditCard`

```csharp
CreditCard creditCard = CreditCard.CreateValidVisa();
```

Uses the Visa test card number from `variables.json` with the current year as expiration.

---

## Raffle Setup

Most tests that create data dynamically call `RaffleCreateSteps.WhenCreateActiveRaffle()`, which:

1. Creates a base raffle — `POST Inventories/base`
2. Updates ticket configuration — `PUT Inventories/{id}/adminInfo/tickets`
3. Creates PDF templates — `PUT Inventories/{id}/templates`
4. Updates bank information — `PUT Inventories/{id}/bankInfo`
5. Activates the raffle — `PUT Inventories/{id}/base`

The returned `Guid` (`eventFeatureId`) is passed to `DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId)`.

---

## Naming Conventions

- **Types** (classes, interfaces, enums): `PascalCase`
- **Interfaces**: prefix with `I` (e.g. `IDriverProvider`)
- **Methods and properties**: `PascalCase`
- **Private fields**: `_camelCase`
- **Local variables**: `camelCase`

### Step method naming examples

```
WhenNavigateToRaffleWithId(Guid eventFeatureId)
WhenMakePhonePurchase(string ticketAmount, Constituent constituent, CreditCard creditCard)
ThenConstituentsTableRowsCountIsEqualTo(int count)
ThenHistoryTicketRecordDateHasValidDateTimeFormat(int ticketNumber, string operation, int recordNumber, string format)
```

### Page object method naming examples

```
ButtonPurchaseTicketClick()
InputFirstNameEnter(string text)
SelectStateSelectByText(string text)
TextHistoryCreatedByGetText()          // reads innerHTML
TableConstituentsGetRowsCount()
CheckboxXxxSet(bool check)
ButtonXxxDisplayed()                   // returns bool
```

---

## Writing a New Test

### Standard flow

1. Call `RaffleCreateSteps.WhenCreateActiveRaffle()` if a fresh raffle is needed.
2. `DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId)`.
3. `OktaLoginSteps.WhenLogin("RaffleEngineer")`.
4. Call `When`-prefixed step methods to perform actions.
5. Call `Then`-prefixed step methods to assert outcomes.

### Adding a new UI interaction that has no step yet

1. Add the XPath to `xpathconfig.json` under the correct hierarchy node.
2. Add a `private` element property and a `public` action method to the relevant Page Object class.
3. Add a `WhenXxx` or `ThenXxx` method to the corresponding Basic step class.
4. If the interaction spans multiple pages, add or extend a Composite step class.
5. Register any new step class in `TestBase` if it needs to be available to all tests.
6. Use the new step in the test.

---

## Common Patterns

### Polling for async backend updates

```csharp
// Step class — polls with page refresh until element appears
bool displaySuccess = PollingUtils.WaitUntil(
    () =>
    {
        _driverActionsSteps.WhenRefreshPage();
        return _pageObject.SomeElementDisplayed();
    },
    isDisplayed => isDisplayed,
    pollingTimeoutMs: 300_000,
    pollingIntervalMs: 10_000);

displaySuccess.ShouldBeTrue("Descriptive failure message");
```

### Date/time assertions with timezone handling

UI time strings contain `CST`/`CDT` abbreviations that `DateTime.TryParseExact` does not understand. Always normalise before parsing:

```csharp
string normalised = rawTime.Replace("CST", "-6").Replace("CDT", "-5");
DateTime.TryParseExact(normalised, "hh:mm:ss tt z", CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
    .ShouldBeTrue($"Expected valid time format: {rawTime}");
```

### Dismissing popup notifications

After any action that triggers a toast notification:

```csharp
CommonPageSteps.WhenCloseAllPopupStatus();
```

This waits for the first popup to appear, then loops until all are dismissed.

---

## Chrome Driver Setup

`ChromeDriver` initialises Chrome with:
- `--start-maximized`, `--disable-notifications`, `--disable-web-security`
- Autofill disabled via user profile preference
- Optional `--headless` (controlled by `DriverSetup:Headless` in `variables.json`)
- Optional custom user data directory (controlled by `DriverSetup:UserUserDataDir`)

The driver is scoped per test via `IDriverProvider`. `TestBase.Dispose()` calls `IDriverProvider.Dispose()`, which quits the browser after every test.

---

## Do's and Don'ts

| ✅ Do | ❌ Don't |
|---|---|
| Store all XPaths in `xpathconfig.json` | Hard-code XPath strings in C# |
| Use `ClickManaged()` and `SendTextWithClear()` | Use raw `.Click()` or `.SendKeys()` directly |
| Use `PollingUtils.WaitUntil` for retry loops | Use `Thread.Sleep` without an explanatory comment |
| Use `Shouldly` for assertions inside step classes | Assert inside test methods or page objects |
| Keep test method bodies thin — only step calls | Put logic or assertions directly inside test methods |
| Use Composite steps for multi-page workflows | Repeat multi-step sequences inline across tests |
| Tag data-dependent tests with `[Trait("ExistingDataDependency", "true")]` | Run data-dependent tests without the required seed data |
| Group step methods under `#region When` / `#region Then` | Mix When and Then methods without region separation |
