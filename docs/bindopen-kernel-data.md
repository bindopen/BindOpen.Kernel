# BindOpen.Data — Core Metadata & Data Model

**BindOpen.Data** is the foundational data layer of **BindOpen.Kernel**. It provides a self-describing, metadata-driven data model that replaces rigid POCOs with dynamically typed, validatable, and queryable metadata graphs, alongside fluent builders, reflection-based object wrappers, schemas, conditions, mergers, and resource depots.

---

## 1. Core Concepts & Type Hierarchy

Everything in `BindOpen.Data` revolves around `IBdoObject` and `IBdoMetaData`. Instead of hardcoding static schemas for configurations, messages, or extension parameters, BindOpen models data as a tree of typed metadata nodes.

| Interface / Class | Role | Key Characteristics |
| :--- | :--- | :--- |
| **`IBdoObject`** | Root base contract | Provides `Identifier` (GUID/string) and basic cloning/equality semantics. |
| **`IBdoMetaData`** | Base metadata node | Extends `IBdoObject` with `Name`, `DataType` (`IBdoDataType`), `Schema` (`IBdoSchema`), `Parent`, `Reference`, and dynamic value retrieval (`GetData<T>()`). |
| **`IBdoMetaScalar`** | Leaf value node | Holds one or multiple typed values (`DataValueTypes`), dynamic script expressions, or object references. |
| **`IBdoMetaSet`** | Ordered metadata collection | An indexable, iterable container of `IBdoMetaData` items (`set["key"]`, `Add`, `Descendant<T>(...)`). |
| **`IBdoMetaObject`** | Structured entity node | Represents a complex object whose properties/fields are stored in its `Detail` property (`IBdoMetaSet`). |
| **`IBdoConfiguration`** | Configuration container | Extends `IBdoMetaSet` with `Title`, `Description` (multi-language dictionary), and hierarchical child configurations. |
| **`IBdoDataType`** | Runtime & semantic type descriptor | Combines `ValueType` (`DataValueTypes` enum), `DefinitionUniqueName` (e.g., `"messages$smtp"`), and `ClassReference`. |
| **`IBdoSchema`** | Validation & structural rule | Defines expected value types, cardinality (`MinDataItemNumber`, `MaxDataItemNumber`), default values, conditions, and allowed child properties. |

### Supported Value Types (`DataValueTypes`)

`DataValueTypes` defines the primitive and structural types supported across scalars, schemas, and serialization:
- **Primitives**: `Text`, `Integer`, `Long`, `Number` (double/decimal), `Boolean`, `Date`, `Time`, `DateTime`, `Duration`, `Binary`, `Guid`.
- **Structural / Engine**: `Any`, `Null`, `Object`, `MetaData`, `Scriptword`, `Expression`, `Condition`, `ClassReference`.

---

## 2. Entry Points & Fluent Builders

`BindOpen.Data` uses static factory methods on **`BdoData`** combined with fluent extension methods in **`BindOpen.Data.Fluent`** (`With*` methods).

### 2.1. Creating Scalars, Sets, Objects, and Configurations

```csharp
using System;
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using static BindOpen.Data.BdoData;

// 1. Single & multi-value scalars
IBdoMetaScalar hostScalar = NewScalar("host", "smtp.example.com");
IBdoMetaScalar portsScalar = NewScalar("ports", 25, 465, 587);
IBdoMetaScalar typedScalar = NewMeta("timeout", DataValueTypes.Integer, 30000);

// 2. MetaSet (flat or nested collection of metadata items)
IBdoMetaSet metaSet = NewSet(
        NewScalar("enabled", true),
        NewScalar("retryCount", 3))
    .With(("region", "eu-west"), ("maxSize", 1024));

// 3. MetaObject (typed entity with properties stored in .Detail)
IBdoMetaObject smtpConfig = NewObject("db.testA")
    .WithDataType(BdoExtensionKinds.Connector, "messages$smtp")
    .WithDetail(
        NewScalar("host", "smtp.example.com"),
        NewScalar("port", 587),
        NewScalar("isSslEnabled", true));

// 4. Hierarchical Configuration with localized metadata
IBdoConfiguration appConfig = NewConfig(
        "app-settings",
        NewNode("database",
            NewScalar("connectionString", "Server=localhost;Database=AppDb;"),
            NewScalar("poolSize", 50)),
        smtpConfig)
    .WithTitle("Application Configuration")
    .WithDescription(("en", "Main service configuration"), ("fr", "Configuration principale"));

```

