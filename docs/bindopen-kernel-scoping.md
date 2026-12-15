# BindOpen.Scoping — Dynamic Scope, Extensions & Scripting Engine

**BindOpen.Scoping** (comprising `BindOpen.Scoping`, `BindOpen.Scoping.Extensions`, and `BindOpen.Scoping.Script`) is the execution and extensibility engine of **BindOpen.Kernel**. It provides a runtime execution context (`IBdoScope`) capable of discovering .NET assemblies, indexing extension definitions in $O(1)$, instantiating connectors, entities, and tasks via compiled factories, and evaluating dynamic script expressions.

---

## 1. Core Architecture & Packages

| Package | Role | Key Types |
| :--- | :--- | :--- |
| **`BindOpen.Scoping`** | Core scope runtime & extension store | `BdoScoping`, `IBdoScope`, `BdoExtensionStore`, `IBdoConnector`, `IBdoEntity`, `IBdoConnected`. |
| **`BindOpen.Scoping.Extensions`** | Extension definitions & executable tasks | `IBdoTask`, `BdoTask`, `IBdoExtensionDefinition`, `BdoExtensionKinds`, `RuntimeModes`. |
| **`BindOpen.Scoping.Script`** | Expression parser, scriptwords & functions | `BdoScriptInterpreter`, `IBdoScriptword`, `IBdoFunctionDefinition`, `IBdoScriptDomain`, `[BdoFunction]`. |

---

## 2. Creating and Configuring a Scope (`IBdoScope`)

An `IBdoScope` acts as an isolated service container and extension registry. Extensions are discovered from assemblies using attributes (`[BdoConnector]`, `[BdoEntity]`, `[BdoTask]`, `[BdoFunction]`) and optional package definition metadata.

```csharp
using BindOpen.Logging;
using BindOpen.Scoping;

var log = BdoLogging.NewLog();

// Initialize a scope and load all available BindOpen extensions
IBdoScope scope = BdoScoping.NewScope()
    .LoadExtensions(options => options.AddAllAssemblies(), log: log);

// Or target specific assemblies
IBdoScope targetedScope = BdoScoping.NewScope()
    .LoadExtensions(options => options
        .AddAssembly(typeof(MyCustomConnector).Assembly)
        .AddAssembly(typeof(MyCustomTask).Assembly), log: log);

```

### Extension Lookup (`BdoExtensionStore`)

Once loaded, `scope.ExtensionStore` maintains dedicated case-insensitive dictionaries per `BdoExtensionKinds` (`Connector`, `Entity`, `Task`, `Function`) as well as a reverse index by runtime `Type`:

```csharp
// O(1) lookup by unique name ("packageAlias$extensionName")
var connectorDef = scope.ExtensionStore.GetDefinition<IBdoConnectorDefinition>("messages$smtp");

// O(1) reverse lookup from a C# runtime Type
var defFromType = scope.ExtensionStore.GetDefinitionFromType(typeof(MyCustomConnector));

```

---

## 3. Extension Kinds & Implementation Patterns

Every BindOpen extension combines a C# implementation class decorated with a discovery attribute and a unique definition name formatted as `<packageAlias>$<extensionName>`.

### 3.1. Connectors & Connections (`IBdoConnector` / `IBdoConnection`)

Connectors encapsulate external system settings and act as factories for active connections (`IBdoConnection`).

```csharp
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping.Connectors;

[BdoConnector(Name = "myApp$httpApi")]
public class HttpApiConnector : BdoConnector, IBdoConnector<HttpApiConnection>
{
    [BdoProperty(Name = "baseUrl")]
    public string BaseUrl { get; set; }

    [BdoProperty(Name = "timeout")]
    public int? Timeout { get; set; }

    public override HttpApiConnection NewConnection(IBdoLog log = null)
    {
        return new HttpApiConnection(this);
    }
}

```

#### Instantiating and Opening Connectors

