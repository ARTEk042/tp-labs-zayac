using System;
using System.Collections.Generic;
using System.Linq;
using Lab4.Core;
using Xunit;

namespace Lab4.Tests;

public class MathAlgorithmsTests
{
    [Fact]
    public void Factorial_OfZero_ReturnsOne()
    {
        long actual = MathAlgorithms.Factorial(0);
        Assert.Equal(1, actual);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    [InlineData(10, 3628800)]
    [InlineData(15, 1307674368000)]
    public void Factorial_ValidInput_ReturnsExpectedValue(int n, long expected)
    {
        long actual = MathAlgorithms.Factorial(n);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Factorial_MaximumSupportedInput_ReturnsCorrectValue()
    {
        long actual = MathAlgorithms.Factorial(20);
        Assert.Equal(2432902008176640000L, actual);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(21)]
    public void Factorial_InvalidInput_ThrowsException(int n)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.Factorial(n));
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(1, "0,1,1")]
    [InlineData(5, "0,1,1,2,3,5")]
    [InlineData(10, "0,1,1,2,3,5,8")]
    public void FibonacciUpTo_NonNegativeLimit_ReturnsSequenceThroughLimit(
        int limit, string expected)
    {
        long[] expectedValues = expected
            .Split(',')
            .Select(long.Parse)
            .ToArray();

        IReadOnlyList<long> actual =
            MathAlgorithms.FibonacciUpTo(limit);

        Assert.Equal(expectedValues, actual);
    }

    [Fact]
    public void FibonacciUpTo_ZeroLimit_ReturnsOnlyZero()
    {
        var actual = MathAlgorithms.FibonacciUpTo(0);
        Assert.Equal(new long[] { 0 }, actual);
    }

    [Fact]
    public void FibonacciUpTo_NegativeLimit_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.FibonacciUpTo(-1));
    }

    [Theory]
    [InlineData(-2.0)]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(3.5)]
    public void Variant12_InDomain_ReturnsFormulaValue(double x)
    {
        double expected =
            Math.Exp(Math.Cos(x)) / (1 + x * x)
            + Math.Atan(Math.Sqrt(x + 2));

        double actual = MathAlgorithms.Variant12(x);

        Assert.Equal(expected, actual, 12);
    }

    [Fact]
    public void Variant12_AtLeftBoundary_ReturnsFiniteValue()
    {
        double actual = MathAlgorithms.Variant12(-2);
        Assert.True(double.IsFinite(actual));
    }

    [Theory]
    [InlineData(-2.0001)]
    [InlineData(-10.0)]
    public void Variant12_BelowDomain_Throws(double x)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.Variant12(x));
    }

    [Fact]
    public void Variant12_NaNInput_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.Variant12(double.NaN));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(-1.25)]
    [InlineData(3.0)]
    public void CosTaylor_ValidInput_MatchesMathCos(double x)
    {
        double expected = Math.Cos(x);
        double actual = MathAlgorithms.CosTaylor(x, 1e-10);

        Assert.Equal(expected, actual, 8);
    }

    [Fact]
    public void CosTaylor_ZeroInput_ReturnsOne()
    {
        double actual = MathAlgorithms.CosTaylor(0);
        Assert.Equal(1.0, actual);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-0.1)]
    public void CosTaylor_NonPositiveEpsilon_Throws(double epsilon)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.CosTaylor(1, epsilon));
    }
}