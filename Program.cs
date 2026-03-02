using System.Drawing;
using System.Runtime.InteropServices;

namespace Assignment_5
{
    internal class Program
    {
        enum DayOfWeek
        {
            Saturday,
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
        }
        enum Grades
        {
            A, B, C, D, F
        }
        public static void Add(float number1, float number2)
        {
            Console.WriteLine($"{number1} + {number2} = {number1 + number2}");
        }
        public static void Subtract(float number1, float number2)
        {
            Console.WriteLine($"{number1} - {number2} = {number1 - number2}");
        }

        public static void Multiply(float number1, float number2)
        {
            Console.WriteLine($"{number1} * {number2} = {number1 * number2}");
        }

        public static void Divide(float number1, float number2)
        {
            if (number2 == 0)
            {
                Console.WriteLine("Cannot Divide by zero");
                return;
            }
            Console.WriteLine($"{number1} / {number2} = {number1 / number2}");
        }

        public static double CalculateCircle(double radius, out double circumference)
        {
            circumference = 2 * Math.PI * radius;
            return Math.PI * radius * radius;
        }

        private static Grades GetGrade(int score)
        {
            Grades grade = Grades.F;

            if (score >= 90)
            {

                grade = Grades.A;
            }
            else if (score >= 80)
            {
                grade = Grades.B;
            }
            else if (score >= 70)
            {
                grade = Grades.C;
            }
            else if (score >= 60)
            {
                grade = Grades.D;
            }
            else
            {
                grade = Grades.F;
            }
            return grade;
        }
        public static float CalculateAverage(int[] arr)
        {
            int sum = 0;
            foreach (int i in arr)
            {
                sum += i;
            }
            return sum / arr.Length;
        }

        public static int GetMinMax(int[] arr, out int max)
        {
            int min = arr[0];
            max = 0;
            foreach (int i in arr)
            {
                if (i < min) min = i;
                if (i > max) max = i;
            }

            return min;
        }
        static void Main(string[] args)
        {
            #region Question 1
            //DayOfWeek day;
            //Console.WriteLine("Enter day Number from 1 to 7: ");
            //if (Enum.TryParse<DayOfWeek>(Console.ReadLine(), out day))
            //{
            //    Console.Write(day - 1);
            //    switch (day - 1)
            //    {
            //        case DayOfWeek.Sunday:
            //        case DayOfWeek.Monday:
            //        case DayOfWeek.Tuesday:
            //        case DayOfWeek.Wednesday:
            //        case DayOfWeek.Thursday:
            //            Console.WriteLine(" : Week Day");
            //            break;
            //        case DayOfWeek.Saturday:
            //        case DayOfWeek.Friday:
            //            Console.WriteLine(" : Week End");
            //            break;
            //        default:
            //            Console.WriteLine(" Invalid day");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Input");
            //}
            #endregion

            #region Question 2
            //int size = 0;
            //Console.WriteLine("Enter Array Size: ");
            //if (int.TryParse(Console.ReadLine(), out size))
            //{
            //    int[] arr = new int[size];
            //    int sum = 0;
            //    int max = 0;
            //    int min = 0;
            //    int avg = 0;

            //    for (int i = 0; i < size; i++)
            //    {
            //        Console.WriteLine($"Enter element {i + 1}");

            //        while (!int.TryParse(Console.ReadLine(), out arr[i]))
            //        {
            //            Console.WriteLine($"Enter a valid element {i + 1}");
            //        }
            //    }
            //    max = min = arr[0];
            //    foreach (int i in arr)
            //    {
            //        sum += i;
            //        if (max > i) max = i;
            //        if (min < i) min = i;
            //    }
            //    avg = sum / size;

            //    Console.WriteLine($"Sum: {sum}");
            //    Console.WriteLine($"Average: {avg}");
            //    Console.WriteLine($"Max: {max}");
            //    Console.WriteLine($"Min: {min}");
            //    Console.WriteLine("Array in reverse order: ");
            //    for (int i = arr.Length - 1; i >= 0; i--)
            //        Console.WriteLine(arr[i]);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Input");
            //}
            #endregion

            #region Question 3
            //int[,] studentsSubjects = new int[3, 4];
            //int[] totalGrades = new int[3];
            //int total = 0;
            //for (int i = 0; i < studentsSubjects.GetLength(0); i++)
            //{
            //    for (int j = 0; j < studentsSubjects.GetLength(1); j++)
            //    {
            //        Console.WriteLine($"Enter grade of subject {j + 1} of sturdet {i + 1}");

            //        while (!int.TryParse(Console.ReadLine(), out studentsSubjects[i, j]))
            //            Console.WriteLine("Invalid grade, Try Again: ");
            //        totalGrades[i] += studentsSubjects[i, j];
            //    }
            //    total += totalGrades[i];
            //}
            //for (int i = 0; i < totalGrades.Length; i++)
            //{
            //    Console.WriteLine($"Average grades of student {i + 1} is {totalGrades[i] / 4}");
            //}
            //Console.WriteLine($"Average grade of all class {total / studentsSubjects.Length}");
            #endregion

            #region Question 4
            //float num1, num2;
            //char op;
            //Console.Write("Enter First Number: ");
            //if (float.TryParse(Console.ReadLine(), out num1))
            //{
            //    Console.Write("Enter Second Number: ");
            //    if (float.TryParse(Console.ReadLine(), out num2))
            //    {
            //        Console.Write("Operation: ");
            //        op = (char)Console.Read();

            //        switch (op)
            //        {
            //            case '+':
            //                add(num1, num2);
            //                break;
            //            case '-':
            //                subtract(num1, num2);
            //                break;
            //            case '*':
            //                multiply(num1, num2);
            //                break;
            //            case '/':
            //                divide(num1, num2);
            //                break;
            //            default:
            //                Console.WriteLine("Invalid Operator");
            //                break;
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid Number");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid number");
            //}
            #endregion

            #region Question 5
            //double radius = 10;
            //double circumference = 0;
            //double area = 0;

            //area = CalculateCircle(radius, out circumference);
            //Console.WriteLine($"Area: {area}, Circumference: {circumference}");
            #endregion

            #region Question 6
            int[] grades5 = new int[5];
            string? inp;
            int max = 0;
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter Score of student {i + 1} : ");
                inp = Console.ReadLine();
                while (!int.TryParse(inp, out grades5[i]) || grades5[i] < 0 || grades5[i] > 100)
                {
                    Console.WriteLine($"Enter a valid score of student {i + 1}");
                    inp = Console.ReadLine();
                }

            }
            Console.WriteLine("-------Report-------");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Student {i + 1} : {grades5[i]} -> Grade: {GetGrade(grades5[i])}");
            }

            Console.WriteLine($"Average: {CalculateAverage(grades5)}");
            Console.WriteLine($"Minimum Score: {GetMinMax(grades5, out max)}");
            Console.WriteLine($"Highest Score: {max}");
            #endregion

        }
    }
}
