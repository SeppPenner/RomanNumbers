// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RomanNumberTestsBase.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The tests every implementation of the Roman number conversion has to pass.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RomanNumbers.Tests;

/// <summary>
/// The tests every implementation of the Roman number conversion has to pass. Both implementations answer the same
/// question, so they are held against the same tests instead of against each other only.
/// </summary>
public abstract class RomanNumberTestsBase
{
    /// <summary>
    /// Gets the Roman number with the implementation under test.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>The Roman number.</returns>
    protected abstract string GetRomanNumber(int number);

    /// <summary>
    /// Checks whether the numbers whose Roman spelling is written out by hand are converted as expected.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="expectedRomanNumber">The expected Roman number.</param>
    [TestMethod]
    [DynamicData(nameof(TestDataProvider.KnownRomanNumbers), typeof(TestDataProvider))]
    public void GetRomanNumberReturnsTheExpectedRomanNumber(int number, string expectedRomanNumber)
    {
        Assert.AreEqual(expectedRomanNumber, this.GetRomanNumber(number));
    }

    /// <summary>
    /// Checks whether ninety is XC and not LC. A lookup table held LC up to version 1.0.1.0, which affected every
    /// number with a nine in the tens place, so 400 of the 3999 numbers in range.
    /// </summary>
    [TestMethod]
    public void GetRomanNumberReturnsXcForNinety()
    {
        Assert.AreEqual("XC", this.GetRomanNumber(90));
    }

    /// <summary>
    /// Checks whether every number in range is converted into a Roman number that can be read back into exactly
    /// that number again. Reading goes the opposite way of writing, so a wrong result cannot hide behind the same
    /// mistake being made twice.
    /// </summary>
    [TestMethod]
    public void GetRomanNumberReturnsAValueThatReadsBackToTheSameNumber()
    {
        for (var number = TestDataProvider.SmallestNumber; number <= TestDataProvider.BiggestNumber; number++)
        {
            var romanNumber = this.GetRomanNumber(number);
            Assert.AreEqual(number, TestDataProvider.GetArabicNumber(romanNumber), $"The Roman number {romanNumber} was returned for {number}.");
        }
    }

    /// <summary>
    /// Checks whether every number in range is converted into a canonically written Roman number, so no digit is
    /// repeated more than three times and only the six usual subtractive pairs are used. Reading the result back
    /// alone does not catch that, IIII and IV both stand for four.
    /// </summary>
    [TestMethod]
    public void GetRomanNumberReturnsACanonicallyWrittenRomanNumber()
    {
        for (var number = TestDataProvider.SmallestNumber; number <= TestDataProvider.BiggestNumber; number++)
        {
            var romanNumber = this.GetRomanNumber(number);
            Assert.IsTrue(TestDataProvider.IsCanonical(romanNumber), $"The Roman number {romanNumber} was returned for {number}.");
        }
    }

    /// <summary>
    /// Checks whether the result contains nothing but Roman digits, especially no white space. The stupid
    /// implementation passes a blank as a placeholder character for the thousands and trims the result afterwards.
    /// </summary>
    [TestMethod]
    public void GetRomanNumberReturnsRomanDigitsOnly()
    {
        for (var number = TestDataProvider.SmallestNumber; number <= TestDataProvider.BiggestNumber; number++)
        {
            var romanNumber = this.GetRomanNumber(number);
            Assert.IsTrue(romanNumber.All(digit => "IVXLCDM".Contains(digit)), $"The Roman number {romanNumber} was returned for {number}.");
        }
    }

    /// <summary>
    /// Checks whether a number outside the supported range is rejected instead of being converted into something
    /// wrong.
    /// </summary>
    /// <param name="number">The number.</param>
    [TestMethod]
    [DynamicData(nameof(TestDataProvider.NumbersOutOfRange), typeof(TestDataProvider))]
    public void GetRomanNumberThrowsForANumberOutOfRange(int number)
    {
        var exception = Assert.ThrowsExactly<InvalidOperationException>(() => this.GetRomanNumber(number));
        Assert.AreEqual(TestDataProvider.OutOfRangeMessage, exception.Message);
    }
}
