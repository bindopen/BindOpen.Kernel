using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using BindOpen.Scoping;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Script;
using Microsoft.EntityFrameworkCore;

namespace BindOpen.Data;

/// <summary>
/// This class provides the relational database context of BindOpen.
/// </summary>
public partial class DataDbContext : DbContext
{
    // Assemblies

    //public DbSet<AssemblyReferenceDb> AssemblyReferences { get; set; }

    /// <summary>
    /// The set of class reference database entities.
    /// </summary>
    public DbSet<ClassReferenceDb> ClassReferences { get; set; }

    // Conditions

    /// <summary>
    /// The set of condition database entities.
    /// </summary>
    public DbSet<ConditionDb> Conditions { get; set; }

    // Meta

    /// <summary>
    /// The set of metadata database entities.
    /// </summary>
    public DbSet<MetaDataDb> MetaDatas { get; set; }

    /// <summary>
    /// The set of metadata set database entities.
    /// </summary>
    public DbSet<MetaSetDb> MetaSets { get; set; }

    // Meta.Configuration

    /// <summary>
    /// The set of configuration database entities.
    /// </summary>
    public DbSet<ConfigurationDb> Configurations { get; set; }

    // Meta.Definition

    /// <summary>
    /// The set of definition database entities.
    /// </summary>
    public DbSet<DefinitionDb> Definitions { get; set; }

    /// <summary>
    /// The set of schema database entities.
    /// </summary>
    public DbSet<SchemaDb> Specs { get; set; }

    /// <summary>
    /// The set of schema rule database entities.
    /// </summary>
    public DbSet<SchemaRuleDb> SchemaRules { get; set; }

    /// <summary>
    /// The set of schema set database entities.
    /// </summary>
    public DbSet<SchemaSetDb> SpecSets { get; set; }

    // Objects.Dictionary

    /// <summary>
    /// The set of key value pair database entities.
    /// </summary>
    public DbSet<KeyValuePairDb> KeyValuePairs { get; set; }

    /// <summary>
    /// The set of string dictionary database entities.
    /// </summary>
    public DbSet<StringDictionaryDb> StringDictionaries { get; set; }

    // Objects.Expression

    /// <summary>
    /// The set of expression database entities.
    /// </summary>
    public DbSet<ExpressionDb> Expressions { get; set; }

    // Objects.Mergers

    /// <summary>
    /// The set of merger database entities.
    /// </summary>
    public DbSet<MergerDb> Mergers { get; set; }

    // Objects.Reference

    /// <summary>
    /// The set of reference database entities.
    /// </summary>
    public DbSet<ReferenceDb> References { get; set; }

    // Scoping.Extensions

    //public DbSet<ExtensionDefinitionDb> ExtensionDefinitions { get; set; }

    /// <summary>
    /// The set of extension group database entities.
    /// </summary>
    public DbSet<ExtensionGroupDb> ExtensionGroups { get; set; }

    /// <summary>
    /// The set of package definition database entities.
    /// </summary>
    public DbSet<PackageDefinitionDb> PackageDefinitions { get; set; }

    // Scoping.Connectors

    /// <summary>
    /// The set of connector definition database entities.
    /// </summary>
    public DbSet<ConnectorDefinitionDb> ConnectorDefinitions { get; set; }

    /// <summary>
    /// The set of connector dictionary database entities.
    /// </summary>
    public DbSet<ConnectorDictionaryDb> ConnectorDictionaries { get; set; }

    //public DbSet<EntityDefinitionDb> EntityDefinitions { get; set; }

    //public DbSet<EntityDictionaryDb> EntityDictionaries { get; set; }

    //public DbSet<FunctionDefinitionDb> FunctionDefinitions { get; set; }

    //public DbSet<FunctionDictionaryDb> FunctionDictionaries { get; set; }

    /// <summary>
    /// The set of scriptword database entities.
    /// </summary>
    public DbSet<ScriptwordDb> Scriptwords { get; set; }

    //public DbSet<TaskDefinitionDb> TaskDefinitions { get; set; }

    //public DbSet<TaskDictionaryDb> TaskDictionaries { get; set; }

