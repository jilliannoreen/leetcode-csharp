namespace Leetcode.Problems;

using Leetcode.Models;

public class P0002_AddTwoNumbers()
{
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        ListNode result = new ListNode();
        ListNode? current = result;
        int carry = 0;

        while ((l1 != null || l2 != null) && current != null)
        {

            current.val = l1.val + l2.val + carry;
            carry = current.val / 10;
            current.val = current.val % 10;

            current.next = (l1.next == null && l2.next == null && carry == 0) ? null : new ListNode();
            current = current.next;

            l1 = l1.next ?? new ListNode();
            l2 = l2.next ?? new ListNode();
        }

        return result;
    }
}