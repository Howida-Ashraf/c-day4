using System;

namespace demo4
{
    internal class Program
    {
        /*
        enum DayOfWeek
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }*/
        /*class Person
        {
            public string Name;
            public Person(string name) { Name = name; }
        }*/

        /*
        enum DayOfWeek
        {
            Monday = 1, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
        }
        */
        static void Main(string[] args)
        {
            /*
            //problem 1
            int[] arr1 = new int[3];
            int[] arr2 = { 10, 20, 30 };
            int[] arr3 = new[] { 1, 2, 3 };

            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = i * 5;
                Console.WriteLine(arr1[i]);
            }

            try
            {
                Console.WriteLine(arr1[5]);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            */
            /*
            //problem2
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = arr1;

            arr2[0] = 99;
            Console.WriteLine(arr1[0]);

            int[] arr3 = (int[])arr1.Clone();
            arr3[0] = 100;
            Console.WriteLine(arr1[0]);
            Console.WriteLine(arr3[0]);
            */

            /*
            //problem 3
            Console.Write("Enter day number (1 to 7): ");
            int input = int.Parse(Console.ReadLine());

            if (input >= 1 && input <= 7)
            {
                DayOfWeek day = (DayOfWeek)input;
                Console.WriteLine("Day: " + day);
            }
            else
            {
                Console.WriteLine("Invalid day number.");
            }

*/
            /*
            //problem 4

            int[][] jagged = new int[3][];
            jagged[0] = new int[] { 1, 2 };
            jagged[1] = new int[] { 3, 4, 5 };
            jagged[2] = new int[] { 6 };

            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    Console.Write(jagged[i][j] + " ");
                }
                Console.WriteLine();
            }*/

            /*
            //problem 5


            static void Main()
            {
                Student[] students = new Student[3];
                students[0] = new Student("Ali");
                students[1] = new Student("Sara");
                students[2] = new Student("Omar");

                foreach (Student s in students)
                {
                    s.Print();
                }
            */

            /*
            //problem 6
            int[] arr = { 3, 6, 1, 8, 4 };

            // O(n) linear search
            int search = 8;
            bool found = false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == search)
                {
                    found = true;
                    break;
                }
            }
            Console.WriteLine(found ? "Found" : "Not Found");

            // O(n^2) nested loops
            Console.WriteLine("Pairs:");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length; j++)
                {
                    Console.Write("(" + arr[i] + "," + arr[j] + ") ");
                }
                Console.WriteLine();
            }
            */
            /*

            //   problem 7
            int age = 25; // Stored on stack
            Person p = new Person("Ahmed"); // Object on heap
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Name: " + p.Name);


            */
            /*

            //problem 8
            Console.Write("Enter month number (1-12): ");
            int month = int.Parse(Console.ReadLine());

            if (month == 1) Console.WriteLine("January");
            else if (month == 2) Console.WriteLine("February");
            else Console.WriteLine("Other month");

            switch (month)
            {
                case 1: Console.WriteLine("January"); break;
                case 2: Console.WriteLine("February"); break;
                default: Console.WriteLine("Other month"); break;
            }
            */
            /*

            //problem 9
            int[] nums = { 4, 1, 3, 2, 4 };

            Array.Sort(nums);
            Console.WriteLine(string.Join(",", nums));

            Console.WriteLine(Array.IndexOf(nums, 4));
            Console.WriteLine(Array.LastIndexOf(nums, 4));
            */

            //problem 9
            /*
            int[] arr = { 1, 2, 3, 4 };

            int sum1 = 0;
            for (int i = 0; i < arr.Length; i++)
                sum1 += arr[i];
            Console.WriteLine(sum1);

            int sum2 = 0;
            foreach (int num in arr)
                sum2 += num;
            Console.WriteLine(sum2);
            
             
             */
            /*
            //problem 11
            Console.Write("Enter day number (1-7): ");
            int input = int.Parse(Console.ReadLine());

            if (input >= 1 && input <= 7)
            {
                DayOfWeek day = (DayOfWeek)input;
                Console.WriteLine("Day: " + day);
            }
            else
            {
                Console.WriteLine("Invalid day number!");
            }

            */
        }
    }
}
