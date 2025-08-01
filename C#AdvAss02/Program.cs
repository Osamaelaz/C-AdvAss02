using System;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Collections;

namespace C_AdvAss02
{
    internal class Program
    {
        public static int GetValidInteger(string prompt, bool mustBePositive = true)
        {
            int number;
            while (true)
            {
                Console.WriteLine(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty or whitespace. Try again.");
                    continue;
                }

                if (int.TryParse(input, out number))
                {
                    if (mustBePositive && number <= 0)
                    {
                        Console.WriteLine("Number must be positive. Try again.");
                        continue;
                    }
                    return number;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer.");
                }
            }
        }
        public static Queue<int> ReverseQueueElementsUsingStack(Queue<int> Queue, int count)
        {
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < count; i++) stack.Push(Queue.Dequeue());
            for (int i = 0; i < count; i++) Queue.Enqueue(stack.Pop());
            return Queue;
        }
        public static bool AreParied(char open, char close) => (open, close) switch
        {
            ('{', '}') => true,
            ('[', ']') => true,
            ('(', ')') => true,
            _ => false
        };
        public static bool ArepPrenthesesed(string? exp)
        {
            if (string.IsNullOrEmpty(exp)) return true;
            Stack<char> stack = new Stack<char>();
            for (int i = 0; i < exp.Length; i++)
            {
                if (exp[i] == '{' || exp[i] == '[' || exp[i] == '(') stack.Push(exp[i]);
                else if (exp[i] == '}' || exp[i] == ']' || exp[i] == ')')
                {
                    if (stack.Count == 0 || !AreParied(stack.Peek(), exp[i]))
                    {
                        return false;
                    }
                    stack.Pop();
                }
            }
            return stack.Count == 0;
        }
        public static List<int> RemoveDuplicatesNums(List<int> numbers)
        {
            List<int> result = new List<int>();

            foreach (int num in numbers)
            {
                if (!result.Contains(num))
                {
                    result.Add(num);
                }
            }
            return result;
        }
        public static void RemoveOddNums(List<int> Nums)
        {
            Nums.RemoveAll(i => i % 2 != 0);
        }
        public static void CountCheckedNumber(int[] arr, int target)
        {
            int count = 0;
            Stack<int> stack = new Stack<int>(arr);
            while (stack.Count > 0)
            {
                int current = stack.Pop();
                count++;
                if (current == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}"); return;
                }
            }
            Console.WriteLine("Target was not found");
        }
        static void Main(string[] args)
        {
          #region 1. Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //int Size = 0, NumOfQuery = 0;
            //List<int> Numbers = new List<int>();
            //List<int> Queries = new List<int>();
            //List<int> Result = new List<int>();

            //try
            //{
            //    Size = GetValidInteger("Enter the size of the array (positive integer):", true);
            //    NumOfQuery = GetValidInteger("Enter the number of queries (positive integer):", true);

            //    Console.WriteLine($"Enter {Size} elements of the array (can be negative or positive):");
            //    for (int i = 0; i < Size; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        Numbers.Add(element);
            //    }

            //    Console.WriteLine($"Enter {NumOfQuery} query values (can be negative or positive):");
            //    for (int i = 0; i < NumOfQuery; i++)
            //    {
            //        int query = GetValidInteger($"Enter query {i + 1}:", false);
            //        Queries.Add(query);
            //    }

            //    foreach (var query in Queries)
            //    {
            //        int count = 0;
            //        foreach (var num in Numbers)
            //        {
            //            if (num > query)
            //                count++;
            //        }
            //        Result.Add(count);
            //    }

            //    // Print results
            //    Console.WriteLine("---------- Result ----------");
            //    foreach (var res in Result)
            //    {
            //        Console.WriteLine(res);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected error: {ex.Message}");
            //}
            #endregion
            #region 2. Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //try
            //{
            //    int size = GetValidInteger("Enter the size of the array:", true);
            //    List<int> Numbers = new List<int>(size);
            //    Console.WriteLine($"Enter {size} elements (can be negative or positive):");
            //    for (int i = 0; i < size; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        Numbers.Add(element);
            //    }
            //    bool isPalindrome = true;
            //    for (int i = 0; i < size / 2; i++)
            //    {
            //        if (Numbers[i] != Numbers[size - i - 1])
            //        {
            //            isPalindrome = false;
            //            break;
            //        }
            //    }

            //    Console.WriteLine("--====== Result ======--");
            //    Console.WriteLine(isPalindrome ? "Yes" : "No");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected Error: {ex.Message}");
            //}
            #endregion

            #region 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> Queue = new Queue<int>();
            //Queue.Enqueue(1);
            //Queue.Enqueue(2);
            //Queue.Enqueue(3);

            //Queue<int> ReversedQueue = ReverseQueueElementsUsingStack(Queue,Queue.Count);
            //foreach (var item in ReversedQueue)
            //{
            //    Console.WriteLine(item);   
            //}
            #endregion
          #region 4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //string exp = "[()]{{}";
            //Console.WriteLine(ArepPrenthesesed(exp)?"Balanced":"Not Balanced");
            #endregion
            #region 5. Given an array, implement a function to remove duplicate elements from an array.
            //List<int> Numbers = new List<int> { 0,1,2,2,8,1,3,9,5,7,3 };
            //List<int> Result = new List<int>();
            //Result=RemoveDuplicatesNums(Numbers);
            //foreach (var Num in Result)
            //{
            //    Console.WriteLine(Num);
            //}
            #endregion

            #region 6. Given an array list , implement a function to remove all odd numbers from it.
            //List<int> Numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            //RemoveOddNums(Numbers);
            //foreach (var Num in Numbers)
            //{
            //    Console.WriteLine(Num);
            //}
            #endregion

            #region 7. Implement a queue that can hold different data types. And insert the following data: 
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);   
            //}

            #endregion
          #region 8. Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //int[] series = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //try
            //{
            //    int target = GetValidInteger("Enter target number:", false);
            //    CountCheckedNumber(series, target);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected Error: {ex.Message}");
            //}
            #endregion
          #region 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays
            //try
            //{
            //    int size01 = GetValidInteger("Enter the size of the first array:", true);
            //    int size02 = GetValidInteger("Enter the size of the second array:", true);

            //    List<int> firstArray = new List<int>(size01);
            //    Console.WriteLine($"Enter {size01} elements for the first array:");
            //    for (int i = 0; i < size01; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        firstArray.Add(element);
            //    }

            //    List<int> secondArray = new List<int>(size02);
            //    Console.WriteLine($"Enter {size02} elements for the second array:");
            //    for (int i = 0; i < size02; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        secondArray.Add(element);
            //    }

            //    List<int> Result = new List<int>();
            //    foreach (var i in firstArray)
            //    {
            //        foreach (var j in secondArray)
            //        {
            //            if (i == j && !Result.Contains(i))
            //                Result.Add(i);
            //        }
            //    }

            //    Console.WriteLine("--======= Intersection Numbers =======--");
            //    Console.WriteLine(Result.Count > 0 ? $"[{string.Join(", ", Result)}]" : "No intersection found.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected Error: {ex.Message}");
            //}
            #endregion
          #region 10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.

            //try
            //{
            //    int size = GetValidInteger("Enter the size of the array:", true);

            //    ArrayList numbers = new ArrayList(size);
            //    Console.WriteLine($"Enter {size} elements :");
            //    for (int i = 0; i < size; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        numbers.Add(element);
            //    }

            //    int target = GetValidInteger("Enter the target sum:", false);

            //    bool found = false;
            //    for (int start = 0; start < numbers.Count; start++)
            //    {
            //        int sum = 0;
            //        for (int end = start; end < numbers.Count; end++)
            //        {
            //            sum += (int)numbers[end]!; 
            //            if (sum == target)
            //            {
            //                Console.Write("[");
            //                for (int i = start; i <= end; i++)
            //                {
            //                    Console.Write(numbers[i] + (i < end ? ", " : ""));
            //                }
            //                Console.WriteLine("]");
            //                found = true;
            //                break;
            //            }
            //        }
            //        if (found) break;
            //    }

            //    if (!found)
            //    {
            //        Console.WriteLine($"No contiguous sub-list found with sum = {target}");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected Error: {ex.Message}");
            //}
            #endregion
          #region 11. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order 
            //try
            //{
            //    int size = GetValidInteger("Enter the size of the list:", true);

            //    List<int> elements = new List<int>(size);
            //    Console.WriteLine($"Enter {size} elements for the list (can be negative or positive):");
            //    for (int i = 0; i < size; i++)
            //    {
            //        int element = GetValidInteger($"Enter element {i + 1}:", false);
            //        elements.Add(element);
            //    }

            //    int k;
            //    while (true)
            //    {
            //        k = GetValidInteger("Enter K (number of elements to reverse from start):", true);
            //        if (k > elements.Count)
            //        {
            //            Console.WriteLine($"K cannot be greater than the number of elements ({elements.Count}). Try again.");
            //            continue;
            //        }
            //        break;
            //    }

            //    Stack<int> stack = new Stack<int>(k);
            //    Queue<int> queue = new Queue<int>(elements.Count);

            //    for (int i = 0; i < k; i++)
            //    {
            //        stack.Push(elements[i]);
            //    }
            //    while (stack.Count > 0)
            //    {
            //        queue.Enqueue(stack.Pop());
            //    }
            //    for (int i = k; i < elements.Count; i++)
            //    {
            //        queue.Enqueue(elements[i]);
            //    }

            //    Console.WriteLine("--====== Result After Reversing K Elements ======--");
            //    Console.WriteLine("[" + string.Join(", ", queue) + "]");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected Error: {ex.Message}");
            //}

            #endregion
        }
    }
}
