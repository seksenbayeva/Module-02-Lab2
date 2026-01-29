using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class Kiss
    {
        // избегание ненужного вложения кода
        public void ProcessNumbers(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return;

            foreach (var number in numbers)
            {
                if (number > 0)
                    Console.WriteLine(number);
            }
        }

        // избегание ненужного использования LINQ
        public void PrintPositiveNumbers(int[] numbers)
        {
            if (numbers == null)
                return;

            foreach (var number in numbers)
            {
                if (number > 0)
                    Console.WriteLine(number);
            }
        }

        // избегание избыточного использования исключений
        public int Divide(int a, int b)
        {
            if (b == 0)
                return 0;

            return a / b;
        }
    }
}

