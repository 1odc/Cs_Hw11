using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cs_Hw11
{
    public class DayTemperature
    {
        public int Min { get; set; }
        public int Max { get; set; }

        public DayTemperature(int min, int max)
        {
            Min = min;
            Max = max;
        }
    }
    public static class TemperatureExtensions
    {
        public static DayTemperature BestTemperatureDay(this DayTemperature[] days)
        {
            DayTemperature best = days[0];
            int bestDiff = best.Max - best.Min;

            for (int i = 1; i < days.Length; i++)
            {
                int diff = days[i].Max - days[i].Min;

                if (diff > bestDiff)
                {
                    bestDiff = diff;
                    best = days[i];
                }
            }

            return best;
        }
    }
}
