# BindOpen.Logging — Structured & Hierarchical Event Logging

**BindOpen.Logging** (comprising `BindOpen.Logging`, `BindOpen.Logging.Dtos`, and `BindOpen.Logging.Relational`) is the observability and diagnostic layer of **BindOpen.Kernel**. Unlike flat text loggers, it models execution traces as structured, hierarchical trees of events (`IBdoLog` / `IBdoLogEvent`) enriched with typed metadata (`IBdoMetaSet`), severity levels, result codes, and pluggable handlers.

---

## 1. Core Architecture & Packages

| Package | Role | Key Types |
| :--- | :--- | :--- |
| **`BindOpen.Logging`** | Core logging model, event tree, filters & handlers | `BdoLogging`, `IBdoLog`, `BdoLog`, `IBdoLogEvent`, `BdoEventKinds`, `IBdoLogHandler`, `IBdoLogFilter`. |
| **`BindOpen.Logging.Dtos`** | Serialization & transport contracts | `LogDto`, `LogEventDto`, `ToDto()`, `ToPoco()`, `SaveJson()`, `SaveXml()`. |
| **`BindOpen.Logging.Relational`** | Entity Framework Core persistence | `LogDbContext`, `LogDb`, `LogEventDb`, `LogDbConverter`. |

---

## 2. Core Concepts & Event Hierarchy

In BindOpen, an `IBdoLog` is passed through method calls (such as extension loading, validation, connector opening, or task execution) to collect structured diagnostics without throwing premature exceptions.

| Interface / Type | Role | Key Characteristics |
| :--- | :--- | :--- |
| **`IBdoLog`** | Root or nested log container | Holds `Identifier`, `Name`, `Events` (`IList<IBdoLogEvent>`), `Detail` (`IBdoMetaSet`), `Handlers`, and helper methods (`AddMessage`, `AddWarning`, `AddError`, `HasEvent`). |
| **`IBdoLogEvent`** | Individual log entry or sub-log | Records `Kind` (`BdoEventKinds`), `Title`, `Description`, `Date`, `ResultCode`, `Detail` (`IBdoMetaSet`), `Exception`, and nested child events (`Children` / sub-logs). |
| **`BdoEventKinds`** | Event severity / category | `None`, `Message` (info), `Warning`, `Error`, `Critical`, `Debug`, `Trace`, `Exception`, `Checkpoint`. |
| **`IBdoLogHandler`** | Real-time output sink | Receives events as they are added (e.g., console output, file writer, custom telemetry bridge). |
| **`IBdoLogFilter`** | Event filtering rule | Filters which events are recorded or forwarded based on `BdoEventKinds`, result codes, or metadata criteria. |

---

## 3. Creating & Recording Logs (`BdoLogging`)

`BdoLogging` provides static factory methods, paired with fluent builders and extension methods in `BindOpen.Logging`.

### 3.1. Basic & Structured Event Logging

```csharp
using System;
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Logging;

// 1. Create a structured log with contextual metadata
IBdoLog log = BdoLogging.NewLog("order-import")
    .WithDetail(
        ("environment", DataValueTypes.Text, "production"),
        ("batchId", DataValueTypes.Integer, 4082));

// 2. Record events at different severity levels
log.AddMessage("Import pipeline started");
log.AddWarning("Missing optional 'region' column on row 14", resultCode: "WARN_MISSING_COL");
log.AddError("Failed to parse customer record", description: "Invalid ISO country code 'XX'");

// 3. Record exceptions with full context
try
{
    // ... operation
}
catch (Exception ex)
{
    log.AddException(ex, title: "Database connection failed");
}

```

### 3.2. Enriching Events with Typed Metadata (`Detail`)

Because `BindOpen.Logging` builds directly on `BindOpen.Data`, every log or log event can attach an `IBdoMetaSet` (`Detail`) carrying structured key-value pairs:

```csharp
using BindOpen.Data;
using BindOpen.Logging;

log.AddEvent(
    BdoEventKinds.Warning,
    title: "Rate limit threshold approached",
    detail: BdoData.NewSet()
        .With(("currentRpm", 950), ("maxRpm", 1000), ("endpoint", "/v1/orders")));

```

