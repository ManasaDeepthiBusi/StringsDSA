using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

class StringsDSA
{
    //Reverse a String II
    //Given a string, the task is to reverse it.The string is represented by an array of characters s.
    //Perform the reversal in place with O(1) extra memory.
    //Note: no need to return anything, modify the given list.
    static string reverseString(char[] s)
    {
        //Brute:

        //Stack<char> stack = new Stack<char>();

        //foreach (char c in s)
        //{
        //    stack.Push(c);
        //}

        //for (int i = 0; i < s.Length; i++)
        //{
        //    s[i] = stack.Pop();
        //}

        //Optimal:

        int n = s.Length;

        int left = 0; int right = n - 1;

        while (left <= right)
        {
            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;

            left++;
            right--;
        }

        return new string(s);
    }

    //Palindrome Check
    //You are given a string s.Return true if the string is palindrome, otherwise false.
    //A string is called palindrome if it reads the same forward and backward.
    static bool palindromeCheck(string s)
    {
        string input = s;
        string reverse = reverseString(s.ToCharArray());

        if (reverse == s) return true;

        return false;
    }

    //Largest Odd Number in a String
    //Given a string s, representing a large integer, the task is to return the largest-valued odd integer (as a string) that is a substring of the given string s.
    //The number returned should not have leading zero's. But the given input string may have leading zero. (If no odd number is found, then return empty string.)

    static string LargeOddNum(string s)
    {
        int n = s.Length;
        string maxOdd = string.Empty;

        int oddDigit = -1;

        //s = "0214638"
        //s = "5347"
        //s = "362352"

        for (int i = n - 1; i >= 0; i--)
        {
            if (s[i] % 2 == 0)
            {
                continue;
            }

            else
            {
                oddDigit = i;
                break;
            }
        }

        // If no odd digit was found, return an empty string
        if (oddDigit == -1)
        {
            return "";
        }

        //s = "0214638"

        for (int j = 0; j < n; j++)
        {
            if (s[j] == '0') continue;

            //length = (lastIndex - startIndex) + 1;
            int length = oddDigit - j + 1;

            maxOdd = s.Substring(j, length);
            break;

        }

        return maxOdd;
    }

    //Longest Common Prefix
    //Write a function to find the longest common prefix string amongst an array of strings.
    //If there is no common prefix, return an empty string "".

    static string LongestCommonPrefix(string[] strs)
    {
        string longestCommonPrefix = string.Empty;

        int n = strs.Length;

        // Edge case: empty array
        if (strs.Length == 0) return "";

        Array.Sort(strs);

        string first = strs[0];
        string last = strs[n - 1];

        for (int i = 0; i < Math.Min(first.Length, last.Length); i++)
        {
            if (first[i] != last[i]) // Check this condition first to make sure at least first chars match
            {
                return longestCommonPrefix;
            }

            longestCommonPrefix += first[i];

        }

        return longestCommonPrefix;
    }

    //Isomorphic String
    //Given two strings s and t, determine if they are isomorphic.
    //Two strings s and t are isomorphic if the characters in s can be replaced to get t.
    //All occurrences of a character must be replaced with another character while preserving the order of characters.
    //No two characters may map to the same character, but a character may map to itself.
    //Input : s = "egg" , t = "add"
    //Output : true

    static bool isomorphicString(string s, string t)
    {
        // Arrays to store the last seen positions of characters in s and t
        // C# arrays of value types (like int) are initialized to their default value (0 for int)

        int[] smap = new int[256];
        int[] tmap = new int[256];

        // Length of the string
        int n = s.Length;

        // Iterate through each character in the strings
        for (int i = 0; i < n; ++i)
        {
            // If the last seen positions of the current characters don't match, return false
            // s[i] and t[i] are chars, which can be implicitly cast to int for array indexing

            //string s = "egg"; string t = "add";
            //string s = "apple"; string t = "bbnbm";

            if (smap[s[i]] != tmap[t[i]])
            {
                return false;
            }

            // Update the last seen positions
            // Using i + 1 to differentiate from the default 0 value (not seen yet)
            smap[s[i]] = i + 1;
            tmap[t[i]] = i + 1;
        }

        // If all characters match, return true
        return true;
    }

