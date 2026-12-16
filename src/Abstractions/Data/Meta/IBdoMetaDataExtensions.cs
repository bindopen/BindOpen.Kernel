using BindOpen.Data.Meta;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class provides extension methods for IBdoMetaData to facilitate 
/// fluent data population and schema-based group validation.
/// </summary>
public static partial class IBdoMetaDataExtensions
{
    /// <summary>
    /// Determines whether the metadata element belongs to the specified group 
    /// based on its schema.
    /// </summary>
    /// <param name="meta">The metadata element to check.</param>
    /// <param name="groupId">The group identifier to match.</param>
    /// <returns>True if the metadata belongs to the group or has no schema; otherwise, false.</returns>
    public static bool OfGroup(
        this IBdoMetaData meta,
        string groupId)
    {
        // A metadata is considered part of a group if it has no schema (generic)
        // or if its schema explicitly matches the Group ID.
        var schema = meta?.Schema;
        return schema == null || schema.OfGroup(groupId);
    }
}