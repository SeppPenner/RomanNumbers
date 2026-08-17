// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RomanNumbersStupidTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="RomanNumbersStupid" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RomanNumbers.Tests;

/// <summary>
/// A class to test the <see cref="RomanNumbersStupid"/> class.
/// </summary>
[TestClass]
public class RomanNumbersStupidTests : RomanNumberTestsBase
{
    /// <inheritdoc cref="RomanNumberTestsBase.GetRomanNumber(int)"/>
    /// <seealso cref="RomanNumberTestsBase.GetRomanNumber(int)"/>
    protected override string GetRomanNumber(int number)
    {
        return RomanNumbersStupid.GetRomanNumber(number);
    }
}
