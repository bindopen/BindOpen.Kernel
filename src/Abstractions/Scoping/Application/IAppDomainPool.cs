using System;

namespace BindOpen.Scoping.Application;

/// <summary>
/// This interface defines an assembly pool.
/// </summary>
public interface IAppDomainPool
{
    /// <summary>
    /// Gets the specified application domain.
    /// </summary>
    AppDomain GetAppDomain(string appDomainId);
}
