
# BindOpen.Logging — Structured & Hierarchical Event Logging

**BindOpen.Logging** (comprising `BindOpen.Logging`, `BindOpen.Logging.Dtos`, and `BindOpen.Logging.Relational`) is the observability and diagnostic layer of **BindOpen.Kernel**. Unlike flat text loggers, it models execution traces as thread-safe, hierarchical trees of events (`IBdoLog` / `IBdoLogEvent`) enriched with typed metadata (`IBdoMetaSet`), severity levels, execution lifecycles (`IBdoProcessExecution`), and real-time upward-propagating listeners (`IBdoLogListener`).

---

## 1. Core Architecture & Packages

| Package | Role | Key Types |
| :--- | :--- | :--- |
| **`BindOpen.Abstractions`** | Core logging & execution contracts | `IBdoLog`, `IBdoEvent`, `IBdoLogListener`, `IBdoProcessExecution`, `BdoEventKinds`, `Criticalities`. |
| **`BindOpen.Logging`** | Thread-safe tree engine, real-time listeners, formatters & tree builder | `BdoLogging`, `BdoLog`, `BdoLogEvent`, `IBdoCompleteLog`, `NativeLoggerListener`, `DelegateLogListener`, `BdoLogTreeBuilder`, `BdoSnapLoggerFormater`. |
| **`BindOpen.Logging.Dtos`** | Serialization & transport contracts | `LogDto`, `LogEventDto`, `ToDto()`, `ToPoco()`, `SaveJson()`, `SaveXml()`. |
| **`BindOpen.Logging.Relational`** | Entity Framework Core persistence | `LogDbContext`, `LogDb`, `LogEventDb`, `LogDbConverter`. |

---

## 2. Core Concepts & Event Hierarchy

In BindOpen, an `IBdoLog` is passed through method calls (such as extension loading, validation, connector opening, or task execution) to collect structured diagnostics without throwing premature exceptions.

| Interface / Type | Role | Key Characteristics |
| :--- | :--- | :--- |
| **`IBdoLog` / `BdoLog`** | Thread-safe root or nested log node | Synchronized via `System.Threading.Lock`. Holds `Identifier`, `ParentId`, `RootId`, `Name`, `Title`, `_Events`, `Execution`, `Detail` (`IBdoMetaSet`), `Listeners`, and `EventFilter` (`Predicate<IBdoLogEvent>`). |
| **`IBdoLogEvent` / `BdoLogEvent`** | Individual log entry or sub-log wrapper | Records `Identifier`, `ParentId`, `Kind` (`BdoEventKinds`), `Title`, `Description`, `Date`, `ResultCode`, `Source`, `Detail` (`IBdoMetaSet`), `StackTraces`, and an optional nested child log (`Log`). |
| **`BdoEventKinds`** | Event severity / category | `None`, `Message`, `Warning`, `Error`, `Exception`, `Checkpoint`, `Any`. |
| **`IBdoLogListener`** | Real-time upward observer | Receives notifications (`OnEventAdded`, `OnExecutionUpdated`, `OnDetailUpdated`) propagated from any descendant node up to the root, along with the relative `depth`. |
| **`BdoLogTreeBuilder`** | Linear $O(n)$ flat-to-tree reconstructor | Rebuilds a full multi-level `BdoLog` hierarchy from flat structured log entries (`BdoFlatLogEntry`). |

---

## 3. Creating & Recording Logs (`BdoLogging`)

`BdoLogging` provides static factory methods, paired with fluent builders and extension methods in `BindOpen.Logging.Logs` and `BindOpen.Logging.Fluent`.

### 3.1. Basic & Structured Event Logging

```csharp
using System;
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;

// 1. Create a thread-safe structured log with contextual metadata
using var log = BdoLogging.NewLog()
    .WithName("order-import")
    .WithTitle("Order Import Pipeline")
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
using BindOpen.Data.Fluent;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;

log.InsertWarning(ev => ev
    .WithTitle("Rate limit threshold approached")
    .WithDetail(
        ("currentRpm", DataValueTypes.Integer, 950),
        ("maxRpm", DataValueTypes.Integer, 1000),
        ("endpoint", DataValueTypes.Text, "/v1/orders")));

```

---

## 4. Hierarchical Sub-Logs & Operation Scoping

Complex workflows (such as loading multiple assemblies or running multi-step tasks) can isolate step-level diagnostics in child logs (`InsertChild` / `AddChild`) while preserving a unified parent-child tree:

```csharp
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;

using var rootLog = BdoLogging.NewLog()
    .WithName("daily-sync");

// Create a child log scoped to a specific sub-operation
var stepLog = rootLog.InsertChild(BdoEventKinds.Message, "sync-customers");
stepLog.AddMessage("Fetching remote records...");
stepLog.AddError("Timeout on page 3");

// Inspect errors across the log hierarchy
bool stepFailed = stepLog.HasErrorOrException(isRecursive: false);
bool anyFailure = rootLog.HasEvent(
    isRecursive: true,
    BdoEventKinds.Error,
    BdoEventKinds.Exception); // true

```

---

## 5. Real-Time Listeners, Filtering & Structured Sinks (Serilog / OpenTelemetry)