### 2.2. Querying and Navigating Metadata Trees

`IBdoMetaSet` and `IBdoMetaNode` provide indexer access, typed extraction, and path-based descendant traversal:

```csharp
// Direct lookup by name (case-insensitive key matching via BdoKeyEquals)
IBdoMetaData portNode = smtpConfig.Detail["port"];
int? port = smtpConfig.Detail.GetData<int?>("port"); // 587
string host = smtpConfig.Detail.GetData<string>("host"); // "smtp.example.com"

// Multi-value extraction
IList<int> ports = portsScalar.GetDataList<int>(); // [25, 465, 587]

// Path-based descendant lookup across nested sets/objects
var dbConfig = appConfig.Descendant<IBdoMetaObject>("database");
string connStr = appConfig.Descendant<IBdoMetaScalar>("database", "connectionString")?.GetData<string>();

```

---

## 3. Reflection & POCO Mapping (`NewMetaWrapper` / `UpdateFromMeta`)

`BindOpen.Data` bridges dynamic metadata trees and strongly-typed C# classes using `[BdoProperty]` and `[BdoOutput]` attributes.

### 3.1. Defining a Metadata-Mapped Class

```csharp
using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;

public class SmtpSettings : BdoObject
{
    [BdoProperty(Name = "host")]
    public string Host { get; set; }

    [BdoProperty(Name = "port")]
    public int Port { get; set; } = 25;

    [BdoProperty(Name = "isSslEnabled")]
    public bool IsSslEnabled { get; set; }

    // Bind directly to IBdoMetaScalar<T> to preserve script expressions or metadata state
    [BdoProperty(Name = "timeout")]
    public IBdoMetaScalar<int?> Timeout { get; set; }
}

```

### 3.2. Hydrating and Extracting Metadata

```csharp
// Hydrate a strongly-typed wrapper from an IBdoMetaSet (e.g., an object's .Detail)
SmtpSettings settings = scope.NewMetaWrapper<SmtpSettings>(smtpConfig.Detail);
// settings.Host == "smtp.example.com", settings.Port == 587, settings.IsSslEnabled == true

// Or update an existing instance in place
var existing = new SmtpSettings();
existing.UpdateFromMeta(smtpConfig.Detail, updateMode: true);

// Reverse: extract a POCO's [BdoProperty] values back into an IBdoMetaSet
IBdoMetaSet exportedSet = settings.ToMetaSet();

```

---

## 4. Schemas & Validation (`BindOpen.Data.Schema`)

Schemas define structural rules, constraints, and default values that can be validated against any `IBdoMetaData` or `IBdoMetaSet`.

```csharp
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Schema;

IBdoSchema connectionSchema = BdoData.NewSchema("connectionSchema")
    .WithDataType(DataValueTypes.Object)
    .WithChildren(
        BdoData.NewSchema("host")
            .WithDataType(DataValueTypes.Text)
            .WithMinDataItemNumber(1)
            .WithMaxDataItemNumber(1),
        BdoData.NewSchema("port")
            .WithDataType(DataValueTypes.Integer)
            .WithDefaultData(587));

// Validate a metadata set against the schema
var log = BdoLogging.NewLog();
var validator = scope.CreateValidator();
bool isValid = validator.Check(smtpConfig.Detail, connectionSchema, log: log);

```

---

## 5. Conditions, Expressions & References

`BindOpen.Data` includes built-in primitives for rule evaluation and external references without taking a dependency on the full scripting engine:

