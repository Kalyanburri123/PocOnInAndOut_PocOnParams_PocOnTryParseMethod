using System;
namespace PocOnInAndOut
{
    class Program
    {
        public static void Main(string[] args)
        {
            StudentAnalyzer analyzer = new StudentAnalyzer();
            int[] Marks = { 85, 90, 78, 92, 88 };
            int HighestMarks;
            int LowestMarks;
            double AverageMarks;
            analyzer.AnalyzeStudent(Marks, out HighestMarks, out LowestMarks, out AverageMarks);
            Console.WriteLine("Highest Marks among students are: " + HighestMarks);
            Console.WriteLine("Lowest Marks among students are: " + LowestMarks);
            Console.WriteLine("Average Marks among students are: " + AverageMarks);
        }
    }
}