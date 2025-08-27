using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Advanced_Csharp_Assignments.Assignment02
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Demo
            Console.WriteLine("Q1: Count numbers greater than X");
            int[] arr1 = { 11, 5, 3 };
            int[] queries = { 1, 5, 13 };
            foreach (var q in queries)
                Console.WriteLine(CountGreater(arr1, q));
            Console.WriteLine();
            #endregion

            #region Q2 Demo
            Console.WriteLine("Q2: Palindrome check");
            int[] arr2 = { 1, 3, 2, 3, 1 };
            Console.WriteLine(IsPalindrome(arr2) ? "YES" : "NO");
            Console.WriteLine();
            #endregion

            #region Q3 Demo
            Console.WriteLine("Q3: Reverse Queue");
            Queue<int> q1 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            ReverseQueue(q1);
            Console.WriteLine(string.Join(", ", q1));
            Console.WriteLine();
            #endregion

            #region Q4 Demo
            Console.WriteLine("Q4: Balanced Parentheses");
            string s = "[()]{})";
            Console.WriteLine(IsBalanced(s) ? "Balanced" : "Not Balanced");
            Console.WriteLine();
            #endregion

            #region Q5 Demo
            Console.WriteLine("Q5: Remove Duplicates");
            int[] arr3 = { 1, 2, 2, 3, 4, 4, 5 };
            Console.WriteLine(string.Join(", ", RemoveDuplicates(arr3)));
            Console.WriteLine();
            #endregion

            #region Q6 Demo
            Console.WriteLine("Q6: Remove Odds from ArrayList");
            ArrayList list = new ArrayList { 1, 2, 3, 4, 5, 6 };
            RemoveOdds(list);
            Console.WriteLine(string.Join(", ", list.ToArray()));
            Console.WriteLine();
            #endregion

            #region Q7 Demo
            Console.WriteLine("Q7: Queue with multiple data types");
            Queue<object> mixedQ = new Queue<object>();
            mixedQ.Enqueue(1);
            mixedQ.Enqueue("Apple");
            mixedQ.Enqueue(5.28);
            foreach (var item in mixedQ)
                Console.WriteLine(item);
            Console.WriteLine();
            #endregion

            #region Q8 Demo
            Console.WriteLine("Q8: Search in stack");
            Stack<int> stack = new Stack<int>(new[] { 10, 20, 30, 40, 50 });
            SearchInStack(stack, 30);
            Console.WriteLine();
            #endregion

            #region Q9 Demo
            Console.WriteLine("Q9: Intersection of arrays");
            int[] arrA = { 1, 2, 3, 4, 4 };
            int[] arrB = { 10, 4, 4 };
            Console.WriteLine(string.Join(", ", Intersect(arrA, arrB)));
            Console.WriteLine();
            #endregion

            #region Q10 Demo
            Console.WriteLine("Q10: Subarray sum to target");
            List<int> arr10 = new List<int> { 1, 2, 3, 7, 5 };
            int target = 12;
            var subList = SubarraySum(arr10, target);
            Console.WriteLine(subList != null ? string.Join(", ", subList) : "Not Found");
            Console.WriteLine();
            #endregion

            #region Q11 Demo
            Console.WriteLine("Q11: Reverse first K elements of a queue");
            Queue<int> q11 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            ReverseFirstK(q11, 3);
            Console.WriteLine(string.Join(", ", q11));
            #endregion
        }


        public static int CountGreater(int[] arr, int x) => arr.Count(n => n > x);



        public static bool IsPalindrome(int[] arr)
        {
            int i = 0, j = arr.Length - 1;
            while (i < j)
            {
                if (arr[i] != arr[j]) return false;
                i++; j--;
            }
            return true;
        }



        public static void ReverseQueue(Queue<int> q)
        {
            Stack<int> st = new Stack<int>();
            while (q.Count > 0)
                st.Push(q.Dequeue());
            while (st.Count > 0)
                q.Enqueue(st.Pop());
        }



        public static bool IsBalanced(string s)
        {
            Stack<char> st = new Stack<char>();
            Dictionary<char, char> pairs = new Dictionary<char, char>
            {
                { ')', '(' }, { ']', '[' }, { '}', '{' }
            };

            foreach (char c in s)
            {
                if (pairs.Values.Contains(c))
                    st.Push(c);
                else if (pairs.ContainsKey(c))
                {
                    if (st.Count == 0 || st.Pop() != pairs[c])
                        return false;
                }
            }
            return st.Count == 0;
        }


        public static int[] RemoveDuplicates(int[] arr) => arr.Distinct().ToArray();



        public static void RemoveOdds(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if ((int)list[i] % 2 != 0) list.RemoveAt(i);
        }

        public static void SearchInStack(Stack<int> stack, int target)
        {
            int count = 0;
            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    return;
                }
            }
            Console.WriteLine("Target was not found");
        }



        public static int[] Intersect(int[] nums1, int[] nums2)
        {
            Dictionary<int, int> freq = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int n in nums1)
                freq[n] = freq.ContainsKey(n) ? freq[n] + 1 : 1;

            foreach (int n in nums2)
            {
                if (freq.ContainsKey(n) && freq[n] > 0)
                {
                    result.Add(n);
                    freq[n]--;
                }
            }
            return result.ToArray();
        }



        public static List<int> SubarraySum(List<int> arr, int target)
        {
            int start = 0, sum = 0;
            for (int end = 0; end < arr.Count; end++)
            {
                sum += arr[end];
                while (sum > target)
                    sum -= arr[start++];
                if (sum == target)
                    return arr.GetRange(start, end - start + 1);
            }
            return null;
        }


        public static void ReverseFirstK(Queue<int> q, int k)
        {
            if (k <= 0 || k > q.Count) return;
            Stack<int> st = new Stack<int>();
            for (int i = 0; i < k; i++) st.Push(q.Dequeue());
            while (st.Count > 0) q.Enqueue(st.Pop());
            for (int i = 0; i < q.Count - k; i++)
                q.Enqueue(q.Dequeue());
        }

    }
}
