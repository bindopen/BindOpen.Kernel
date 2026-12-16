
# BindOpen.Hosting — Application Bootstrapping, Configuration & Depots

**BindOpen.Hosting** is the application bootstrap and runtime environment layer of **BindOpen.Kernel**. It orchestrates the initialization of `BindOpen.Data`, `BindOpen.Scoping`, and `BindOpen.Logging` into a single cohesive host (`IBdoHost`), managing known host directories, hierarchical XML/JSON configuration loading, real-time log listeners (`IBdoLogListener`), and runtime resource depots (`IBdoDepotStore`).

---

## 1. Core Architecture & Key Types

| Type / Interface | Role | Key Characteristics |
| :--- | :--- | :--- |
| **`BdoHosting`** | Static entry point | Exposes `BdoHosting.NewHost(...)` factory methods to configure and instantiate an `IBdoHost`. |
| **`IBdoHost` / `BdoHost`** | Application runtime host | Inherits from `BdoScope` (`IBdoScope`). Holds `Options` (`IBdoHostOptions`), `DataStore`, `DepotStore`, `Listener` / `Listeners` (`IBdoLogListener`), and lifecycle `State` (`BdoProcessExecutionState`). |
| **`IBdoHostOptions` / `BdoHostOptions`** | Fluent host builder options | Passed into `NewHost(options => ...)` to register configuration files, configure extension loading (`ExtensionLoadOptions`), attach log listeners (`SetListener`), register depots (`DepotStore`), and control startup error behavior. |
| **`IBdoSettings`** | Merged configuration store | Aggregates one or more configuration files into a queryable `IBdoConfiguration` (`Options.Settings.Detail`). |
| **`IBdoDepotStore`** | Central resource registry | Holds named depots (such as `IBdoDatasourceDepot`) accessible from the host via `host.GetDatasourceDepot()`. |
| **`BdoProcessExecutionState`** | Host lifecycle state | Tracks host execution status (`None`, `Pending`, `Processing`, `Paused`, `Stopped`, `Ended`). |

---

## 2. Bootstrapping a Host (`BdoHosting.NewHost`)

`BdoHosting.NewHost(...)` accepts a configuration delegate (`Action<IBdoHostOptions>`) that prepares paths, settings, extensions, listeners, and depots before starting the host with `host.Start()`.

```csharp
using System.Diagnostics;
using BindOpen.Data.Stores;
using BindOpen.Hosting;
using BindOpen.Hosting.Settings;
using BindOpen.Logging;
using BindOpen.Logging.Process;
using BindOpen.Scoping;

// Create and configure the application host
using IBdoHost host = BdoHosting.NewHost(options => options
    .SetRootFolder(@".\bdo")
    .AddConfigurationFile(@".\config\appconfig.xml")
    .AddConfigurationFile(@".\config\appconfig.override.xml")
    .SetListener(_ => BdoLogging.NewListener(
        onEventAdded: (ev, _, depth) =>
            Trace.WriteLine($"{new string(' ', depth * 2)}[{ev.Kind}] {ev.Title}")))
    .AddDepotStore(store => store
        .RegisterDatasources(m => m.AddFromSettings(options.Settings)))
    .ThrowExceptionOnInitFailure());

// Start the host
host.Start();

// Verify host state
// host.State == BdoProcessExecutionState.Pending

```

---

## 3. Configuration Loading & Merging (`AddConfigurationFile`)

`BindOpen.Hosting` supports layered XML and JSON configuration files. When multiple files are registered via `AddConfigurationFile(...)`, later files merge into and override matching keys from earlier files inside `options.Settings`.

### 3.1. Example XML Configuration (`appconfig.xml`)

```xml
<?xml version="1.0" encoding="utf-8" ?>
<config name="$root" xmlns="[https://storage.bindopen.org/ress/xsd/bindopen/kernel](https://storage.bindopen.org/ress/xsd/bindopen/kernel)">
  <config name="$datasources">
    <object name="db.testA" definition="messages$smtp">
      <scalar name="connectionString">Server=smtp.example.com;Port=587;</scalar>
      <scalar name="datasourceKind">EmailServer</scalar>
      <scalar name="host" value="smtp.example.com" />
      <scalar name="port" valueType="Integer" value="587" />
      <scalar name="isSslEnabled" valueType="Boolean" value="true" />
    </object>
    <object name="db.testB" definition="database.mssqlserver$client">
      <scalar name="datasourceKind">Database</scalar>
      <scalar name="connectionString">Server=localhost;Database=CoreDb;</scalar>
    </object>
  </config>
</config>

```

### 3.2. Reading Merged Settings at Runtime