* **Conditions (`IBdoCondition` / `BdoCondition`)**:
* **Basic conditions (`IBdoBasicCondition`)**: Compare a target metadata item or expression against a value using operators (`Equal`, `Different`, `GreaterThan`, `LowerThan`, `Contains`, `In`, `IsNull`, etc.).
* **Composite conditions (`IBdoCompositeCondition`)**: Combine multiple conditions using logical operators (`And`, `Or`, `Xor`).


* **References (`IBdoReference`)**:
* Point to external items, variables, or expressions (`ReferenceKind`: `Identifier`, `Expression`, `Scriptword`, `Path`).


* **Mergers (`IBdoMerger`)**:
* Define inclusion/exclusion wildcard patterns (`+prefix*`, `-excluded*`) used when merging configurations, dictionaries, or extension sets.



```csharp
// Example: Basic condition checking if port == 587
var condition = BdoData.NewBasicCondition(
    BdoData.NewReference("port"),
    DataValueOperator.Equal,
    BdoData.NewScalar(587));

```

---

## 6. Depots & Stores (`BindOpen.Data.Stores`)

Depots provide named, in-memory repositories for runtime resources such as datasources, configurations, or custom domain collections:

* **`IBdoDepot<T>`**: Generic keyed store supporting `Add`, `Get(name)`, indexer `depot["name"]`, `Remove`, and `Clear`.
* **`IBdoDatasourceDepot` & `IBdoDatasource**`: Specialized depot for managing external service/database connections (`DatasourceKind`: `Database`, `EmailServer`, `RestApi`, `SoapApi`, `Repository`, `Memory`, etc.) with `ConnectionString` and `Detail` metadata.

```csharp
using BindOpen.Data;
using BindOpen.Data.Stores;

var depot = BdoData.NewDatasourceDepot();
var ds = BdoData.NewDatasource("main-db")
    .WithKind(DatasourceKind.Database)
    .WithConnectionString("Server=localhost;Database=Core;");

depot.Add(ds);
IBdoDatasource retrieved = depot["main-db"];

```

---

## 7. Key Namespaces & Conventions

| Namespace | Contents |
| --- | --- |
| `BindOpen.Data` | Static factory `BdoData`, core helpers (`StringHelper`, `TypeHelper`, `AssemblyHelper`), and `DataValueTypes`. |
| `BindOpen.Data.Meta` | `BdoMetaScalar`, `BdoMetaSet`, `BdoMetaObject`, `BdoConfiguration`, `BdoDataType`. |
| `BindOpen.Data.Meta.Reflection` | `[BdoProperty]`, `[BdoOutput]`, `NewMetaWrapper<T>`, `UpdateFromMeta`, `ToMetaSet`. |
| `BindOpen.Data.Fluent` | Fluent `With*` builders for metadata, schemas, conditions, and datasources. |
| `BindOpen.Data.Schema` | `BdoSchema`, `BdoSchemaSet`, validation rules, and schema definitions. |
| `BindOpen.Data.Conditions` | `BdoBasicCondition`, `BdoCompositeCondition`, and comparison operators. |
| `BindOpen.Data.Stores` | `BdoDatasource`, `BdoDatasourceDepot`, and generic depot collections. |
| `BindOpen.Data.Assemblies` | `BdoClassReference`, `BdoAssemblyReference`, and compiled `Expression.New` instance caching (`AssemblyHelper.CreateInstance`). |

### Usage Guidelines & Pitfalls to Avoid

1. **`IBdoMetaObject` vs `IBdoMetaSet` properties**: On an `IBdoMetaObject`, child properties belong in **`obj.Detail`** (accessed via `WithDetail(...)` or `obj.Detail["prop"]`), whereas on an `IBdoMetaSet`, items are stored directly in the set (`set["prop"]`).
2. **Case-insensitive key comparisons**: Always use `.BdoKeyEquals(...)` when comparing metadata names or keys rather than raw `==`, as BindOpen treats metadata identifiers/names as case-insensitive keys.
3. **Preserving dynamic metadata on POCOs**: When a property in C# might receive either a literal value or an unevaluated script/reference, type the C# property as `IBdoMetaScalar<T>` instead of `T` so `UpdateFromMeta` preserves the underlying scalar metadata instead of eagerly evaluating it.
