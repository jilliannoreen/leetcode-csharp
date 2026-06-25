using Leetcode.Problems;
using Xunit;


namespace Leetcode.Tests;

public class T0009_PalindromeNumbers
{
    [Fact]
    public void IsNumberPalindrome_OnePositiveDigit_ReturnsTrue()
    {
        var problem = new P0009_PalindromeNumber();
        var result = problem.IsNumberPalindrome(8);

        Assert.True(result);
    }

    [Fact]
    public void IsNumberPalindrome_ThreeDigitPalindrome_ReturnsTrue()
    {
        var problem = new P0009_PalindromeNumber();
        var result = problem.IsNumberPalindrome(121);

        Assert.True(result);
    }

    [Fact]
    public void IsNumberPalindrome_TwoDigitNonPalindrome_ReturnsFalse()
    {
        var problem = new P0009_PalindromeNumber();
        var result = problem.IsNumberPalindrome(10);

        Assert.False(result);
    }

    [Fact]
    public void IsNumberPalindrome_NegativeNumber_ReturnsFalse()
    {
        var problem = new P0009_PalindromeNumber();
        var result = problem.IsNumberPalindrome(-121);

        Assert.False(result);
    }
}