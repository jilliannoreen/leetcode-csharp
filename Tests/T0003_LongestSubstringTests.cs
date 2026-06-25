

namespace Leetcode.Tests;

using Xunit;
using Leetcode.Problems;

public class T0009_LongestSubstringTests
{
    [Fact]
    public void LongestSubstring_EmptyString_ReturnsZero()
    {
        var problem = new P0003_LengthOfLongestSubstring();
        int result = problem.LengthOfLongestSubstring("");

        Assert.Equal(0, result);
    }

    [Fact]
    public void LongestSubstring_WhiteSpace_ReturnsOne()
    {
        var problem = new P0003_LengthOfLongestSubstring();
        int result = problem.LengthOfLongestSubstring(" ");

        Assert.Equal(1, result);
    }
}
