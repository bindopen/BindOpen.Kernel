# BindOpen.Kernel Global Architecture

**BindOpen.Kernel** is the foundational toolkit of the BindOpen ecosystem. It provides a metadata-driven data model, a dynamic scoping and extension engine, a script execution engine, a hierarchical logging system, an application hosting layer, as well as serialization (JSON, XML, XSD) and relational persistence mechanisms (Entity Framework Core).

---

## 1. Overview and Layered Architecture

The architecture relies on a strict separation between abstraction contracts, core domain implementations, data transfer layers (DTOs), and persistence or execution adapters.

| Layer | Main Projects | Responsibility |
| :--- | :--- | :--- |
| **Contracts & Abstractions** | `BindOpen.Abstractions` | Core interfaces (`IBdoObject`, `IBdoMetaData`, `IBdoScope`, `IBdoLog`, `IBdoHost`) shared across all modules. |
| **Data Model** | `BindOpen.Data` | Metadata graph (`BdoMetaSet`, `BdoMetaObject`, `BdoMetaScalar`), schemas, conditions, mergers, depots (`Depots`), class/assembly references. |
| **Execution & Extension Engine** | `BindOpen.Scoping`<br>`BindOpen.Scoping.Extensions`<br>`BindOpen.Scoping.Script` | Scope lifecycle management (`IBdoScope`), extension discovery and registration (`BdoExtensionStore`), task execution (`IBdoTask`), connectors (`IBdoConnector`), expression interpreter, and scriptwords (`IBdoScriptword`). |
| **Logging** | `BindOpen.Logging` | Structured, hierarchical logging (`BdoLog`, sub-logs, event levels, filters, and handlers). |
| **Hosting** | `BindOpen.Hosting` | Application bootstrapping (`BdoHosting.NewHost`), host path resolution, configuration loading (`appconfig.xml`), and depot registration. |
| **Serialization & External Contracts** | `BindOpen.Dtos`<br>`BindOpen.Dtos.Xsd`<br>`BindOpen.Logging.Dtos`<br>`@bindopen/kernel-dtos` | Data Transfer Objects (`*Dto`), bidirectional `ToDto()` / `ToPoco()` conversion, JSON/XML serialization, XSD schema generation, and TypeScript/JavaScript package. |
| **Relational Persistence** | `BindOpen.Relational`<br>`BindOpen.Logging.Relational` | EF Core object-relational mapping (`DataDbContext`, `MetaDataDbConverter`, `ScriptwordDbConverter`) and log persistence. |

---

## 2. Internal Dependency Graph

* **`BindOpen.Abstractions`** sits at the root with no internal dependencies.
* **`BindOpen.Data`** depends solely on `BindOpen.Abstractions` and handles reflection, validation, and metadata manipulation logic.
* **`BindOpen.Logging`** builds on `BindOpen.Data` to structure events and contextual details (`IBdoMetaSet`).
* **`BindOpen.Scoping`** (along with `.Extensions` and `.Script`) orchestrates `BindOpen.Data` and `BindOpen.Logging` to load assemblies, resolve definitions, and evaluate scripts.
* **`BindOpen.Hosting`** brings everything together (`Data`, `Scoping`, `Logging`) to initialize an application's runtime environment.
* **`BindOpen.Dtos`** and **`BindOpen.Relational`** plug into the outer edges of the domain to handle interoperability (JSON/XML/TS) and database storage, respectively.

---

## 3. Core Architectural Pillars

### 3.1. Metadata-Driven Model (`BindOpen.Data`)

All data manipulated by the kernel is represented as a graph of typed metadata:

* **`IBdoMetaData`**: The base identifiable unit (`Identifier`, `Name`, `DataType`, `Schema`).
* **`IBdoMetaScalar`**: Holds one or more typed values (`DataValueTypes`) along with validation rules or dynamic scripts.
* **`IBdoMetaObject`**: A structured entity whose properties are stored in its `Detail` collection (`IBdoMetaSet`).
* **`IBdoMetaSet` / `IBdoConfiguration`**: An ordered, indexable metadata container used to model hierarchical configurations.
* **Object Mapping (`NewMetaWrapper<T>` / `UpdateFromMeta`)**: Automatic projection between an `IBdoMetaSet` and C# classes decorated with `[BdoProperty]` or `[BdoOutput]`.

### 3.2. Scoping, Dynamic Loading, and Performance (`BindOpen.Scoping`)

**`IBdoScope`** represents the execution context of an application or process:

