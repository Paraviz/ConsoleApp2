using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public static class MatrixExtensions
    {
        // сумма целых чисел в строке
        public static int SumIntegersInString(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return 0;

            int sum = 0;
            string currentNumber = "";

            foreach (char c in str)
            {
                if (char.IsDigit(c) || (c == '-' && string.IsNullOrEmpty(currentNumber)))
                {
                    currentNumber += c;
                }
                else if (!string.IsNullOrEmpty(currentNumber))
                {
                    if (int.TryParse(currentNumber, out int number))
                    {
                        sum += number;
                    }
                    currentNumber = "";
                }
            }

            // Обработка последнего числа
            if (!string.IsNullOrEmpty(currentNumber) && int.TryParse(currentNumber, out int lastNumber))
            {
                sum += lastNumber;
            }

            return sum;
        }

        // проверка на квадратность
        public static bool IsSquare(this Matrix matrix)
        {
            if (matrix == null || matrix.Num == null || matrix.Num.Count == 0)
                return false;

            int rows = matrix.Num.Count;
            for (int i = 0; i < rows; i++)
            {
                if (matrix.Num[i] == null || matrix.Num[i].Count != rows)
                    return false;
            }

            return true;
        }
    }
}
