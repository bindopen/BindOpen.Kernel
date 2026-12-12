using BindOpen.Data.Objects;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace BindOpen.Scoping.Application;

/// <summary>
/// This class represents a thread-safe pool of application domains, allowing for centralized
/// registration, management, and O(1) retrieval of execution contexts.
/// </summary>
public class AppDomainPool : BdoObject, IAppDomainPool
{
    // ------------------------------------------
    // VARIABLES
    // ------------------------------------------

    #region Variables

    private readonly ConcurrentDictionary<string, AppDomain> _appDomains = new(StringComparer.OrdinalIgnoreCase);

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="AppDomainPool"/> class
    /// pre-registered with <see cref="AppDomain.CurrentDomain"/>.
    /// </summary>
    public AppDomainPool() : this(includeCurrentDomain: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AppDomainPool"/> class.
    /// </summary>
    /// <param name="includeCurrentDomain">True to register <see cref="AppDomain.CurrentDomain"/> by default.</param>
    public AppDomainPool(bool includeCurrentDomain)
    {
        if (includeCurrentDomain && AppDomain.CurrentDomain != null)
        {
            Add(AppDomain.CurrentDomain);
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AppDomainPool"/> class with the specified domains.
    /// </summary>
    /// <param name="appDomains">The initial application domains to register.</param>
    public AppDomainPool(IEnumerable<AppDomain> appDomains)
    {
        if (appDomains == null) return;

        foreach (var domain in appDomains)
        {
            Add(domain);
        }
    }

    #endregion

    // ------------------------------------------
    // ACCESSORS & MUTATORS
    // ------------------------------------------

    #region Accessors

    /// <summary>
    /// Gets the number of registered application domains in the pool.
    /// </summary>
    public int Count => _appDomains.Count;

    /// <summary>
    /// Registers an application domain in the pool using its <see cref="AppDomain.FriendlyName"/> as key.
    /// </summary>
    /// <param name="appDomain">The application domain to register.</param>
    /// <returns>True if the domain was added or updated; otherwise, False.</returns>
    public bool Add(AppDomain appDomain)
    {
        if (appDomain == null || string.IsNullOrEmpty(appDomain.FriendlyName))
            return false;

        _appDomains[appDomain.FriendlyName] = appDomain;
        return true;
    }

    /// <summary>
    /// Removes the application domain with the specified identifier from the pool.
    /// </summary>
    /// <param name="appDomainId">The <see cref="AppDomain.FriendlyName"/> of the domain to remove.</param>
    /// <returns>True if the domain was found and removed; otherwise, False.</returns>
    public bool Remove(string appDomainId)
    {
        if (string.IsNullOrEmpty(appDomainId))
            return false;

        return _appDomains.TryRemove(appDomainId, out _);
    }

    /// <summary>
    /// Clears all registered application domains from the pool.
    /// </summary>
    public void Clear()
    {
        _appDomains.Clear();
    }

    /// <summary>
    /// Retrieves an application domain by its identifier (<see cref="AppDomain.FriendlyName"/>).
    /// </summary>
    /// <param name="appDomainId">The identifier of the application domain to find.</param>
    /// <returns>Returns the matching <see cref="AppDomain"/> if found; otherwise, null.</returns>
    public AppDomain GetAppDomain(string appDomainId)
    {
        if (string.IsNullOrEmpty(appDomainId))
            return null;

        return _appDomains.TryGetValue(appDomainId, out var domain) ? domain : null;
    }

    /// <summary>
    /// Retrieves the application domain matching <paramref name="appDomainId"/>,
    /// falling back to <see cref="AppDomain.CurrentDomain"/> if <paramref name="appDomainId"/> is null or empty.
    /// </summary>
    /// <param name="appDomainId">The identifier of the application domain to find.</param>
    /// <returns>The matching <see cref="AppDomain"/>, or <see cref="AppDomain.CurrentDomain"/> if no identifier was specified.</returns>
    public AppDomain GetAppDomainOrCurrent(string appDomainId)
    {
        if (string.IsNullOrEmpty(appDomainId))
            return AppDomain.CurrentDomain;

        return GetAppDomain(appDomainId);
    }

    /// <summary>
    /// Returns a snapshot of all registered application domains.
    /// </summary>
    public IReadOnlyCollection<AppDomain> GetAll()
        => [.. _appDomains.Values];

    #endregion
}