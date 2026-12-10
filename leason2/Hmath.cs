using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace leason2
{
    internal sealed class Hmath:leason1.mmath
    {
        void test()
        {
            Factorial(7);
            Max([1, 54, 243, 21, 231]);
            Min([2030, 36, 23, -111, 2346, -123]);
            Sum([1, 665]);
        }
    }
}
