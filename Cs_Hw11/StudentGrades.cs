using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cs_Hw11
{
    public class StudentGrades
    {
        public string Name { get; set; }
        public int[] Grades { get; set; }

        public StudentGrades(string name, int[] grades)
        {
            Name = name;
            Grades = grades;
        }
    }
    public static class StudentExtensions
    {
        public static StudentGrades BestStudent(this StudentGrades[] students)
        {
            StudentGrades best = students[0];
            double bestAvg = Average(best.Grades);

            foreach (var s in students)
            {
                double avg = Average(s.Grades);

                if (avg > bestAvg)
                {
                    best = s;
                    bestAvg = avg;
                }
            }

            return best;
        }

        private static double Average(int[] arr)
        {
            int sum = 0;

            foreach (var x in arr)
                sum += x;

            return (double)sum / arr.Length;
        }
    }
}
