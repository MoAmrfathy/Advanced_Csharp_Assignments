using System.Collections;

namespace Advanced_Csharp_Assignments.Assignment01
{
    #region Question 1 - Range<T>
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Min must be <= Max.");
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public double Length()
        {
            return Convert.ToDouble(Max) - Convert.ToDouble(Min);
        }
    }
    #endregion

    #region Question 2 - Reverse ArrayList
    public class ArrayListHelper
    {
        public static void ReverseArrayList(ArrayList list)
        {
            int left = 0, right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
    }
    #endregion

    #region Question 3 - Even Numbers List
    public class ListHelper
    {
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }
            return evens;
        }
    }
    #endregion

    #region Question 4 - FixedSizeList<T>
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count = 0;

        public int Capacity { get; private set; }

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0.");
            Capacity = capacity;
            items = new T[capacity];
        }

        public void Add(T item)
        {
            if (count >= Capacity)
                throw new InvalidOperationException("List is full. Cannot add more elements.");
            items[count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Invalid index.");
            return items[index];
        }

        public int Count => count;
    }
    #endregion

    #region Question 5 - First Non-Repeated Character
    public class StringHelper
    {
        public static int FirstNonRepeatedIndex(string input)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (freq.ContainsKey(c)) freq[c]++;
                else freq[c] = 1;
            }
            for (int i = 0; i < input.Length; i++)
            {
                if (freq[input[i]] == 1)
                    return i;
            }
            return -1;
        }
    }
    #endregion

    #region Demo Program
    class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Demo
            Console.WriteLine("Q1: Range<int> Example:");
            var range = new Range<int>(10, 50);
            Console.WriteLine($"Range: {range.Min} - {range.Max}, Length = {range.Length()}");
            Console.WriteLine($"Is 25 in range? {range.IsInRange(25)}");
            Console.WriteLine($"Is 60 in range? {range.IsInRange(60)}\n");
            #endregion

            #region Q2 Demo
            Console.WriteLine("Q2: Reverse ArrayList Example:");
            ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
            Console.WriteLine("Original: " + string.Join(", ", arr.ToArray()));
            ArrayListHelper.ReverseArrayList(arr);
            Console.WriteLine("Reversed: " + string.Join(", ", arr.ToArray()) + "\n");
            #endregion

            #region Q3 Demo
            Console.WriteLine("Q3: Even Numbers Example:");
            List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6 };
            List<int> evens = ListHelper.GetEvenNumbers(nums);
            Console.WriteLine("Original: " + string.Join(", ", nums));
            Console.WriteLine("Evens: " + string.Join(", ", evens) + "\n");
            #endregion

            #region Q4 Demo
            Console.WriteLine("Q4: FixedSizeList Example:");
            var fixedList = new FixedSizeList<string>(3);
            fixedList.Add("A");
            fixedList.Add("B");
            fixedList.Add("C");
            Console.WriteLine($"Item[1] = {fixedList.Get(1)}");
            Console.WriteLine($"Count = {fixedList.Count}, Capacity = {fixedList.Capacity}\n");
            #endregion

            #region Q5 Demo
            Console.WriteLine("Q5: First Non-Repeated Character Example:");
            string text = "swiss";
            int index = StringHelper.FirstNonRepeatedIndex(text);
            Console.WriteLine($"String: {text}");
            Console.WriteLine($"First non-repeated char index = {index} (char: '{(index != -1 ? text[index] : '-')}' )");
            #endregion
        }
    }
    #endregion
}