Instead of maintaining heavy custom logger hierarchies, `BdoLog` uses **upward propagation**: any event, execution state change, or detail update on a child node bubbles up to listeners attached on ancestor nodes with its relative `depth`.

### 5.1. Inline Delegate Listeners & Event Filtering

```csharp
using System;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Logs;

using var log = BdoLogging.NewLog(ev => ev.Kind != BdoEventKinds.Checkpoint)
    .WithName("service-host")
    .OnEvent((ev, node, depth) =>
    {
        var indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}[{ev.Kind}] {ev.Title}");
    });

log.AddCheckpoint("Internal heartbeat"); // Filtered out by EventFilter
log.AddError("Disk quota exceeded");     // Retained in log._Events AND streamed to listener

```

### 5.2. Bridging to `Microsoft.Extensions.Logging` & Serilog

`NativeLoggerListener` forwards events to any `ILogger` (such as Serilog, Seq, or OpenTelemetry) and automatically opens a structured logging scope (`BeginScope`) carrying hierarchy correlation properties (`BdoEventId`, `BdoEventKind`, `BdoLogId`, `BdoParentLogId`, `BdoChildLogId`, `BdoRootLogId`, `BdoDepth`).

```csharp
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;

using var rootLog = BdoLogging.NewLog()
    .WithTitle("Batch Synchronization")
    .WithListener(loggerFactory); // Attaches NativeLoggerListener with structured scopes

var child = rootLog.InsertChild(BdoEventKinds.Message, "Partition 1");
child.AddError("Record validation failed");

```

### 5.3. Reconstructing Trees from Flat Logs (`BdoLogTreeBuilder`)

Flat structured entries exported from Serilog, NDJSON files, or message queues can be rebuilt into a hierarchical `BdoLog` tree in $O(n)$ time:

```csharp
using System.Collections.Generic;
using BindOpen.Logging;
using BindOpen.Logging.Logs;

IEnumerable<BdoFlatLogEntry> flatEntries = LoadFlatEntriesFromStore();
using BdoLog reconstructed = BdoLogTreeBuilder.BuildFromFlat(flatEntries, rootLogId);

bool hasErrors = reconstructed.HasError(isRecursive: true);

```

---

## 6. Serialization & Relational Persistence

### 6.1. JSON & XML Round-Trip (`BindOpen.Logging.Dtos`)

```csharp
using BindOpen.Dtos;
using BindOpen.Logging.Dtos;
using BindOpen.Logging.Logs;

// Convert domain log to LogDto and export
LogDto dto = log.ToDto();
dto.SaveJson("execution-log.json");
dto.SaveXml("execution-log.xml");

// Reload back into an IBdoCompleteLog instance
using var restoredLog = JsonHelper.LoadJson<LogDto>("execution-log.json").ToPoco();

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
| `BindOpen.Logging` | Static factory `BdoLogging`, `NativeLoggerListener`, `DelegateLogListener`, `BdoLogTreeBuilder`, `BdoFlatLogEntry`, `BdoProcessExecution`. |
| `BindOpen.Logging.Listeners` | `IBdoLogListener` contract (defined in `BindOpen.Abstractions`). |
| `BindOpen.Logging.Logs` | `IBdoLog`, `IBdoCompleteLog`, `BdoLog`, `HasEvent`, `HasError` / `HasWarning`, `AddMessage` / `AddWarning` / `AddError` / `AddException`, `InsertChild`. |
| `BindOpen.Logging.Events` | `IBdoEvent`, `IBdoLogEvent`, `BdoLogEvent`, `BdoConditionalEvent`, `BdoEventKinds`. |
| `BindOpen.Logging.Fluent` | Fluent builders (`WithListener`, `OnEvent`, `WithEventFilter`, `WithExecutionAsStarted`, `WithExecutionAsEnded`). |
| `BindOpen.Logging.Formatters` | `IBdoLoggerFormatter`, `BdoSnapLoggerFormater`. |
| `BindOpen.Logging.Dtos` | `LogDto`, `LogEventDto`, and `ToDto()` / `ToPoco()` converters. |
| `BindOpen.Logging.Relational` | `LogDbContext`, `LogDb`, `LogEventDb`, and EF Core converters. |

### Usage Guidelines

1. **Dispose root logs (`using var log = ...`)**: `BdoLog` recursively disposes child logs, events, stack traces, and metadata sets (`IBdoMetaSet`). Always wrap root log instances in a `using` block.
2. **Pass `IBdoLog` instead of throwing for recoverable issues**: Kernel APIs (`LoadExtensions`, `CreateConnector`, `CreateTask`, `Validator.Check`) accept an optional `IBdoLog log = null` parameter so warnings and non-fatal errors are aggregated cleanly across threads.
3. **Use `HasErrorOrException(isRecursive: true)` to verify operation outcome**: Check recursive error presence after calling kernel operations to determine whether multi-step initialization or validation succeeded.
4. **Prefer `Detail` metadata over string interpolation for structured fields**: Attach queryable values (IDs, counts, endpoints) to `Detail` via `.WithDetail(...)` so downstream DTO consumers and relational queries can filter on them without parsing log messages.
