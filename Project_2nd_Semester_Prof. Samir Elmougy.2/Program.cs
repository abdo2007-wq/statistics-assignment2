using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_2nd_Semester_Prof.Samir_Elmougy._2

{
    class OutlierDetector
    {
        private int[] data;

        public OutlierDetector(int[] numbers)
        {
            data = new int[numbers.Length];

            for (int i = 0; i < numbers.Length; i++)
                data[i] = numbers[i];

            Sort();
        }

        private void Sort()
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public double GetQ1()
        {
            return data[(int)(0.25 * data.Length)];
        }

        public double GetQ3()
        {
            return data[(int)(0.75 * data.Length)];
        }

        public void CheckOutliers()
        {
            double q1 = GetQ1();
            double q3 = GetQ3();
            double iqr = q3 - q1;

            double lower = q1 - 1.5 * iqr;
            double upper = q3 + 1.5 * iqr;

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < lower || data[i] > upper)
                {
                    Console.WriteLine(data[i] + " is outlier");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = {
                115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                62, 109, 105, 183, 110
            };

            OutlierDetector o = new OutlierDetector(numbers);
            o.CheckOutliers();
        }
    }
}


