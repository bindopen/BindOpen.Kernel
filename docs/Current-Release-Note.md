# BindOpen.Kernel __Publication.Version__ Update - __Publication.Date__

## New features & improvements

- [x] **Unified single/aggregate schema per metadata**: Simplified metadata schema handling so each `IBdoMetaData` item holds a single (optionally composite/aggregate) `IBdoSchema` definition.
- [x] **Expanded `WithDetail` fluent overloads**: Added key-value tuple and collection overloads on `WithDetail` to streamline metadata object and scalar construction.
- [x] **Metadata-to-schema conversion**: Added direct conversion support from metadata definitions (`IBdoMetaData` / `IBdoMetaSet`) to `IBdoSchema`.
- [x] **Runtime & scripting performance optimizations**:
  - Replaced reflection-based `Activator.CreateInstance` calls in `AssemblyHelper` with thread-safe cached `Expression.New` compiled factories.
  - Added $O(1)$ case-insensitive name and runtime-type reverse indexing in `BdoExtensionStore`.
  - Cached `FunctionInvocationPlan` per `IBdoFunctionDefinition` and bypassed `Delegate.DynamicInvoke` for typed script function delegates.

## Fixes

- [x] Fixed a null-reference issue in `UpdateMeta` when a mapped property value is `null`.
- [x] Fixed infinite recursion (`StackOverflowException`) in `*DefinitionExtensions.Update` and restored multi-attribute discovery (`AmbiguousMatchException`) on extensions.
- [x] Fixed relational persistence round-trips (`MetaDataDbConverter` & `ScriptwordDbConverter`) for `IBdoMetaObject` and `IBdoScriptword` (`Detail` items, `Identifier`, `Name`, `TokenKind`, `Text`, and `Child`).
- [x] Fixed `BdoDatasourceDepotExtensions.AddFromSettings` so datasource properties nested inside `childMeta.Detail` (such as `DatasourceKind`) are properly hydrated.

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