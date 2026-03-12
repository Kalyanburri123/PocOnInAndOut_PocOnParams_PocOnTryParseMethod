using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PocOnInAndOut
{
    class StudentAnalyzer
    {
        public void AnalyzeStudent(in int[] Marks,out int Highest,out int Lowest,out double Average)
        {
            int Max = int.MinValue;
            int Min = int.MaxValue;
            int Sum = 0;
            for (int i = 0; i < Marks.Length; i++)
            {
                Max=Math.Max(Max, Marks[i]);
                Min = Math.Min(Min, Marks[i]);
                Sum = Sum + Marks[i];
            }
            Highest = Max;
            Lowest = Min;
            Average =(double) Sum / Marks.Length;
        }
    }
}