    //Rotate String
    //Given two strings s and goal, return true if and only if s can become goal after some number of shifts on s.
    //A shift on s consists of moving the leftmost character of s to the rightmost position.
    //For example, if s = "abcde", then it will be "bcdea" after one shift.

    static bool rotateString(string s, string goal)
    {
        //Brute:

        //if (s.Length != goal.Length) return false;

        ////s = "abcde" , goal = "cdeab"

        //for (int i = 0; i < s.Length; i++)
        //{
        //    string rotated = s.Substring(i) + s.Substring(0, i);

        //    if (rotated == goal) return true;
        //}

        //return false;

        //Optimal:

        if (s.Length != goal.Length) return false;

        string doubled = s + s;
        //if (doubled.Contains(goal)) return true;

        return doubled.Contains(goal);

    }

    //Sort Characters by Frequency
    //You are given a string s. Return the array of unique characters, sorted by highest to lowest occurring characters.
    //If two or more characters have same frequency then arrange them in alphabetic order.

    static List<char> FrequencySort(string s)
    {
        int n = s.Length;

        // Frequency array for characters 'a' to 'z'
        Dictionary<char, int> charFrequencies = new Dictionary<char, int>();

        for (int i = 0; i < n; i++)
        {
            if (s[i] >= 'a' && s[i] <= 'z')
            {
                if (!charFrequencies.ContainsKey(s[i]))
                {
                    charFrequencies.Add(s[i], 1);
                }

                else
                {
                    charFrequencies[s[i]]++;
                }
            }
        }

        //Convert dictionary to a list of KeyValuePair for sorting

        List<KeyValuePair<char, int>> freqList = new List<KeyValuePair<char, int>>(charFrequencies);

        freqList = freqList.OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key)
            .ToList();

        // Collect characters with non-zero frequency

        List<char> result = new();

        foreach (var record in freqList)
        {
            if (record.Value > 0)
            {
                result.Add(record.Key);
            }
        }

        return result;
    }

    //Valid Anagram
    //Given two strings s and t, return true if t is an anagram of s, and false otherwise.
    //An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, typically using all the original letters exactly once.
    static bool anagramStrings(string s, string t)
    {
        //Brute:

        //if (s.Length != t.Length) return false;

        //// Convert strings to char arrays

        //char[] schars = s.ToCharArray();
        //char[] tchars = t.ToCharArray();

        //// Sort both char arrays

        //Array.Sort(schars);
        //Array.Sort(tchars);

        ////Option 1: Convert sorted char arrays back to strings and compare

        ////string sortedS = new string(schars);
        ////string sortedT = new string(tchars);

        ////return sortedS.Equals(sortedT);

        ////Option 2: Use SequenceEqual to compare char arrays

        //return schars.SequenceEqual(tchars);

        //Optimal:

        if (s.Length != t.Length) return false;

        int[] count = new int[26];

        //Count occurrence of each character in first string
        foreach (char c in s)
        {
            count[c - 'a']++;
        }

        // Decrement the count for each character in the second string
        foreach (char c in t)
        {
            count[c - 'a']--;
        }

        foreach (int i in count)
        {
            if (i != 0) return false;
        }

        return true;

    }
    static void Main(string[] args)
    {
        //char[] s = { 'h', 'e', 'l', 'l', 'o' };
        //reverseString(s);

        //string s = "hannah";
        //palindromeCheck(s);

        //s = "0214638"
        //s = "5347"
        //s = "362352"

        //string s = "0214638";
        //string s = "5347";
        //string maxOdd = LargeOddNum(s);

        //string[] inputStrs = ["flowers", "flow", "fly", "flight"];
        //LongestCommonPrefix(inputStrs);

        //string s = "egg"; string t = "add";
        //string s = "apple"; string t = "bbnbm";

        //bool isIsormorphic = isomorphicString(s, t);
        //string s = "abcde"; string goal = "cdeab";
        //bool same = rotateString(s, goal);

        //string s = "tree";
        //FrequencySort(s);

        //string s = "anagram"; string t = "nagaram";
        string s = "dog"; string t = "cat";
        anagramStrings(s, t);
    }
}
