namespace Leetcode.Models;

public class TrieNode
{
    public Dictionary<char, TrieNode> Children { get; set; } = new Dictionary<char, TrieNode>();
    public bool IsEndOfWord = false;
}