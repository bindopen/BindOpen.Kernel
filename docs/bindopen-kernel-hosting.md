# BindOpen.Hosting — Application Bootstrapping, Configuration & Depots

**BindOpen.Hosting** is the application bootstrap and runtime environment layer of **BindOpen.Kernel**. It orchestrates the initialization of `BindOpen.Data`, `BindOpen.Scoping`, and `BindOpen.Logging` into a single cohesive host (`IBdoHost`), managing known host directories, hierarchical XML configuration loading (`appconfig.xml`), and runtime resource depots (`IBdoDepotStore`).

---

## 1. Core Architecture & Key Types

| Type / Interface | Role | Key Characteristics |
| :--- | :--- | :--- |
| **`BdoHosting`** | Static entry point | Exposes `BdoHosting.NewHost(...)` factory methods to configure and instantiate an `IBdoHost`. |
| **`IBdoHost` / `BdoHost`** | Application runtime host | Holds the active `Scope` (`IBdoScope`), `Settings` (`IBdoSettings`), `DepotStore` (`IBdoDepotStore`), `Log` (`IBdoLog`), `Paths`, and lifecycle `State` (`ProcessExecutionState`). |
| **`IBdoHostOptions`** | Fluent host builder options | Passed into `NewHost(options => ...)` to register configuration files, configure scoping, register depots, and control startup error behavior. |
| **`IBdoSettings`** | Merged configuration store | Aggregates one or more configuration files into a queryable `IBdoConfiguration` (`settings.Detail`). |
| **`IBdoDepotStore`** | Central resource registry | Holds named depots (such as `IBdoDatasourceDepot`) accessible from the host via `host.GetDatasourceDepot()`. |
| **`ProcessExecutionState`** | Host lifecycle state | Tracks host execution status (`None`, `Pending`, `Running`, `Stopped`, `Failed`). |

---

## 2. Bootstrapping a Host (`BdoHosting.NewHost`)

`BdoHosting.NewHost(...)` accepts a configuration delegate (`Action<IBdoHostOptions>`) that prepares settings, extensions, and depots before starting the host with `host.Start()`.

```csharp
using BindOpen.Data.Stores;
using BindOpen.Hosting;
using BindOpen.Scoping;

// Create and configure the application host
IBdoHost host = BdoHosting.NewHost(options => options
    .AddConfigurationFile(@".\bdo\config\appconfig.xml")
    .AddConfigurationFile(@".\bdo\config\appconfig.override.xml")
    .ConfigureScope(scope => scope.LoadExtensions(q => q.AddAllAssemblies()))
    .AddDepotStore(store => store
        .RegisterDatasources(m => m.AddFromSettings(options.Settings)))
    .ThrowExceptionOnInitFailure());

// Start the host
host.Start();

// Verify host state
// host.State == ProcessExecutionState.Pending (or Running depending on host profile)

```

---

## 3. Configuration Loading & Merging (`AddConfigurationFile`)

`BindOpen.Hosting` supports layered XML configuration files. When multiple files are registered via `AddConfigurationFile(...)`, later files merge into and override matching keys from earlier files inside `options.Settings`.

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
IBdoSettings settings = host.Settings;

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

## 5. Host Paths & Diagnostics

### 5.1. Known Host Paths (`host.Paths`)

`IBdoHost` resolves and exposes standard application directories (root directory, configuration folder, data/working folders, logs folder) so modules can locate resources consistently across Windows and Linux environments without hardcoding relative paths.

### 5.2. Startup Diagnostics & Error Handling

* **`ThrowExceptionOnInitFailure()`**: Configures `BdoHosting` to throw an exception immediately if configuration parsing, extension loading, or depot registration produces errors during `Start()`.
* **Inspecting `host.Log**`: When `ThrowExceptionOnInitFailure()` is not enabled, startup warnings and errors are recorded in `host.Log` (`IBdoLog`) and can be inspected via `host.Log.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception)`.

---

## 6. Key Namespaces & Usage Guidelines

| Namespace | Contents |
| --- | --- |
| `BindOpen.Hosting` | `BdoHosting`, `BdoHost`, `BdoHostOptions`, `BdoHostExtensions`, `ProcessExecutionState`. |
| `BindOpen.Hosting.Depots` | `BdoDepotStore`, `BdoDatasourceDepotExtensions` (`RegisterDatasources`, `AddFromSettings`). |
| `BindOpen.Hosting.Paths` | Host directory resolution and known path identifiers. |

### Usage Guidelines

1. **Order configuration files from base to environment-specific**: Register default configuration files first (`appconfig.xml`) followed by environment overrides (`appconfig.dev.xml`, `appconfig.prod.xml`) so overriding `<object>` or `<scalar>` nodes replace base values cleanly.
2. **Structure datasource entries as `<object>` nodes with child `<scalar>` elements**: When defining datasources in XML for `AddFromSettings`, place properties (`connectionString`, `datasourceKind`, `host`, `port`, etc.) as child `<scalar>` nodes inside the datasource `<object>` so `childMeta.Detail` hydrates `BdoDatasource` accurately.
3. **Enable `ThrowExceptionOnInitFailure()` in tests and fail-fast services**: Calling `.ThrowExceptionOnInitFailure()` during host setup surfaces missing configuration files or invalid extension bindings immediately at startup rather than failing later at runtime.
