using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
                        
                double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                              83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                              62, 109, 105, 183, 110 };

                int n = numbers.Length;

                double[] sorted = new double[n];
                for (int i = 0; i < n; i++)
                    sorted[i] = numbers[i];

                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (sorted[j] > sorted[j + 1])
                        {
                            double temp = sorted[j];
                            sorted[j] = sorted[j + 1];
                            sorted[j + 1] = temp;
                        }
                    }
                }

                // (i) Mean
                double sum = 0;
                foreach (double x in numbers)
                    sum += x;

                double mean = sum / n;

                // (ii) Mode
                double mode = numbers[0];
                int maxCount = 0;

                foreach (double x in numbers)
                {
                    int count = 0;
                    foreach (double y in numbers)
                    {
                        if (y == x)
                            count++;
                    }
                    if (count > maxCount)
                    {
                        maxCount = count;
                        mode = x;
                    }
                }

                // (iii) Median
                double median;
                if (n % 2 == 0)
                    median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
                else
                    median = sorted[n / 2];

                // (iv) Variance
                double sumDiff = 0;
                foreach (double x in numbers)
                    sumDiff += (x - mean) * (x - mean);

                double variance = sumDiff / n;

                // (v) P20
                double p20index = (20.0 / 100.0) * n;
                double p20;
                int lo20 = (int)Math.Floor(p20index);
                int hi20 = lo20 + 1;
                double frac20 = p20index - lo20;
                if (frac20 == 0)
                    p20 = sorted[lo20];
                else if (hi20 >= n)
                    p20 = sorted[n - 1];
                else
                    p20 = sorted[lo20] + frac20 * (sorted[hi20] - sorted[lo20]);

                // (vi) P50
                double p50index = (50.0 / 100.0) * n;
                double p50;
                int lo50 = (int)Math.Floor(p50index);
                int hi50 = lo50 + 1;
                double frac50 = p50index - lo50;
                if (frac50 == 0)
                    p50 = sorted[lo50];
                else if (hi50 >= n)
                    p50 = sorted[n - 1];
                else
                    p50 = sorted[lo50] + frac50 * (sorted[hi50] - sorted[lo50]);

                // (vii) Third Quartile Q3
                double q3index = (75.0 / 100.0) * n;
                double q3;
                int lo75 = (int)Math.Floor(q3index);
                int hi75 = lo75 + 1;
                double frac75 = q3index - lo75;
                if (frac75 == 0)
                    q3 = sorted[lo75];
                else if (hi75 >= n)
                    q3 = sorted[n - 1];
                else
                    q3 = sorted[lo75] + frac75 * (sorted[hi75] - sorted[lo75]);

                // (viii) Second Quartile Q2
                double q2 = median;

                // (ix) First Quartile Q1
                double q1index = (25.0 / 100.0) * n;
                double q1;
                int lo25 = (int)Math.Floor(q1index);
                int hi25 = lo25 + 1;
                double frac25 = q1index - lo25;
                if (frac25 == 0)
                    q1 = sorted[lo25];
                else if (hi25 >= n)
                    q1 = sorted[n - 1];
                else
                    q1 = sorted[lo25] + frac25 * (sorted[hi25] - sorted[lo25]);

                // (x) Range
                double range = sorted[n - 1] - sorted[0];

                // (xi) Interquartile Range
                double iqr = q3 - q1;

                // (xii) Standard Deviation
                double stdDev = Math.Sqrt(variance);

                // (xiii) Summation of Deviations
                double sumDeviations = 0;
                foreach (double x in numbers)
                    sumDeviations += x - mean;


                Console.WriteLine("(i)    Mean                 = " + Math.Round(mean, 4));
                Console.WriteLine("(ii)   Mode                 = " + mode);
                Console.WriteLine("(iii)  Median               = " + Math.Round(median, 4));
                Console.WriteLine("(iv)   Variance             = " + Math.
                }
    }
}
