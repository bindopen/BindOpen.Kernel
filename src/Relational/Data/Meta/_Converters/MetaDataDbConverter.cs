using BindOpen.Data.Assemblies;
using BindOpen.Data.Helpers;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using System.Linq;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a Db converter of meta data items.
    /// </summary>
    public static class MetaDataDbConverter
    {
        /// <summary>
        /// Converts a metadata poco into a database entity.
        /// </summary>
        /// <param name="poco">The poco to consider.</param>
        /// <param name="context">The database context to consider.</param>
        /// <returns>The database entity object.</returns>
        public static MetaDataDb ToDb(
            this IBdoMetaData poco,
            DataDbContext context)
        {
            if (poco == null) return null;

            if (poco is IBdoScriptword script)
            {
                var dbItem = ScriptwordDbConverter.ToDb(script, context);
                return dbItem;
            }
            else
            {
                var dbItem = new MetaDataDb();

                if (poco is IBdoMetaObject)
                {
                    dbItem.Kind = BdoMetaDataKind.Object;
                }
                else if (poco is IBdoMetaScalar)
                {
                    dbItem.Kind = BdoMetaDataKind.Scalar;
                }
                else if (poco is IBdoMetaSet)
                {
                    dbItem.Kind = BdoMetaDataKind.Set;
                }

                dbItem.UpdateFromPoco(poco, context);
                return dbItem;
            }
        }

        /// <summary>
        /// Converts a metadata object poco into a database entity.
        /// </summary>
        /// <param name="poco">The poco to consider.</param>
        /// <param name="context">The database context to consider.</param>
        /// <returns>The database entity object.</returns>
        public static MetaDataDb ToDb(
            this IBdoMetaObject poco,
            DataDbContext context)
        {
            return ToDb(poco as IBdoMetaData, context);
        }

        /// <summary>
        /// Creates or updates a metadata database entity from the specified poco.
        /// </summary>
        /// <typeparam name="T">The type of the database entity to update.</typeparam>
        /// <param name="dbItem">The database entity to update.</param>
        /// <param name="poco">The poco to consider.</param>
        /// <param name="context">The database context to consider.</param>
        /// <returns>The updated database entity object.</returns>
        public static T UpdateFromPoco<T>(
            this T dbItem,
            IBdoMetaData poco,
            DataDbContext context)
            where T : MetaDataDb
        {
            if (dbItem == null) return null;

            if (poco == null) return dbItem;

            poco.Identifier ??= StringHelper.NewGuid();

            dbItem.Identifier = poco.Identifier;
            dbItem.Name = poco.Name;

            if (typeof(ScriptwordDb).IsAssignableFrom(typeof(T))
                && dbItem is ScriptwordDb scriptDb
                && poco is IBdoScriptword script)
            {
                ScriptwordDbConverter.UpdateFromPoco(scriptDb, script, context);

                return dbItem;
            }
            else if (poco is IBdoMetaScalar scalar)
            {
                dbItem.Reference = scalar.Reference.ToDb(context);
                dbItem.Schema = scalar.Schema.ToDb(context);
                dbItem.Items = scalar.GetDataList<object>()?.Select(q => q.ToBdoString(dbItem.ValueType)).ToList();
            }
            else if (poco is IBdoMetaSet node)
            {
                dbItem.Reference = node.Reference.ToDb(context);
                dbItem.Schema = node.Schema.ToDb(context);

                if (context != null)
                {
                    dbItem.MetaItems ??= [];
                    dbItem.MetaItems.RemoveAll(q => node.Items?.Any(p => p?.Identifier == q?.Identifier) != true);

                    if (node?.Items?.Count > 0)
                    {
                        foreach (var subItem in node.Items)
                        {
                            var dbSubItem = context.Upsert(subItem);

                            if (dbItem.MetaItems.Any(p => p?.Identifier == dbSubItem?.Identifier) != true)
                            {
                                dbSubItem.MetaParent = dbItem;
                                dbSubItem.MetaParentId = dbItem?.Identifier;
                                dbItem.MetaItems.Add(dbSubItem);
                            }
                        }
                    }
                }
            }

            if (poco?.DataType != null)
            {
                poco.DataType.Identifier ??= poco.Identifier;
            }

            dbItem.DefinitionUniqueName = poco?.DataType?.DefinitionUniqueName;
            dbItem.ValueType = poco?.DataType?.ValueType ?? DataValueTypes.Any;
            if (poco.Schema?.DataType.ValueType == poco.DataType?.ValueType)
            {
                dbItem.ValueType = DataValueTypes.Any;
            }

            if (context == null)
            {
                dbItem.ClassReference = poco.DataType.IsSpecified() ? poco?.DataType.ToDb() : null;
            }
            else
            {
                dbItem.ClassReference = context.Upsert(poco.DataType);
            }

            return dbItem;
        }

        /// <summary>
        /// Converts a metadata database entity into a poco.
        /// </summary>
        /// <param name="dbItem">The database entity to consider.</param>
        /// <returns>The poco object.</returns>
        public static IBdoMetaData ToPoco(
            this MetaDataDb dbItem)
        {
            if (dbItem == null) return null;

            if (dbItem is ScriptwordDb script)
            {
                return ScriptwordDbConverter.ToPoco(script);
            }
            else
            {
                switch (dbItem.Kind)
                {
                    case BdoMetaDataKind.Object:
                        BdoMetaObject obj = new()
                        {
                            Reference = dbItem?.Reference.ToPoco(),

                            DataType = new BdoDataType(dbItem?.ClassReference?.ToPoco())
                            {
                                DefinitionUniqueName = dbItem.DefinitionUniqueName,
                                Identifier = dbItem.Identifier,
                                ValueType = dbItem.ValueType
                            },
                            Identifier = dbItem.Identifier,
                            Name = dbItem.Name,
                            Schema = dbItem.Schema.ToPoco()
                        };

                        obj.AddItems(dbItem.MetaItems?.Select(q =>
                        {
                            var item = q.ToPoco();
                            if (item != null)
                            {
                                item.Parent = obj;
                            }
                            return item;
                        }).ToArray());
                        return obj;
                    case BdoMetaDataKind.Scalar:
                        BdoMetaScalar scalar = new()
                        {
                            Reference = dbItem?.Reference.ToPoco(),
                            DataType = new BdoDataType(dbItem?.ClassReference?.ToPoco())
                            {
                                DefinitionUniqueName = dbItem.DefinitionUniqueName,
                                Identifier = dbItem.Identifier,
                                ValueType = dbItem.ValueType
                            },
                            Identifier = dbItem.Identifier,
                            Name = dbItem.Name,
                            Schema = dbItem.Schema.ToPoco()
                        };

                        var objects = dbItem.Items?.Select(q => q.ToObject(scalar.DataType.ValueType)).ToList();
                        scalar.WithData(objects);
                        return scalar;
                    case BdoMetaDataKind.Set:
                        BdoMetaSet node = new()
                        {
                            Reference = dbItem?.Reference.ToPoco(),
                            DataType = new BdoDataType(dbItem?.ClassReference?.ToPoco())
                            {
                                DefinitionUniqueName = dbItem.DefinitionUniqueName,
                                Identifier = dbItem.Identifier,
                                ValueType = dbItem.ValueType
                            },
                            Identifier = dbItem.Identifier,
                            Name = dbItem.Name,
                            Schema = dbItem.Schema.ToPoco()
                        };

                        node.AddItems(dbItem.MetaItems?.Select(q =>
                        {
                            var item = q.ToPoco();
                            if (item != null)
                            {
                                item.Parent = node;
                            }
                            return item;
                        }).ToArray());
                        return node;
                }
            }

            return null;
        }
    }
}
