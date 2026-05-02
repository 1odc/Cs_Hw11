using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cs_Hw11
{
    public static class IntExtensions
    {
        public static bool IsFibonacci(this int n)
        {
            bool IsPerfectSquare(int x)
            {
                int s = (int)Math.Sqrt(x);
                return s * s == x;
            }

            return IsPerfectSquare(5 * n * n + 4) ||
                   IsPerfectSquare(5 * n * n - 4);
        }
    }
    public static class StringExtensions
    {
        public static int WordCount(this string text)
        {
            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static int LastWordLength(this string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words[^1].Length;
        }
    }
    public static class BracketExtensions
    {
        public static bool IsValidBrackets(this string s)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in s)
            {
                if (c == '(' || c == '{' || c == '[')
                    stack.Push(c);

                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0) return false;

                    char open = stack.Pop();

                    if (!IsPair(open, c))
                        return false;
                }
            }

            return stack.Count == 0;
        }

        private static bool IsPair(char open, char close)
        {
            return (open == '(' && close == ')') ||
                   (open == '{' && close == '}') ||
                   (open == '[' && close == ']');
        }
    }
    public static class ArrayExtensions
    {
        public static int[] Filter(this int[] arr, Func<int, bool> predicate)
        {
            int count = 0;

            foreach (var x in arr)
                if (predicate(x))
                    count++;

            int[] result = new int[count];
            int i = 0;

            foreach (var x in arr)
                if (predicate(x))
                    result[i++] = x;

            return result;
        }
    }
}
