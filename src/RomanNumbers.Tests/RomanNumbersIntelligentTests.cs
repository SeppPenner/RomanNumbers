// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RomanNumbersIntelligentTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="RomanNumbersIntelligent" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RomanNumbers.Tests;

/// <summary>
/// A class to test the <see cref="RomanNumbersIntelligent"/> class.
/// </summary>
[TestClass]
public class RomanNumbersIntelligentTests : RomanNumberTestsBase
{
    /// <inheritdoc cref="RomanNumberTestsBase.GetRomanNumber(int)"/>
    /// <seealso cref="RomanNumberTestsBase.GetRomanNumber(int)"/>
    protected override string GetRomanNumber(int number)
    {
        return RomanNumbersIntelligent.GetRomanNumber(number);
    }
}