```csharp
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Scoping;
using BindOpen.Scoping.Fluent;

// 1. Strongly-typed O(1) instantiation (no intermediate DataType allocation)
var configSet = BdoData.NewSet()
    .With(("baseUrl", "[https://api.example.com](https://api.example.com)"), ("timeout", 5000));

var connector = scope.CreateConnector<HttpApiConnector>(configSet);

// 2. Dynamic instantiation from a unique definition name or IBdoMetaObject
var dynamicConnector = scope.CreateConnector("myApp$httpApi", configSet);

// 3. Create and open a connection directly from a meta object
var metaObj = BdoData.NewObject()
    .WithDataType(BdoExtensionKinds.Connector, "myApp$httpApi")
    .WithDetail(configSet);

using var connection = scope.Open<HttpApiConnection>(metaObj);

```

### 3.2. Executable Tasks (`IBdoTask` / `BdoTask`)

Tasks represent discrete, parameterized units of work with typed input properties (`[BdoProperty]`) and output properties (`[BdoOutput]`).

```csharp
using System.Threading;
using System.Threading.Tasks;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping;
using BindOpen.Scoping.Tasks;

[BdoTask(Name = "myApp$syncRecords")]
public class SyncRecordsTask : BdoTask
{
    [BdoProperty(Name = "batchSize")]
    public int BatchSize { get; set; } = 100;

    [BdoProperty(Name = "dryRun")]
    public bool DryRun { get; set; }

    [BdoOutput(Name = "processedCount")]
    public int ProcessedCount { get; set; }

    public override Task<bool> ExecuteAsync(
        CancellationToken token,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        RuntimeModes runtimeMode = RuntimeModes.Normal,
        IBdoLog log = null)
    {
        ProcessedCount = DryRun ? 0 : BatchSize;
        log?.AddMessage($"Processed {ProcessedCount} records.");
        return Task.FromResult(true);
    }
}

```

#### Creating and Running Tasks

```csharp
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Scoping;
using BindOpen.Scoping.Fluent;

// 1. Strongly-typed instantiation
var taskMeta = BdoData.NewSet()
    .With(("batchSize", 250), ("dryRun", false));

var task = scope.CreateTask<SyncRecordsTask>(taskMeta);
bool success = await task.ExecuteAsync(CancellationToken.None, scope);
int count = task.ProcessedCount; // 250

// 2. Dynamic instantiation from IBdoMetaObject configuration
var taskObject = BdoData.NewObject()
    .WithDataType(BdoExtensionKinds.Task, "myApp$syncRecords")
    .WithProperties(("batchSize", 500));

IBdoTask dynamicTask = scope.CreateTask(taskObject);
await dynamicTask.ExecuteAsync(CancellationToken.None, scope);

```

### 3.3. Entities (`IBdoEntity` / `BdoEntity`)

Entities represent extensible domain models managed within a scope and hydrated from metadata:

```csharp
[BdoEntity(Name = "myApp$customer")]
public class CustomerEntity : BdoEntity
{
    [BdoProperty(Name = "email")]
    public string Email { get; set; }
}

// Creation
var customer = scope.CreateEntity<CustomerEntity>(
    BdoData.NewSet().With(("email", "alice@example.com")));

```

---

## 4. Scripting Engine & Custom Functions (`BindOpen.Scoping.Script`)

BindOpen embeds an expression interpreter (`scope.Interpreter`) capable of resolving variables (`$varName`), chaining scriptwords, and executing custom C# functions registered via `[BdoFunction]`.

### 4.1. Defining Custom Script Functions

Static C# methods decorated with `[BdoFunction]` are automatically discovered during `LoadExtensions`:

```csharp
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;

public static class CustomScriptFunctions
{
    // Simple stateless function
    [BdoFunction(
        Name = "concatWithUnderscore",
        Description = "Concatenates two strings separated by an underscore.")]
    public static string ConcatWithUnderscore(string left, string right)
    {
        return $"{left}_{right}";
    }

    // Domain-aware function receiving the active execution context (IBdoScriptDomain)
    [BdoFunction(Name = "getEnvVar")]
    public static object GetEnvVar(IBdoScriptDomain domain, string key)
    {
        return domain?.VarSet?.GetData<string>(key);
    }
}

```

