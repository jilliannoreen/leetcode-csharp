namespace Leetcode.Problems;

public class P0009_PalindromeNumber
{
    public bool IsNumberPalindrome(int x)
    {
        if (x < 0)
            return false;

        int original = x;
        int reversed = 0;
        
        while (x > 0)
        {
            reversed = (reversed * 10) + (x % 10);
            x = (int)Math.Floor((decimal)x / 10);
        }
        

        return original == reversed;

    }
}