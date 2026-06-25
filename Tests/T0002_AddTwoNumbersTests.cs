using Xunit;
using Leetcode.Problems;
using Leetcode.Models;

namespace Leetcode.Tests;

public class T0002_AddTwoNumbersTests
{
    [Fact]
    public void AddTwoNumbers_EqualLengthLists_ReturnsValidListNode()
    {
        var problem = new P0002_AddTwoNumbers();

        ListNode l1 = new ListNode(1, new ListNode(2, new ListNode(3)));
        ListNode l2 = new ListNode(4, new ListNode(5, new ListNode(6)));
        ListNode result = problem.AddTwoNumbers(l1,l2);
        int[] resultArray = ConvertNodeToArray(result);

        Assert.NotNull(result);

        Assert.Equal(new int[] {5,7,9}, resultArray);
    }

    private int[] ConvertNodeToArray(ListNode node)
    {
        var resultList = new List<int>();
        while (node != null)
        {
            resultList.Add(node.val);
            node = node.next;
        }

        return resultList.ToArray();
    }
}