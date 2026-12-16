using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides extension methods for validating BDO data against schemas.
/// </summary>
public static partial class BdoDataValidatorExtensions
{
    /// <summary>
    /// Checks a schemaified object against the given schema using the specified validator.
    /// </summary>
    /// <typeparam name="TValidator">The validator type.</typeparam>
    /// <typeparam name="TSchemaified">The schemaified type.</typeparam>
    /// <typeparam name="TSchema">The schema type.</typeparam>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="schemaified">The object to validate.</param>
    /// <param name="defaultSchema">The schema to validate against.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>True if the data is valid; otherwise, false.</returns>
    public static bool Check<TValidator, TSchemaified, TSchema>(
        this IBdoScope scope,
        TSchemaified schemaified,
        TSchema defaultSchema,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
            where TValidator : IBdoDataValidator<TSchemaified, TSchema>, new()
            where TSchemaified : IBdoSchematized, IReferenced
            where TSchema : IBdoSchema
    {
        var validator = scope.CreateValidator<TValidator, TSchemaified, TSchema>();

        var valid = validator.Check(schemaified, defaultSchema, varSet, log);

        return valid;
    }

    /// <summary>
    /// Checks a schemaified object using the default schema.
    /// </summary>
    /// <typeparam name="TValidator">The validator type.</typeparam>
    /// <typeparam name="TSchemaified">The schemaified type.</typeparam>
    /// <typeparam name="TSchema">The schema type.</typeparam>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="schemaified">The object to validate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>True if the data is valid; otherwise, false.</returns>
    public static bool Check<TValidator, TSchemaified, TSchema>(
        this IBdoScope scope,
        TSchemaified schemaified,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where TValidator : IBdoDataValidator<TSchemaified, TSchema>, new()
        where TSchemaified : IBdoSchematized, IReferenced
        where TSchema : IBdoSchema
    {
        var valid = scope.Check<TValidator, TSchemaified, TSchema>(schemaified, default,varSet, log);

        return valid;
    }

    /// <summary>
    /// Checks BDO meta data against the given schema.
    /// </summary>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="meta">The meta data to validate.</param>
    /// <param name="defaultSchema">The schema to validate against.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>True if the data is valid; otherwise, false.</returns>
    public static bool Check(
        this IBdoScope scope, 
        IBdoMetaData meta,
        IBdoSchema defaultSchema,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return scope.Check<BdoDataValidator, IBdoMetaData, IBdoSchema>(meta, defaultSchema, varSet, log);
    }

    /// <summary>
    /// Checks BDO meta data using the default schema.
    /// </summary>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="meta">The meta data to validate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>True if the data is valid; otherwise, false.</returns>
    public static bool Check(
        this IBdoScope scope, 
        IBdoMetaData meta,        
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return scope.Check<BdoDataValidator, IBdoMetaData, IBdoSchema>(meta, default, varSet, log);
    }
}
