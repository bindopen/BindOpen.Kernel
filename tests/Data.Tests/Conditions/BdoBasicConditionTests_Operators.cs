using System;
using BindOpen.Data;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;
using BindOpen.Scoping.Script;
using FluentAssertions;
using NUnit.Framework;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Contains unit tests for the comparison operators of <see cref="BdoBasicCondition"/>.
/// </summary>
/// <remarks>
/// These tests verify that <see cref="IBdoBasicCondition"/> correctly evaluates
/// the comparison operators GreaterThan (&gt;), LesserThan (&lt;),
/// GreaterOrEqualThan (&gt;=) and LesserOrEqualThan (&lt;=)
/// between <see cref="BdoMetaScalar"/> arguments.
/// </remarks>
[TestFixture]
public class BdoBasicConditionTests_Operators
{
    private readonly StubScriptInterpreter _interpreter = new();

    // ------------------------------------------
    // TESTS: GREATER THAN (>)
    // ------------------------------------------

    /// <summary>
    /// Verifies that the GreaterThan (&gt;) operator returns true when the left operand
    /// is greater than the right operand, and false when it is not.
    /// </summary>
    [Test]
    public void Evaluate_GreaterThan()
    {
        var left = BdoData.NewScalar("left", 10);
        var right = BdoData.NewScalar("right", 5);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.GreaterThan, right));

        result.Should().BeTrue("10 is greater than 5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(right, DataOperators.GreaterThan, left));

        result.Should().BeFalse("5 is not greater than 10.");
    }

    /// <summary>
    /// Verifies that the GreaterThan (&gt;) operator returns false when both operands are equal.
    /// </summary>
    [Test]
    public void Evaluate_GreaterThan_EqualValues()
    {
        var left = BdoData.NewScalar("left", 7);
        var right = BdoData.NewScalar("right", 7);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.GreaterThan, right));

        result.Should().BeFalse("7 is not greater than 7.");
    }

    // ------------------------------------------
    // TESTS: LESSER THAN (<)
    // ------------------------------------------

    /// <summary>
    /// Verifies that the LesserThan (&lt;) operator returns true when the left operand
    /// is lesser than the right operand, and false when it is not.
    /// </summary>
    [Test]
    public void Evaluate_LesserThan()
    {
        var left = BdoData.NewScalar("left", 5);
        var right = BdoData.NewScalar("right", 10);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.LesserThan, right));

        result.Should().BeTrue("5 is lesser than 10.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(right, DataOperators.LesserThan, left));

        result.Should().BeFalse("10 is not lesser than 5.");
    }

    /// <summary>
    /// Verifies that the LesserThan (&lt;) operator returns false when both operands are equal.
    /// </summary>
    [Test]
    public void Evaluate_LesserThan_EqualValues()
    {
        var left = BdoData.NewScalar("left", 7);
        var right = BdoData.NewScalar("right", 7);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.LesserThan, right));

        result.Should().BeFalse("7 is not lesser than 7.");
    }

    // ------------------------------------------
    // TESTS: GREATER OR EQUAL THAN (≥)
    // ------------------------------------------

    /// <summary>
    /// Verifies that the GreaterOrEqualThan (&gt;=) operator returns true when the left operand
    /// is greater than or equal to the right operand, and false when it is lesser.
    /// </summary>
    [Test]
    public void Evaluate_GreaterOrEqualThan()
    {
        var greater = BdoData.NewScalar("greater", 10);
        var equal = BdoData.NewScalar("equal", 10);
        var lesser = BdoData.NewScalar("lesser", 5);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(greater, DataOperators.GreaterOrEqualThan, lesser));

        result.Should().BeTrue("10 is greater than or equal to 5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(equal, DataOperators.GreaterOrEqualThan, greater));

        result.Should().BeTrue("10 is equal to 10, hence greater than or equal.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(lesser, DataOperators.GreaterOrEqualThan, greater));

        result.Should().BeFalse("5 is not greater than or equal to 10.");
    }

    // ------------------------------------------
    // TESTS: LESSER OR EQUAL THAN (≤)
    // ------------------------------------------

    /// <summary>
    /// Verifies that the LesserOrEqualThan (&lt;=) operator returns true when the left operand
    /// is lesser than or equal to the right operand, and false when it is greater.
    /// </summary>
    [Test]
    public void Evaluate_LesserOrEqualThan()
    {
        var lesser = BdoData.NewScalar("lesser", 5);
        var equal = BdoData.NewScalar("equal", 10);
        var greater = BdoData.NewScalar("greater", 10);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(lesser, DataOperators.LesserOrEqualThan, greater));

        result.Should().BeTrue("5 is lesser than or equal to 10.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(equal, DataOperators.LesserOrEqualThan, greater));

        result.Should().BeTrue("10 is equal to 10, hence lesser than or equal.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(greater, DataOperators.LesserOrEqualThan, lesser));

        result.Should().BeFalse("10 is not lesser than or equal to 5.");
    }

    // ------------------------------------------
    // TESTS: NUMERIC (NON-INTEGER) VALUES
    // ------------------------------------------

    /// <summary>
    /// Verifies that the comparison operators (&gt;, &lt;, &gt;=, &lt;=) also evaluate
    /// correctly with non-integer (double) scalar values.
    /// </summary>
    [Test]
    public void Evaluate_Operators_WithDoubleValues()
    {
        var left = BdoData.NewScalar("left", 1.5);
        var right = BdoData.NewScalar("right", 2.5);

        bool result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.LesserThan, right));

        result.Should().BeTrue("1.5 is lesser than 2.5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.LesserOrEqualThan, right));

        result.Should().BeTrue("1.5 is lesser than or equal to 2.5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(right, DataOperators.GreaterThan, left));

        result.Should().BeTrue("2.5 is greater than 1.5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(right, DataOperators.GreaterOrEqualThan, left));

        result.Should().BeTrue("2.5 is greater than or equal to 1.5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(left, DataOperators.GreaterThan, right));

        result.Should().BeFalse("1.5 is not greater than 2.5.");

        result = _interpreter.Evaluate(
            BdoData.NewCondition(right, DataOperators.LesserThan, left));

        result.Should().BeFalse("2.5 is not lesser than 1.5.");
    }

    // ------------------------------------------
    // FAKE
    // ------------------------------------------

    /// <summary>
    /// A minimal <see cref="IBdoScriptInterpreter"/> implementation used to satisfy
    /// the <c>BdoConditionExtensions.Evaluate</c> extension receiver.
    /// </summary>
    /// <remarks>
    /// The basic-condition evaluation path never delegates to the interpreter,
    /// so all members throw when actually invoked.
    /// </remarks>
    private sealed class StubScriptInterpreter : IBdoScriptInterpreter
    {
        /// <inheritdoc/>
        public object Evaluate(
            IBdoExpression exp,
            IBdoMetaSet varSet = null,
            IBdoLog log = null) =>
            throw new NotSupportedException();

        /// <inheritdoc/>
        public object Evaluate(
            IBdoScriptword word,
            IBdoMetaSet varSet = null,
            IBdoLog log = null,
            bool root = true) =>
            throw new NotSupportedException();

        /// <inheritdoc/>
        public object Evaluate(
            IBdoReference reference,
            IBdoMetaSet varSet = null,
            IBdoLog log = null) =>
            throw new NotSupportedException();

        /// <inheritdoc/>
        public IBdoScriptword FindNextWord(
            string script,
            IBdoLog log = null) =>
            throw new NotSupportedException();

        /// <inheritdoc/>
        public object Clone() => this;

        /// <inheritdoc/>
        public T Clone<T>() => (T)Clone();

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}