```csharp
using BindOpen.Data;
using BindOpen.Data.Meta;

// Access merged settings from the running host
IBdoSettings settings = host.Options?.Settings;

// Query nested scalar values using path tokens
string smtpHost = settings?.Detail?
    .Descendant<IBdoMetaScalar>("^$datasources", "db.testA", "host")?
    .GetData<string>(); // "smtp.example.com"

```

---

## 4. Depot Store & Datasource Hydration (`AddDepotStore`)

The host manages runtime resource repositories through **`IBdoDepotStore`**. The most common depot is **`IBdoDatasourceDepot`**, which stores named `IBdoDatasource` definitions hydrated either programmatically or directly from `options.Settings`.

```csharp
using BindOpen.Data.Stores;
using BindOpen.Hosting;

// Retrieve the registered datasource depot from the host
IBdoDatasourceDepot datasourceDepot = host.GetDatasourceDepot();

// Lookup datasources by name (indexer or .Get)
IBdoDatasource emailDs = datasourceDepot?["db.testA"];
DatasourceKind? kind = emailDs?.DatasourceKind; // DatasourceKind.EmailServer
string connStr = emailDs?.ConnectionString;

IBdoDatasource dbDs = datasourceDepot?.Get("db.testB");

```

### Custom Settings Path Tokens (`AddFromSettings`)

By default, `AddFromSettings(options.Settings)` looks under the `"^$datasources"` configuration node. Custom token paths can be passed when datasources are grouped under another configuration section:

```csharp
options.AddDepotStore(store => store
    .RegisterDatasources(m => m
        .AddFromSettings(options.Settings, "^$customSection", "externalApis")));

```

---

## 5. Host Paths & Real-Time Startup Diagnostics

### 5.1. Known Host Paths (`GetKnownPath`)

`IBdoHost` resolves standard application directories (`RootFolder`, `LibraryFolder`, configuration paths) during `Options.Update()` so modules can locate resources consistently across Windows and Linux environments via `host.GetKnownPath(BdoHostPathKind.*)` without hardcoding relative paths.

### 5.2. Startup Diagnostics, Listeners & Error Handling

* **`SetListener(...)`**: Attaches an `IBdoLogListener` (or a `Microsoft.Extensions.Logging.ILogger` / `ILoggerFactory` via `NativeLoggerListener`) to stream initialization and shutdown events in real time with full hierarchical depth and structured scopes.
* **`ThrowExceptionOnInitFailure()`**: Registers an `OnInitFailure` trigger action that throws a `BdoHostLoadException` immediately if configuration parsing, extension loading, or depot registration fails during `Start()`.
* **Inspecting `host.State**`: When `ThrowExceptionOnInitFailure()` is not enabled, initialization failures transition `host.State` to `BdoProcessExecutionState.Ended` and invoke `OnInitFails`.

---

## 6. Key Namespaces & Usage Guidelines

| Namespace | Contents |
| --- | --- |
| `BindOpen.Hosting` | `BdoHosting`, `IBdoHost`, `BdoHost`, `BdoHostExtensions`, `BdoHostPathKind`, `BdoHostLoadException`. |
| `BindOpen.Hosting.Settings` | `IBdoHostOptions`, `BdoHostOptions`, `BdoHostOptionsExtensions` (`SetRootFolder`, `AddConfigurationFile`, `SetListener`, `AddDepotStore`, `ThrowExceptionOnInitFailure`). |
| `BindOpen.Scoping.Stores` | `IBdoDepotStore`, `BdoDatasourceDepotExtensions` (`RegisterDatasources`, `AddFromSettings`). |

### Usage Guidelines

1. **Dispose the host when finished (`using IBdoHost host = ...`)**: `BdoHost` inherits from `BdoScope` and holds loaded extensions, `ExtensionLoadOptions`, and `DepotStore`. Always dispose host instances at application or test shutdown.
2. **Order configuration files from base to environment-specific**: Register default configuration files first (`appconfig.xml`) followed by environment overrides (`appconfig.dev.xml`, `appconfig.prod.xml`) so overriding `<object>` or `<scalar>` nodes replace base values cleanly.
3. **Structure datasource entries as `<object>` nodes with child `<scalar>` elements**: When defining datasources in XML for `AddFromSettings`, place properties (`connectionString`, `datasourceKind`, `host`, `port`, etc.) as child `<scalar>` nodes inside the datasource `<object>` so `childMeta.Detail` hydrates `BdoDatasource` accurately.
4. **Enable `ThrowExceptionOnInitFailure()` in tests and fail-fast services**: Calling `.ThrowExceptionOnInitFailure()` during host setup surfaces missing configuration files or invalid extension bindings immediately at startup rather than failing later at runtime.
