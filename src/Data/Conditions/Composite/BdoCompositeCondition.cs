using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data.Conditions
{
    /// <summary>
    /// This class represents an advanced condition.
    /// </summary>
    public class BdoCompositeCondition : BdoCondition, IBdoCompositeCondition
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// Kind of this instance.
        /// </summary>
        public BdoCompositeConditionKind CompositionKind { get; set; } = BdoCompositeConditionKind.And;

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the CompositeCondition class.
        /// </summary>
        public BdoCompositeCondition()
        {
        }

        /// <summary>
        /// Instantiates a new instance of the CompositeCondition class.
        /// </summary>
        /// <param name="kind">The kind parameter.</param>
        /// <param name="conditions">The conditions to consider.</param>
        public BdoCompositeCondition(
            BdoCompositeConditionKind kind,
            params IBdoCondition[] conditions)
        {
            _children = new TBdoSet<IBdoCondition>(conditions);
        }

        #endregion

        // ------------------------------------------
        // ACCESSORS
        // ------------------------------------------

        #region

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <param name="areas">The areas to consider.</param>
        public override object Clone()
        {
            var condition = new BdoCompositeCondition();
            //condition.Conditions.AddRange(Conditions.Select(p => p.Clone() as BdoCondition));

            return condition;
        }

        #endregion

        // ------------------------------------------
        // ITParent Implementation
        // ------------------------------------------

        #region ITParent

        /// <summary>
        /// The children of this instance.
        /// </summary>
        protected ITBdoSet<IBdoCondition> _children = null;

        /// <summary>
        /// The children of this instance.
        /// </summary>
        public ITBdoSet<IBdoCondition> _Children { get => _children; set { _children = value; } }

        /// <summary>
        /// Inserts a child condition into this composite condition.
        /// </summary>
        /// <typeparam name="Q">The type of the child condition to insert.</typeparam>
        /// <param name="updater">The updater action to apply to the new child, if any.</param>
        /// <returns>Returns the inserted child condition.</returns>
        public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoCondition, new()
        {
            var child = BdoData.New(updater);
            child.WithParent<IBdoCondition, IBdoCompositeCondition>(this);

            return child;
        }

        /// <summary>
        /// Removes the children of this composite condition.
        /// </summary>
        /// <param name="filter">The filter to apply on the children, if any.</param>
        /// <param name="isRecursive">Whether to remove the children recursively.</param>
        public void RemoveChildren(Predicate<IBdoCondition> filter = null, bool isRecursive = false)
        {
            _children?.Remove(filter);
        }

        #endregion
    }
}
