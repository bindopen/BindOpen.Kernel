# BindOpen.Kernel __Publication.Version__ Update - __Publication.Date__

## New features & improvements

- [x] **Real-time listener-based logging & thread-safe `BdoLog`**:
  - Replaced the legacy `IBdoLogger` hierarchy (`BdoLogger<T>`, `BdoConsoleLogger`, `BdoTraceLogger`, `BdoExternalLogger<T>`) with the lightweight observer pattern via `IBdoLogListener`, `DelegateLogListener`, and `NativeLoggerListener`.
  - Added thread safety in `BdoLog` using `System.Threading.Lock` and immutable snapshots for event and listener reads.
  - Added hierarchical correlation IDs (`Identifier`, `ParentId`, `RootId`) and structured `ILogger` scopes (`BdoRootLogId`, `BdoLogId`, `BdoParentLogId`, `BdoChildLogId`, `BdoDepth`) for Serilog/OpenTelemetry compatibility.
  - Added linear $O(n)$ flat-to-tree log reconstruction via `BdoLogTreeBuilder` and `BdoFlatLogEntry`.
  - Migrated `BindOpen.Hosting` (`BdoHost`, `IBdoHostOptions`) and test suites to listener-based logging.
- [x] **DTO & converter performance optimizations**:
  - Eliminated LINQ allocations and intermediate collections across IO and logging converters (`MetaObject`, `MetaScalar`, `MetaSet`, `Scriptword`, `Configuration`, `Schema`, `Log`, `LogEvent`, etc.) using pre-allocated collections and indexed loops.
  - Centralized shared metadata mapping logic (`MapBaseToDto`, `MapBaseToPoco`, `ToDtoList`, `ToPocoArray`) in `MetaDataConverter` and standardized generic `UpdateFromPoco` / `UpdateFromDto` signatures.
  - Added thread-safe `XmlSerializer` caching via `ConcurrentDictionary` in `XmlHelper`.
  - Skipped list allocation for single-value `MetaScalar` items and avoided empty collection allocations when sources are null/empty.
- [x] **Logging hot-path & lifecycle hardening**:
  - Reduced heap allocations in `BindOpen.Logging` with `ReadOnlySpan<BdoEventKinds>` overloads, shared `StringBuilder` formatting, fixed-arity helpers, and static formatter caching.
  - Hardened resource disposal and cycle safety across `BdoLog`, `BdoEvent`, `BdoLogEvent`, `BdoConditionalEvent`, and `BdoProcessExecution` with cascading `Dispose`, ancestor cycle guards, and visited-node tracking.
- [x] **Modernization & documentation**:
  - Modernized scoping DTOs, `ScriptwordIOConverter`, and logging classes to C# 12/13 idioms (primary constructors, switch/collection expressions, `is null` / `is not` patterns) and removed obsolete `#region` blocks and unused usings.
  - Converted public fields to auto-properties in `LogEventStackTraceDto` for consistency with `System.Text.Json` serialization.
  - Resolved compiler and XML documentation warnings across public APIs in the solution.

## Fixes

- [x] Fixed critical bugs in `XmlHelper` (`StringReader` in `LoadXmlFromString`, catching `InvalidOperationException`/`XmlException` instead of `JsonException`, proper `XmlReader`/`Stream` disposal, and returning `false` on failure).
- [x] Fixed `SaveJson` return value on exception and guarded empty directory paths in `JsonHelper` and `XmlHelper`.
- [x] Fixed private visibility bug on `PackageDefinitionDto.Alias` (made `public`) and aligned `[DefaultValue]` attributes with property initializers.
- [x] Fixed `SchemaIOConverter` `uint`-to-`int?` casts for `MinDataItemNumber`/`MaxDataItemNumber` and used `Count` instead of `Length` on `IList<T>` properties.
- [x] Fixed tree-traversal and fluent bugs in `BdoLog` (infinite recursion in `RemoveEvents`, inverted predicate in `RemoveChildren`, event overwrite in recursive `Event` lookup, and broken fluent chaining in `AddCheckpoint`).
- [x] Fixed execution state preservation across lifecycle transitions (`WithExecutionAsPaused`/`Resumed`/`Ended`) and fallback formatting for anonymous child logs in `BdoSnapLoggerFormater`.

## Lifecycle news

