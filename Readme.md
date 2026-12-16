
# BindOpen.Kernel

![BindOpen logo](https://storage.bindopen.org/ress/img/logos/logo_bindopen.png)

[![NuGet](https://img.shields.io/nuget/v/BindOpen.Data.svg?style=flat-square)](https://www.nuget.org/packages/BindOpen.Data)
[![NuGet Downloads](https://img.shields.io/nuget/dt/BindOpen.Data.svg?style=flat-square)](https://www.nuget.org/packages/BindOpen.Data)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=flat-square)](https://github.com/bindopen/BindOpen.Kernel/blob/master/LICENSE)

**BindOpen.Kernel** is the foundational toolkit of the BindOpen ecosystem. It provides the core metadata-driven data model, the dynamic scoping & extension engine, thread-safe structured hierarchical logging, application hosting, relational persistence, and cross-platform Data Transfer Objects (DTOs) shared across all BindOpen modules.

## What's Inside

### .NET Packages

| Package | Description |
|---------|-------------|
| `BindOpen.Abstractions` | Core interfaces and contracts shared across the BindOpen ecosystem. |
| `BindOpen.Data` | Core data model: meta sets, meta objects, scalars, dictionaries, schemas, mergers, assemblies/class references, depots, references, and conditions. |
| `BindOpen.Scoping` | Scope management: `BdoScoping.NewScope()`, dynamic extension loading (`LoadExtensions`), entities, and connectors. |
| `BindOpen.Scoping.Extensions` | Extension framework: executable tasks (`scope.CreateTask(...)`), extension kinds, and options. |
| `BindOpen.Scoping.Script` | Scripting engine: `BdoScript`, script words, expression interpreter, and script tasks. |
| `BindOpen.Dtos` | DTO classes (`*Dto`) and JSON / XML / text serialization (`ToDto`, `ToPoco`, `SaveJson`, `SaveXml`, `JsonHelper`, `XmlHelper`). |
| `BindOpen.Dtos.Xsd` | XSD schema generation for the BindOpen DTO model. |
| `BindOpen.Logging` | Structured, thread-safe event logging: `BdoLogging.NewLog()`, log events, hierarchical sub-logs, real-time listeners (`IBdoLogListener`), flat-to-tree reconstruction, and filters. |
| `BindOpen.Logging.Dtos` | DTOs (`LogDto`) and JSON / XML serialization for logged events and log queries. |
| `BindOpen.Logging.Relational` | Relational persistence of logs via Entity Framework Core. |
| `BindOpen.Relational` | Relational persistence of the core data model via Entity Framework Core. |
| `BindOpen.Hosting` | Application hosting: `BdoHosting.NewHost(...)`, known host paths, lifecycle listeners, and configuration binding. |

### JavaScript / TypeScript Package

| Package | Description |
|---------|-------------|
| `@bindopen/kernel-dtos` | Strongly-typed DTO definitions and models for JavaScript/TypeScript consumers (ESM + CJS), with `./data`, `./logging`, and `./scoping` subpath exports. |

## Requirements

- **.NET 9.0** SDK or later *(update to match your `.csproj` target framework)*
- [NuGet](https://www.nuget.org) package manager
- [Node.js](https://nodejs.org) + [npm](https://www.npmjs.com) *(optional, for the TypeScript DTO package)*

## Installation

```bash
# .NET Packages
dotnet add package BindOpen.Abstractions
dotnet add package BindOpen.Data
dotnet add package BindOpen.Scoping
dotnet add package BindOpen.Scoping.Extensions
dotnet add package BindOpen.Scoping.Script
dotnet add package BindOpen.Dtos
dotnet add package BindOpen.Dtos.Xsd
dotnet add package BindOpen.Logging
dotnet add package BindOpen.Logging.Dtos
dotnet add package BindOpen.Logging.Relational
dotnet add package BindOpen.Relational
dotnet add package BindOpen.Hosting

# JavaScript / TypeScript
npm install @bindopen/kernel-dtos

```

## Quick Start

### Data

The **Data** package provides a metadata-driven model for defining structured configurations, dynamic nodes, and typed scalars.

#### Metadata

```csharp
using BindOpen.Data;

var meta = BdoData.NewMeta("host", DataValueTypes.Text, "my-test-host");

```

#### Configuration

```csharp
using System;
using BindOpen.Data.Fluent;
using static BindOpen.Data.BdoData;

var config = NewConfig(
        "test-config",
        NewScalar("comment", "Sunny day"),
        NewScalar("temperature", 25, 26, 26),
        NewScalar("date", DateTime.UtcNow),
        NewNode("subscriber",
            NewScalar("name", "Ernest E."),
            NewScalar("code", 1560)))
    .WithTitle("Example configuration")
    .WithDescription(("en", "This is an example description"));

```

### Scoping & Extensions

The **Scoping** package handles assembly discovery, extension registration, scripting functions, and executable tasks.

```csharp
using BindOpen.Scoping;

var scope = BdoScoping.NewScope()
    .LoadExtensions(q => q.AddAllAssemblies());

```

#### Custom Script Functions

```csharp
using BindOpen.Scoping.Functions;

[BdoFunction(
    Name = "testFunction",
    Description = "Returns true if the first parameter matches the second parameter + underscore")]
public static bool Fun_Func2a(string st1, string st2)
{
    return st1 == st2 + "_";
}

// Evaluate expression
var exp = "$testFunction('MYTABLE_',$text('MYTABLE'))";
var result = scope.Interpreter.Evaluate<bool?>(exp); // Result: true

```

#### Tasks

```csharp
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Fluent;
using BindOpen.Scoping.Tasks;

[BdoTask("taskFake")]
public class TaskFake : BdoTask
{
    [BdoProperty(Name = "boolValue")]
    public bool BoolValue { get; set; }

    [BdoOutput(Name = "stringValue")]
    public string StringValue { get; set; }

    public override Task<bool> ExecuteAsync(
        CancellationToken token,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        RuntimeModes runtimeMode = RuntimeModes.Normal,
        IBdoLog log = null)
    {
        Debug.WriteLine("Task completed");
        return Task.FromResult(true);
    }
}

// Instantiation and execution
var meta = BdoData.NewObject()
    .WithDataType(BdoExtensionKinds.Task, "scoping.tests$taskFake")
    .WithProperties(("boolValue", false))
    .WithOutputs(("stringValue", "test-out"));

var task = scope.CreateTask(meta);
await task.ExecuteAsync(CancellationToken.None, scope);

```

### Serialization (JSON & XML)

Convert domain objects seamlessly to DTOs and persist them in JSON or XML:

```csharp
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Dtos;

// Serialization
var metaSet = BdoData.NewNode("test-io")
    .With(("host", "host-test"), ("address", "0.0.0.0"));

metaSet.ToDto().SaveXml("output.xml");
metaSet.ToDto().SaveJson("output.json");

// Deserialization
var loadedSet = JsonHelper.LoadJson<MetaSetDto>("output.json").ToPoco();

```

### Logging

Create thread-safe, structured, hierarchical logs with real-time upward propagation using `BdoLogging`:

```csharp
using System;
using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Logs;

using var log = BdoLogging.NewLog()
    .WithTitle("Batch Processing")
    .WithDetail(("environment", DataValueTypes.Text, "production"))
    .OnEvent((ev, node, depth) =>
        Console.WriteLine($"{new string(' ', depth * 2)}[{ev.Kind}] {ev.Title}"));

log.AddMessage("Process started");

var subLog = log.InsertChild(BdoEventKinds.Message, "Step 1: Validation");
subLog.AddWarning("Low disk space");
subLog.AddError("Operation failed");

```

### Hosting

Bootstrap the application environment, known host paths, listeners, and configuration bindings with `BdoHosting`:

```csharp
using System.Diagnostics;
using BindOpen.Hosting;
using BindOpen.Hosting.Settings;
using BindOpen.Logging;

using var host = BdoHosting.NewHost(
    options => options
        .SetListener(_ => BdoLogging.NewListener(
            onEventAdded: (ev, _, depth) => Trace.WriteLine($"[{ev.Kind}] {ev.Title}")))
        .ThrowExceptionOnInitFailure());

host.Start();

```

### TypeScript / JavaScript

Consume BindOpen DTOs natively in frontend or Node.js applications:

```ts
import { MetaSetDto } from '@bindopen/kernel-dtos/data';

const metaSet: MetaSetDto = {
  name: 'users',
  metas: [
    { name: 'name', type: 'Text', values: ['Ernest E.'] },
    { name: 'code', type: 'Integer', values: ['1560'] },
  ],
};

```

## Running Tests

The solution uses **NUnit** across dedicated test projects (`BindOpen.Data.Tests`, `BindOpen.Scoping.Tests`, `BindOpen.Logging.Tests`, `BindOpen.Hosting.Tests`, `BindOpen.Dtos.Tests`, etc.) covering domain creation, JSON/XML round-trip serialization, script evaluation, real-time log propagation, and relational persistence:

```bash
dotnet test

```

## Ecosystem & Repositories

* **[BindOpen.Kernel](https://github.com/bindopen/BindOpen.Kernel)** — Core data model, scoping, scripting, logging, hosting, relational persistence, and DTOs *(this repository)*.
* **[BindOpen.Plus](https://github.com/bindopen/BindOpen.Plus)** — Higher-level extensions, connectors, forms, messages, databases, and BPM workflow modules.

## Documentation and Further Learning

* **[BindOpen Docs](https://docs.bindopen.org/)** — Tutorials ([Articles](https://docs.bindopen.org/articles)), release notes ([Notes](https://docs.bindopen.org/notes)), and full [API Reference](https://docs.bindopen.org/api).
* **[BindOpen Website & News](https://www.bindopen.org/)** — Product overviews, daily news, and release announcements.

## Feedback & Issues

If you encounter any issues or have feature suggestions, please open a ticket on the [BindOpen Issue Tracker](https://github.com/bindopen/BindOpen.Kernel/issues).

## Donation

Support the development of BindOpen! Donations are optional and greatly appreciated.

## License

This project is licensed under the terms of the MIT License. See the [LICENSE](https://github.com/bindopen/BindOpen.Kernel/blob/master/LICENSE) file for details.
