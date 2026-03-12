using System;
namespace PocOnParams
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Sum is: " + Sum(10, 20));
            Console.WriteLine("Sum is: " + Sum(10, 20, 30));
            Console.WriteLine("Sum is: " + Sum(10, 20, 30, 40, 50)); //yes WriteLine uses Params array/
        }

            public static int Sum(params int[] Marks) //params internally works as Arrays.
        {
            int sum = 0;
            for (int i = 0; i < Marks.Length; i++)
            {
                sum = sum + Marks[i];
            }
            return sum;
        }
    }
}
