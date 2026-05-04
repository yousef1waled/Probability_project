using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Given data
        List<double> data = new List<double>()
        {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        data.Sort();

        int n = data.Count;

        Console.WriteLine("Sorted Data:");
        foreach (double num in data)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n");

        // Mean
        double mean = data.Average();

        // Median
        double median = GetMedian(data);

        // Mode
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First();

        // Variance
        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;

        // Standard Deviation
        double stdDeviation = Math.Sqrt(variance);

        // Percentiles
        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50);

        // Quartiles
        double q1 = GetPercentile(data, 25);
        double q2 = GetPercentile(data, 50);
        double q3 = GetPercentile(data, 75);

        // Range
        double range = data.Max() - data.Min();

        // Interquartile Range
        double iqr = q3 - q1;

        // Sum of Deviations
        double sumDeviations = data.Sum(x => (x - mean));

        // Display Results
        Console.WriteLine("STATISTICS");
        Console.WriteLine("---------------------------");
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode.Key);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("P20 = " + p20);
        Console.WriteLine("P50 = " + p50);
        Console.WriteLine("First Quartile (Q1) = " + q1);
        Console.WriteLine("Second Quartile (Q2) = " + q2);
        Console.WriteLine("Third Quartile (Q3) = " + q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("Interquartile Range = " + iqr);
        Console.WriteLine("Standard Deviation = " + stdDeviation);
        Console.WriteLine("Summation of Deviations = " + sumDeviations);

        // Outlier Detection
        Console.WriteLine("\nOUTLIER CHECK");
        Console.WriteLine("---------------------------");

        double lowerBound = q1 - (1.5 * iqr);
        double upperBound = q3 + (1.5 * iqr);

        foreach (double num in data)
        {
            if (num < lowerBound || num > upperBound)
            {
                Console.WriteLine(num + " is an OUTLIER");
            }
            else
            {
                Console.WriteLine(num + " is NOT an outlier");
            }
        }
    }

    // Function to calculate median
    static double GetMedian(List<double> data)
    {
        int n = data.Count;

        if (n % 2 == 0)
        {
            return (data[n / 2 - 1] + data[n / 2]) / 2.0;
        }
        else
        {
            return data[n / 2];
        }
    }

    // Function to calculate percentile
    static double GetPercentile(List<double> sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Count + 1);

        int index = (int)position;
        double fraction = position - index;

        if (index <= 0)
            return sortedData[0];

        if (index >= sortedData.Count)
            return sortedData[sortedData.Count - 1];

        return sortedData[index - 1] +
               fraction * (sortedData[index] - sortedData[index - 1]);
    }
}