    /// <summary>
    /// Instantiates a new instance of the DataDbContext class from options.
    /// </summary>
    /// <param name="options">The options to consider.</param>
    public DataDbContext(DbContextOptions<DataDbContext> options)
    {
        ChangeTracker.LazyLoadingEnabled = false;
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    /// <summary>
    /// The connection string of the database to consider.
    /// </summary>
    private string _connectionString;

    /// <summary>
    /// Instantiates a new instance of the DataDbContext class from a connection string.
    /// </summary>
    /// <param name="connectionString">The connection string to consider.</param>
    public DataDbContext(string connectionString) : base()
    {
        _connectionString = connectionString;
    }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //=> optionsBuilder
    //    .AddInterceptors(new DataDbContextInterceptor());

    /// <summary>
    /// Creates the database model.
    /// </summary>
    /// <param name="modelBuilder">The model builder to consider.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // table names

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var displayName = entityType.DisplayName();
            if (displayName.EndsWith("Db"))
            {
                displayName = displayName[0..^2];
            }

            entityType.SetSchema("bdo");
            entityType.SetTableName(displayName);
        }

        // multiple keys

        modelBuilder.Entity<KeyValuePairDb>()
            .HasKey(nameof(KeyValuePairDb.Key), nameof(KeyValuePairDb.StringDictionaryId));

        // delete cascade

        modelBuilder
            .Entity<StringDictionaryDb>()
            .HasMany(e => e.Values)
            .WithOne(e => e.StringDictionary)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder
            .Entity<ExpressionDb>()
            .HasOne(e => e.Scriptword)
            .WithOne(e => e.Expression)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder
            .Entity<ReferenceDb>()
            .HasOne(e => e.Expression)
            .WithOne(e => e.Reference)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder
            .Entity<MetaDataDb>()
            .HasOne(e => e.ClassReference)
            .WithOne(e => e.MetaData)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder
            .Entity<MetaDataDb>()
            .HasMany(e => e.MetaItems)
            .WithOne(e => e.MetaParent)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder
            .Entity<ScriptwordDb>()
            .HasOne(e => e.Child)
            .WithOne(e => e.Parent as ScriptwordDb)
            .OnDelete(DeleteBehavior.ClientCascade);

        // table relationships

        modelBuilder.Entity<MetaSetDb>()
            .HasMany(e => e.MetaItems)
            .WithMany(e => e.Sets)
            .UsingEntity($"{nameof(MetaDataDb)}_{nameof(MetaSetDb)}".Replace("Db", ""),
                l => l.HasOne(typeof(MetaDataDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(MetaDataDb)[0..^2]}Id")
                    .HasPrincipalKey(nameof(MetaDataDb.Identifier))
                    .OnDelete(DeleteBehavior.ClientCascade),
                r => r.HasOne(typeof(MetaSetDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(MetaSetDb)[0..^2]}Id")
                    .HasPrincipalKey(nameof(MetaSetDb.Identifier))
                    .OnDelete(DeleteBehavior.ClientCascade),
                j => j.HasKey($"{nameof(MetaDataDb)[0..^2]}Id", $"{nameof(MetaSetDb)[0..^2]}Id"));

        modelBuilder.Entity<SchemaDb>()
            .HasMany(e => e.Items)
            .WithMany(e => e.Supers)
            .UsingEntity($"{nameof(SchemaDb)}_{nameof(SchemaSetDb)}".Replace("Db", ""),
                l => l.HasOne(typeof(SchemaDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(SchemaDb)[0..^2]}Id")
                    .HasPrincipalKey(nameof(SchemaDb.Identifier)),
                r => r.HasOne(typeof(SchemaDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(SchemaSetDb)[0..^2]}Id")
                    .HasPrincipalKey(nameof(SchemaSetDb.Identifier)),
                j => j.HasKey($"{nameof(SchemaDb)[0..^2]}Id", $"{nameof(SchemaSetDb)[0..^2]}Id"));

        modelBuilder.Entity<ExtensionGroupDb>()
            .HasMany(e => e.SubGroups)
            .WithMany(e => e.Supers)
            .UsingEntity($"{nameof(ExtensionGroupDb)}_{nameof(ExtensionGroupDb)}".Replace("Db", ""),
                l => l.HasOne(typeof(ExtensionGroupDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(ExtensionGroupDb)[0..^2]}SubId")
                    .HasPrincipalKey(nameof(ExtensionGroupDb.Identifier)),
                r => r.HasOne(typeof(ExtensionGroupDb))
                    .WithMany()
                    .HasForeignKey($"{nameof(ExtensionGroupDb)[0..^2]}SetId")
                    .HasPrincipalKey(nameof(ExtensionGroupDb.Identifier)),
                j => j.HasKey($"{nameof(ExtensionGroupDb)[0..^2]}SubId", $"{nameof(ExtensionGroupDb)[0..^2]}SetId"));
    }
}