---

## 4. Hierarchical Sub-Logs & Operation Scoping

Complex workflows (such as loading multiple assemblies or running multi-step tasks) can isolate step-level diagnostics in child logs (`NewSubLog` / `AddChild`) while preserving a unified parent-child tree:

```csharp
using BindOpen.Logging;

var rootLog = BdoLogging.NewLog("daily-sync");

// Create a child log scoped to a specific sub-operation
var stepLog = rootLog.NewSubLog("sync-customers");
stepLog.AddMessage("Fetching remote records...");
stepLog.AddError("Timeout on page 3");

// Inspect errors across the log hierarchy
bool stepFailed = stepLog.HasEvent(BdoEventKinds.Error, BdoEventKinds.Critical, BdoEventKinds.Exception);
bool anyFailure = rootLog.HasEvent(
    new[] { BdoEventKinds.Error, BdoEventKinds.Critical, BdoEventKinds.Exception },
    includeChildren: true); // true

```

---

## 5. Handlers & Filtering

Handlers allow logs to stream events in real time to external destinations (console, files, monitoring systems) while still retaining the in-memory `IBdoLog` tree for inspection or serialization.

```csharp
using BindOpen.Logging;

var log = BdoLogging.NewLog("service-host")
    .WithHandlers(
        BdoLogging.NewConsoleHandler(minLevel: BdoEventKinds.Warning));

log.AddMessage("Internal heartbeat"); // Retained in log.Events, skipped by console handler
log.AddError("Disk quota exceeded");   // Retained in log.Events AND written to console

```

---

## 6. Serialization & Relational Persistence

### 6.1. JSON & XML Round-Trip (`BindOpen.Logging.Dtos`)

```csharp
using BindOpen.Dtos;
using BindOpen.Logging;
using BindOpen.Logging.Dtos;

// Convert domain log to LogDto and export
LogDto dto = log.ToDto();
dto.SaveJson("execution-log.json");
dto.SaveXml("execution-log.xml");

// Reload back into an IBdoLog instance
IBdoLog restoredLog = JsonHelper.LoadJson<LogDto>("execution-log.json").ToPoco();

```

### 6.2. Database Persistence (`BindOpen.Logging.Relational`)

Logs and their nested event trees can be persisted to a relational database via Entity Framework Core (`LogDbContext`):

```csharp
using BindOpen.Logging.Relational;

using var dbContext = new LogDbContext(dbOptions);
dbContext.Upsert(log);
await dbContext.SaveChangesAsync();

```

---

## 7. Key Namespaces & Usage Guidelines

| Namespace | Contents |
| --- | --- |
| `BindOpen.Logging` | Static factory `BdoLogging`, `BdoLog`, `BdoLogEvent`, `BdoEventKinds`, `HasEvent`, `AddMessage` / `AddWarning` / `AddError` / `AddException`. |
| `BindOpen.Logging.Handlers` | Built-in and custom `IBdoLogHandler` implementations (console, text, composite). |
| `BindOpen.Logging.Filters` | Event filtering predicates (`IBdoLogFilter`). |
| `BindOpen.Logging.Dtos` | `LogDto`, `LogEventDto`, and `ToDto()` / `ToPoco()` converters. |
| `BindOpen.Logging.Relational` | `LogDbContext`, `LogDb`, `LogEventDb`, and EF Core converters. |

### Usage Guidelines

1. **Pass `IBdoLog` instead of throwing for recoverable issues**: Kernel APIs (`LoadExtensions`, `CreateConnector`, `CreateTask`, `Validator.Check`) accept an optional `IBdoLog log = null` parameter. Always supply a log instance during startup and batch jobs so warnings and non-fatal errors are aggregated cleanly.
2. **Use `HasEvent(...)` to verify operation outcome**: Check `log.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception)` (with `includeChildren: true` when using sub-logs) after calling kernel operations to determine whether initialization or validation succeeded.
3. **Prefer `Detail` metadata over string interpolation for structured fields**: Attach queryable values (IDs, counts, endpoints) to `Detail` via `BdoData.NewSet().With(...)` so downstream DTO consumers and relational queries can filter on them without parsing log messages.

```