- [x] Documentation website is available at [docs.bindopen.org](https://docs.bindopen.org).
- [x] Release note history is available at [docs.bindopen.org/notes](https://docs.bindopen.org/notes).
- [x] `BindOpen.Hosting` and `BindOpen.Logging` are now consolidated directly into `BindOpen.Kernel`.

## Downloads

### On NuGet (.NET CLI)

| Package | Command |
| :--- | :--- |
| `BindOpen.Abstractions` | `dotnet add package BindOpen.Abstractions --version __Publication.Version__` |
| `BindOpen.Data` | `dotnet add package BindOpen.Data --version __Publication.Version__` |
| `BindOpen.Scoping` | `dotnet add package BindOpen.Scoping --version __Publication.Version__` |
| `BindOpen.Scoping.Extensions` | `dotnet add package BindOpen.Scoping.Extensions --version __Publication.Version__` |
| `BindOpen.Scoping.Script` | `dotnet add package BindOpen.Scoping.Script --version __Publication.Version__` |
| `BindOpen.Dtos` | `dotnet add package BindOpen.Dtos --version __Publication.Version__` |
| `BindOpen.Dtos.Xsd` | `dotnet add package BindOpen.Dtos.Xsd --version __Publication.Version__` |
| `BindOpen.Logging` | `dotnet add package BindOpen.Logging --version __Publication.Version__` |
| `BindOpen.Logging.Dtos` | `dotnet add package BindOpen.Logging.Dtos --version __Publication.Version__` |
| `BindOpen.Logging.Relational` | `dotnet add package BindOpen.Logging.Relational --version __Publication.Version__` |
| `BindOpen.Relational` | `dotnet add package BindOpen.Relational --version __Publication.Version__` |
| `BindOpen.Hosting` | `dotnet add package BindOpen.Hosting --version __Publication.Version__` |

### On npm (TypeScript / JavaScript)

| Package | Command |
| :--- | :--- |
| `@bindopen/kernel-dtos` | `npm install @bindopen/kernel-dtos@__Publication.Version__` |

### Direct Archives

| Package | Archive |
| :--- | :---: |
| `BindOpen.Abstractions` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Abstractions-__Publication.Version__.zip) |
| `BindOpen.Data` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Data-__Publication.Version__.zip) |
| `BindOpen.Scoping` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Scoping-__Publication.Version__.zip) |
| `BindOpen.Scoping.Extensions` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Scoping.Extensions-__Publication.Version__.zip) |
| `BindOpen.Scoping.Script` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Scoping.Script-__Publication.Version__.zip) |
| `BindOpen.Dtos` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Dtos-__Publication.Version__.zip) |
| `BindOpen.Dtos.Xsd` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Dtos.Xsd-__Publication.Version__.zip) |
| `BindOpen.Logging` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Logging-__Publication.Version__.zip) |
| `BindOpen.Logging.Dtos` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Logging.Dtos-__Publication.Version__.zip) |
| `BindOpen.Logging.Relational` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Logging.Relational-__Publication.Version__.zip) |
| `BindOpen.Relational` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Relational-__Publication.Version__.zip) |
| `BindOpen.Hosting` | [v__Publication.Version__ (zip)](https://storage.bindopen.org/ress/releases/packages/bindopen.kernel/BindOpen.Hosting-__Publication.Version__.zip) |

---

## Packages updated in this release

| Package | Version |
| :--- | :---: |
| `BindOpen.Abstractions` | `__Publication.Version__` |
| `BindOpen.Data` | `__Publication.Version__` |
| `BindOpen.Scoping` | `__Publication.Version__` |
| `BindOpen.Scoping.Extensions` | `__Publication.Version__` |
| `BindOpen.Scoping.Script` | `__Publication.Version__` |
| `BindOpen.Dtos` | `__Publication.Version__` |
| `BindOpen.Dtos.Xsd` | `__Publication.Version__` |
| `BindOpen.Logging` | `__Publication.Version__` |
| `BindOpen.Logging.Dtos` | `__Publication.Version__` |
| `BindOpen.Logging.Relational` | `__Publication.Version__` |
| `BindOpen.Relational` | `__Publication.Version__` |
| `BindOpen.Hosting` | `__Publication.Version__` |
| `@bindopen/kernel-dtos` | `__Publication.Version__` |