using System;
using System.Collections.Generic;

namespace Statistics
{
    public class Stats
    {
        public double average;
        public double max;
        public double min;
    }

    public class StatsComputer
    {
        public Stats CalculateStatistics(List<float> numbers)
        {
            var stats = new Stats();

            if (numbers == null || numbers.Count == 0)
            {
                stats.average = double.NaN;
                stats.max = double.NaN;
                stats.min = double.NaN;
                return stats;
            }

            double sum = 0;
            float min = numbers[0];
            float max = numbers[0];

            foreach (var number in numbers)
            {
                sum += number;
                if (number < min)
                {
                    min = number;
                }

                if (number > max)
                {
                    max = number;
                }
            }

            stats.average = sum / numbers.Count;
            stats.min = min;
            stats.max = max;
            return stats;
        }
    }
}
