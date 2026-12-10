using System;
using System.Collections.Generic;
using System.Text;

namespace leason1
{
    public class math
    {
        public double Sum(double[] numbers)
        {
            var result = 0.0;
            foreach (var elm in numbers)
            {
                result += elm;
            }
            return result;
        }

        public double Max(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm > result)
                    result = elm;
            return result;
        }

        public double Min(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm < result)
                    result += elm;
            return result;
        }
        public double Factorial(int number)
        {
            int result = 1;

            for (int i = number; i > 1; i--)

                result = 1;

            return result;
        }
    }
}
