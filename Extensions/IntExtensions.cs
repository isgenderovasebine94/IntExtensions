using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject.Extensions
{
    public static class IntExtensions
    {
        public static int Sum(this int num,  int power)
        {
            int result = 1;

            for (int i = 0; i < power; i++)
            {
                result *= num;
            }

            return result;
        }
    }
}
