// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The test data and the reference implementation both test classes work with.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RomanNumbers.Tests;

/// <summary>
/// The test data and the reference implementation both test classes work with.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The smallest number both implementations accept.
    /// </summary>
    public const int SmallestNumber = 1;

    /// <summary>
    /// The biggest number both implementations accept.
    /// </summary>
    public const int BiggestNumber = 3999;

    /// <summary>
    /// The message both implementations use for a number outside the supported range.
    /// </summary>
    public const string OutOfRangeMessage = "The number is not in the range of 1 to 3999";

    /// <summary>
    /// The values of the single Roman digits, needed to read a Roman number back into an Arabic one.
    /// </summary>
    private static readonly Dictionary<char, int> DigitValues = new()
    {
        { 'I', 1 },
        { 'V', 5 },
        { 'X', 10 },
        { 'L', 50 },
        { 'C', 100 },
        { 'D', 500 },
        { 'M', 1000 },
    };

    /// <summary>
    /// Matches a Roman number that is written in the canonical way, so at most three repetitions of a digit and
    /// only the six subtractive pairs CM, CD, XC, XL, IX and IV.
    /// </summary>
    private static readonly Regex CanonicalRomanNumber = new("^M{0,3}(CM|CD|D?C{0,3})(XC|XL|L?X{0,3})(IX|IV|V?I{0,3})$", RegexOptions.Compiled);

    /// <summary>
    /// Gets the numbers whose Roman spelling is written out by hand, so that the tests do not only compare the code
    /// against itself. They cover the plain digits, all six subtractive pairs and both ends of the range.
    /// </summary>
    public static IEnumerable<object[]> KnownRomanNumbers =>
    [
        [1, "I"],
        [2, "II"],
        [3, "III"],
        [4, "IV"],
        [5, "V"],
        [8, "VIII"],
        [9, "IX"],
        [10, "X"],
        [14, "XIV"],
        [40, "XL"],
        [44, "XLIV"],
        [49, "XLIX"],
        [50, "L"],
        [89, "LXXXIX"],
        [90, "XC"],
        [95, "XCV"],
        [99, "XCIX"],
        [100, "C"],
        [400, "CD"],
        [444, "CDXLIV"],
        [500, "D"],
        [900, "CM"],
        [999, "CMXCIX"],
        [1000, "M"],
        [1990, "MCMXC"],
        [2024, "MMXXIV"],
        [3000, "MMM"],
        [3888, "MMMDCCCLXXXVIII"],
        [3999, "MMMCMXCIX"],
    ];

    /// <summary>
    /// Gets the numbers outside the supported range that both implementations have to reject.
    /// </summary>
    public static IEnumerable<object[]> NumbersOutOfRange =>
    [
        [int.MinValue],
        [-1],
        [0],
        [4000],
        [int.MaxValue],
    ];

    /// <summary>
    /// Reads a Roman number back into an Arabic one. This goes the opposite way of the code under test, a digit is
    /// subtracted when a bigger digit follows it and added otherwise, so a wrong Roman number cannot cancel itself
    /// out against the same mistake in the implementation.
    /// </summary>
    /// <param name="romanNumber">The Roman number.</param>
    /// <returns>The Arabic number the Roman number stands for.</returns>
    public static int GetArabicNumber(string romanNumber)
    {
        var result = 0;

        for (var position = 0; position < romanNumber.Length; position++)
        {
            var currentValue = DigitValues[romanNumber[position]];
            var isSubtractive = position + 1 < romanNumber.Length && DigitValues[romanNumber[position + 1]] > currentValue;
            result += isSubtractive ? -currentValue : currentValue;
        }

        return result;
    }

    /// <summary>
    /// Checks whether a Roman number is written in the canonical way. The empty string is rejected explicitly
    /// because every part of the regular expression is optional, so it would match otherwise.
    /// </summary>
    /// <param name="romanNumber">The Roman number.</param>
    /// <returns><c>true</c> if the Roman number is canonical, <c>false</c> otherwise.</returns>
    public static bool IsCanonical(string romanNumber)
    {
        return romanNumber.Length > 0 && CanonicalRomanNumber.IsMatch(romanNumber);
    }
}
