// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ImplementationComparisonTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test that both implementations behave identically.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RomanNumbers.Tests;

/// <summary>
/// A class to test that both implementations behave identically. The benchmark compares their speed, which is only
/// worth reading as long as they compute the same thing.
/// </summary>
[TestClass]
public class ImplementationComparisonTests
{
    /// <summary>
    /// Checks whether both implementations return the same Roman number for every number in range.
    /// </summary>
    [TestMethod]
    public void BothImplementationsReturnTheSameRomanNumberForEveryNumberInRange()
    {
        for (var number = TestDataProvider.SmallestNumber; number <= TestDataProvider.BiggestNumber; number++)
        {
            Assert.AreEqual(
                RomanNumbersStupid.GetRomanNumber(number),
                RomanNumbersIntelligent.GetRomanNumber(number),
                $"The implementations disagree about {number}.");
        }
    }

    /// <summary>
    /// Checks whether both implementations reject the same numbers with the same message.
    /// </summary>
    /// <param name="number">The number.</param>
    [TestMethod]
    [DynamicData(nameof(TestDataProvider.NumbersOutOfRange), typeof(TestDataProvider))]
    public void BothImplementationsRejectTheSameNumbers(int number)
    {
        var stupidException = Assert.ThrowsExactly<InvalidOperationException>(() => RomanNumbersStupid.GetRomanNumber(number));
        var intelligentException = Assert.ThrowsExactly<InvalidOperationException>(() => RomanNumbersIntelligent.GetRomanNumber(number));

        Assert.AreEqual(stupidException.Message, intelligentException.Message);
    }
}
