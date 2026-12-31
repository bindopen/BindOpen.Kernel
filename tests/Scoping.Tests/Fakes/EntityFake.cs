using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using System;
using System.ComponentModel;

namespace BindOpen.Scoping.Tests.Fakes;

/// <summary>
/// This class represents a fake database entity used to test complex property mapping,
/// nested nodes, and conditional script-based validation rules.
/// </summary>
[BdoEntity(
    Name = "testEntity",
    Description = "Database field simulation.",
    CreationDate = "2016-09-14"
)]
public class EntityFake : BdoEntity, IEntityFake
{
    /// <summary>
    /// The unique extension name used by the scoping engine.
    /// </summary>
    public static readonly string __DefinitionUniqueName = "scoping.tests$testEntity";

    // -----------------------------------------------
    // VARIABLES
    // -----------------------------------------------

    #region Variables

    private string _relativePath = null;

    #endregion

    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// A boolean value with multiple aliases and a conditional requirement.
    /// It is required only if 'stringValue' equals 'AA'.
    /// </summary>
    [BdoProperty("boolValue", "b", "bValue")]
    [BdoProperty(Description = "This is a boolean property with aliases.")]
    [BdoProperty(RequirementLevels.Optional, @"$eq($this(""stringValue""), ""AA"")")]
    public IBdoMetaScalar<bool?> BoolValue { get; set; }

    /// <summary>
    /// A simple string property.
    /// </summary>
    [BdoProperty(Name = "stringValue")]
    public string StringValue { get; set; }

    /// <summary>
    /// A simple integer property.
    /// </summary>
    [BdoProperty(Name = "intValue")]
    public int IntValue { get; set; }

    /// <summary>
    /// An enumeration property mapping AccessibilityLevels.
    /// </summary>
    [BdoProperty(Name = "enumValue")]
    public AccessibilityLevels EnumValue { get; set; }

    /// <summary>
    /// A complex metadata node property. Also accessible as a function.
    /// </summary>
    [BdoProperty(Name = "inputs")]
    [BdoFunction(Name = "input")]
    public BdoMetaSet Inputs { get; set; }

    /// <summary>
    /// A recursive property allowing for sub-entities.
    /// </summary>
    [BdoProperty(Name = "subEntity")]
    public EntityFake SubEntity { get; set; }

    // Path Management --------------------------

    /// <summary>
    /// The primary path of this entity.
    /// </summary>
    [BdoProperty("path")]
    public string Path { get; set; }

    /// <summary>
    /// Gets or sets the relative path, automatically updating the primary Path.
    /// </summary>
    public string RelativePath
    {
        get => _relativePath;
        set => WithPath(null, value);
    }

    /// <summary>
    /// Updates the path and relative path of this instance.
    /// </summary>
    public virtual IBdoEntity WithPath(string path = null, string relativePath = null)
    {
        string absolutePath = path ?? Path;

        if (!string.IsNullOrEmpty(relativePath))
        {
            _relativePath = relativePath;
        }

        if (!string.IsNullOrEmpty(_relativePath) && !string.IsNullOrEmpty(absolutePath))
        {
            if (absolutePath.StartsWith(_relativePath))
            {
                absolutePath = absolutePath[_relativePath.Length..];
            }
        }

        Path = absolutePath;
        return this;
    }

    // Meta Metadata --------------------------

    /// <summary>
    /// The date and time the entity was created.
    /// </summary>
    [BdoProperty("creationDate")]
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// A free-form flag value associated with the entity.
    /// </summary>
    [BdoProperty("flag")]
    public string Flag { get; set; }

    /// <summary>
    /// Sets the Flag property.
    /// </summary>
    /// <param name="flag">The flag value to assign.</param>
    /// <returns>The updated IBdoEntity instance.</returns>
    public IBdoEntity WithFlag(string flag)
    {
        Flag = flag;
        return this;
    }

    /// <summary>
    /// Indicates whether the entity is read-only.
    /// </summary>
    [BdoProperty("isReadOnly")]
    [DefaultValue(false)]
    public bool IsReadonly { get; set; }

    /// <summary>
    /// Sets the read-only state of the entity.
    /// </summary>
    /// <param name="readOnly">When true, the entity becomes read-only.</param>
    /// <returns>The updated IBdoEntity instance.</returns>
    public IBdoEntity AsReadonly(bool readOnly = false)
    {
        IsReadonly = readOnly;
        return this;
    }

    /// <summary>
    /// The date and time the entity was last accessed.
    /// </summary>
    [BdoProperty("lastAccessDate")]
    public DateTime? LastAccessDate { get; set; }

    /// <summary>
    /// Sets the last access date of the entity.
    /// </summary>
    /// <param name="date">The last access date, or null to clear it.</param>
    /// <returns>The updated IBdoEntity instance.</returns>
    public IBdoEntity WithLastAccessDate(DateTime? date)
    {
        LastAccessDate = date;
        return this;
    }

    /// <summary>
    /// The path of the parent entity.
    /// </summary>
    [BdoProperty("parentPath")]
    public string ParentPath { get; set; }

    /// <summary>
    /// Sets the parent path of the entity.
    /// </summary>
    /// <param name="path">The parent path to assign.</param>
    /// <returns>The updated IBdoEntity instance.</returns>
    public IBdoEntity WithParentPath(string path)
    {
        ParentPath = path;
        return this;
    }

    /// <summary>
    /// The date and time the entity was last written.
    /// </summary>
    [BdoProperty("lastWriteDate")]
    public DateTime? LastWriteDate { get; set; }

    /// <summary>
    /// Sets the last write date of the entity.
    /// </summary>
    /// <param name="date">The last write date, or null to clear it.</param>
    /// <returns>The updated IBdoEntity instance.</returns>
    public IBdoEntity WithLastWriteDate(DateTime? date)
    {
        LastWriteDate = date;
        return this;
    }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityFake"/> class.
    /// </summary>
    public EntityFake() : base() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityFake"/> class with a specific path.
    /// </summary>
    /// <param name="path">The absolute path of the entity.</param>
    public EntityFake(string path) : base()
    {
        WithPath(path);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityFake"/> class
    /// with a file name, a folder path and an optional sub-entity.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="folderPath">The path of the folder that contains the file.</param>
    /// <param name="subEntity">An optional sub-entity to attach, or null.</param>
    public EntityFake(string fileName, string folderPath, EntityFake subEntity = null) : base()
    {
        WithPath(fileName, folderPath);
        SubEntity = subEntity;
    }

    #endregion

    /// <summary>
    /// Returns a string representation of the entity, based on its path.
    /// </summary>
    /// <returns>The path of the entity, or an empty string if no path is set.</returns>
    public override string ToString() => Path ?? string.Empty;
}