* **Extension Discovery (`BdoExtensionStoreLoader`)**: Scans loaded assemblies to detect `[BdoConnector]`, `[BdoEntity]`, `[BdoTask]`, and `[BdoFunction]` attributes, then merges them with package XML metadata.
* **$O(1)$ Storage and Lookup (`BdoExtensionStore`)**: Case-insensitive unique name indexing via dedicated dictionaries per extension kind, paired with a reverse index by runtime `Type` (`GetDefinitionFromType`).
* **Compiled Instantiation (`AssemblyHelper`)**: Thread-safe caching (`ConditionalWeakTable`) of compiled `Expression.New` factory delegates to avoid `Activator.CreateInstance` overhead.
* **Script Execution (`BdoFunctionExtensions`)**: Caches a `FunctionInvocationPlan` per function definition (sorted additional schemas, typed `params` arrays, validation schema) and directly invokes typed delegates (`BdoFunctionDelegate`, `BdoFunctionDomainedDelegate`) without `DynamicInvoke` overhead.

### 3.3. Serialization and Interoperability (`BindOpen.Dtos` & `@bindopen/kernel-dtos`)

Domain objects are decoupled from their transport representations:

* **`POCO <-> DTO` Round-Trip**: Each domain entity provides symmetrical `ToDto()` and `ToPoco()` extension methods.
* **Supported Formats**: JSON (`JsonHelper`) and XML (`XmlHelper`) reading/writing, as well as XSD schema generation (`BindOpen.Dtos.Xsd`).
* **Web/Node.js Ecosystem**: The `@bindopen/kernel-dtos` npm package exposes TypeScript contracts aligned with the .NET DTOs via dedicated subpath exports (`./data`, `./logging`, `./scoping`).

### 3.4. Relational Persistence (`BindOpen.Relational` & `BindOpen.Logging.Relational`)

Persistence relies on **Entity Framework Core** (`DataDbContext`) and a set of dedicated converters (`*DbConverter`):

* **Unified Database Model**: Metadata entities (`MetaDataDb`) use an inheritance hierarchy to store scalars, objects, sets, and scriptwords (`ScriptwordDb`) while preserving parent-child trees (`MetaItems`, `Child`).
* **Bidirectional Synchronization (`ToDb` / `UpdateFromPoco` / `ToPoco`)**:
  * On write (`UpdateFromPoco`), the POCO graph state (including `Detail` collections on `IBdoMetaObject` and `IBdoScriptword`) is reconciled with the EF Core context via `Upsert`.
  * On read (`ToPoco`), entities loaded from the database accurately reconstruct object hierarchies, type references, and `Parent` links.

### 3.5. Hosting and Lifecycle (`BindOpen.Hosting`)

`BdoHosting.NewHost(...)` centralizes application instance initialization:

1. **Configuration**: Sequential loading and merging of configuration files (`AddConfigurationFile`), accessible through `options.Settings`.
2. **Depots (`Depots`)**: Registration and hydration of configured datasources (`RegisterDatasources`, `AddFromSettings`) and shared resources.
3. **Lifecycle**: Execution state management (`ProcessExecutionState`) and coordinated service startup (`Start()`).

---

## 4. Typical Data Flow

1. **Bootstrapping**: `BdoHost` loads XML configuration files into `IBdoSettings` and initializes the `IBdoScope`.
2. **Registration**: `BdoExtensionStore` indexes available connectors, entities, tasks, and functions; `DatasourceDepot` instantiates configured datasources.
3. **Execution**: The engine dynamically creates requested connectors or tasks, evaluates script expressions via `BdoScriptInterpreter`, and records operations in a hierarchical `IBdoLog`.
4. **Exchange or Storage**: Results or configurations are converted into `*Dto` objects (JSON/XML/API) or persisted to a relational database via `DataDbContext.Upsert(...)`.

---

## 5. Design Conventions

* **Consistent Interfaces**: Every domain concept is exposed through an `IBdo*` interface in `BindOpen.Abstractions`, enabling decoupling and unit testing.
* **Fluent Builders**: Extension methods located in `*.Fluent` namespaces (`WithTitle`, `WithDetail`, `WithDataType`, `WithChild`, etc.) allow declarative construction of metadata graphs.
* **Separation of Concerns**: Domain classes hold state and contracts, while construction, conversion (`ToDto`, `ToDb`, `ToPoco`), and execution logic are isolated in dedicated extension classes and static converters.