### 4.2. Evaluating Script Expressions

```csharp
using BindOpen.Data;
using BindOpen.Data.Fluent;

// Provide runtime variables via an IBdoMetaSet
var varSet = BdoData.NewSet()
    .With(("prefix", "ORDER"), ("id", 42));

// Evaluate expressions using scope.Interpreter
string formatted = scope.Interpreter.Evaluate<string>(
    "$concatWithUnderscore($prefix, $text($id))",
    varSet: varSet); // "ORDER_42"

// Or invoke a function directly by name or IBdoScriptword
var directResult = scope.CallFunction<string>(
    "concatWithUnderscore",
    BdoData.NewSet().With(("param1", "ITEM"), ("param2", "99"))); // "ITEM_99"

```

---

## 5. Performance & Caching Architecture

`BindOpen.Scoping` is designed to minimize reflection overhead on hot paths:

1. **Compiled Factory Delegates (`AssemblyHelper`)**: Runtime types resolved by the extension store are instantiated via cached `Expression.New` delegates stored in a thread-safe `ConditionalWeakTable`, avoiding `Activator.CreateInstance` overhead.
2. **Precomputed Function Invocation Plans (`BdoFunctionExtensions`)**: Each `IBdoFunctionDefinition` caches a `FunctionInvocationPlan` (sorted contextual parameter schemas, `ParamArrayAttribute` element type metadata, and pre-built `IBdoSchema` validation trees) in a `ConditionalWeakTable`.
3. **Zero-Overhead Delegate Fast Paths**: Functions matching `BdoFunctionDelegate` (`Func<object>`) or `BdoFunctionDomainedDelegate` (`Func<IBdoScriptDomain, object>`) are invoked directly without `Delegate.DynamicInvoke`.
4. **Generic Creation Fast Paths**: `CreateConnector<T>()`, `CreateEntity<T>()`, and `CreateTask<T>()` instantiate `new T()` directly without allocating intermediate `IBdoDataType` descriptors.

---

## 6. Key Namespaces & Guidelines

| Namespace | Contents |
| --- | --- |
| `BindOpen.Scoping` | `BdoScoping`, `BdoExtensionStore`, `BdoConnectorExtensions`, `BdoEntityExtensions`, `BdoTaskExtensions`, `BdoFunctionExtensions`. |
| `BindOpen.Scoping.Connectors` | `BdoConnector`, `BdoConnection`, `BdoConnectorDefinition`, `[BdoConnector]`. |
| `BindOpen.Scoping.Entities` | `BdoEntity`, `BdoEntityDefinition`, `[BdoEntity]`. |
| `BindOpen.Scoping.Tasks` | `BdoTask`, `BdoTaskDefinition`, `[BdoTask]`, `[BdoOutput]`. |
| `BindOpen.Scoping.Script` | `BdoScriptInterpreter`, `BdoScriptword`, `BdoScriptDomain`, `[BdoFunction]`. |
| `BindOpen.Scoping.Fluent` | Fluent helpers (`WithConnector`, `WithProperties`, `WithOutputs`, `WithChild`). |

### Usage Guidelines

1. **Always check logs on extension discovery**: Pass an `IBdoLog` instance to `LoadExtensions(..., log: log)` during startup to capture any assembly loading or attribute configuration issues.
2. **Prefer generic overloads when the type is known at compile time**: Use `scope.CreateTask<T>(metaSet)` or `scope.CreateConnector<T>(metaSet)` when the concrete extension class is referenced directly, and reserve string/DataType overloads for configuration-driven dynamic dispatch.
3. **Multiple attributes on extensions**: Extension attributes (`[BdoConnector]`, `[BdoTask]`, `[BdoEntity]`, `[BdoFunction]`) support multiple declarations on a single class or method (e.g., separating `Name` and `CreationDate`), and are merged sequentially into the resulting `IBdoExtensionDefinition`.
