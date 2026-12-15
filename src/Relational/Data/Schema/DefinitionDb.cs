using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a definition database entity.
/// </summary>
public class DefinitionDb : SchemaSetDb
{
    // -------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------

    #region Properties

    /// <summary>
    /// ID of the parent instance.
    /// </summary>
    public string ParentId { get; set; }

    /// <summary>
    /// Creation date of this instance.
    /// </summary>
    public DateTime CreationDate { get; set; }

    /// <summary>
    /// Last modification date of this instance.
    /// </summary>
    public DateTime LastModificationDate { get; set; }

    /// <summary>
    /// The description database entity of this instance.
    /// </summary>
    [ForeignKey(nameof(TitleStringDictionaryId))]
    public StringDictionaryDb Title { get; set; }

    /// <summary>
    /// The identifier of the title database entity.
    /// </summary>
    public string TitleStringDictionaryId { get; set; }

    /// <summary>
    /// The description database entity of this instance.
    /// </summary>
    [ForeignKey(nameof(DescriptionStringDictionaryId))]
    public StringDictionaryDb Description { get; set; }

    /// <summary>
    /// The identifier of the description database entity.
    /// </summary>
    public string DescriptionStringDictionaryId { get; set; }

    /// <summary>
    /// The children of this instance.
    /// </summary>
    [ForeignKey(nameof(ParentId))]
    public List<DefinitionDb> Children { get; set; }

    /// <summary>
    /// The using item IDs of this instance.
    /// </summary>
    public List<string> UsedItemIds { get; set; }

    #endregion

    // -------------------------------------------------------------
    // CONSTRUCTORS
    // -------------------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the DefinitionDb class.
    /// </summary>
    public DefinitionDb() : base()
    {
    }

    #endregion
}
