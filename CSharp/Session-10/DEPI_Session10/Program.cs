using System.Collections;

namespace DEPI_Session10
{
    internal class Program
    {
        #region 1. Optimise Bubble Sort Method
        static void OptimiseBubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }
        #endregion

        #region 3. ArrayList Method
        static void ReverseArrayList(ArrayList list)
        {
            if (list is null || list.Count <= 0) 
                return;

            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion

        #region 4. List Even Numbers Method
        static List<int> GetEvenNumbers(List<int> nums)
        {
            List<int> evenNum = new List<int>();

            foreach (int num in nums)
            {
                if (num % 2 == 0)
                    evenNum.Add(num);
            }
            return evenNum;
        }
        #endregion

        #region Q6's Method
        static int FirstNonRepeat (string s)
        {
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (char c in s)
            {
                if (counts.ContainsKey(c))
                    counts[c]++;
                else
                    counts[c] = 1;
            }

            for (int i = 0; i < s.Length; i++)
            {
                if (counts[s[i]] == 1)
                    return i;
            }
            return -1;
        }
        #endregion
        static void Main(string[] args)
        {
            #region 1. Optimise Bubble Sort
            //int[] nums = { 5, 1, 4, 2, 8 };
            //OptimiseBubbleSort(nums);

            //foreach (int num in nums)
            //    Console.WriteLine(num);
            #endregion

            #region 3. Reverse ArrayList
            //ArrayList nums = new ArrayList()
            //{
            //    1, 2, 3, 4, 5
            //};

            //ReverseArrayList(nums);

            //foreach(var num in nums)
            //    Console.WriteLine(num);
            #endregion

            #region 4. Even numbers list
            //List<int> nums = new List<int>()
            //{
            //    1, 2, 3, 4, 5, 6, 7, 8
            //};

            //List<int> even = GetEvenNumbers(nums);

            //foreach (int num in even)
            //    Console.WriteLine(even);
            #endregion

            #region 5. FixedSizeList
            //FixedSizeList<int> list = new FixedSizeList<int>(3);

            //list.Add(10);
            //list.Add(20);
            //list.Add(30);

            //Console.WriteLine(list.Get(1));

            //list.Add(40); // exception
            #endregion

            #region 6.
            //Console.WriteLine(FirstNonRepeat("aabb"));
            #endregion
        }
    }
}
