using System;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ РАБОТЫ МАТРИЦ ===");

            var matrix1 = new Matrix(new List<List<int>>
            {
                new List<int> { 1, 2, 3 },
                new List<int> { 4, 0, 6 },
                new List<int> { 7, 8, -9 }
            });

            var matrix2 = new Matrix(new List<List<int>>
            {
                new List<int> { -1, 2, -3 },
                new List<int> { 4, 0, 6 },
                new List<int> { 7, -8, 9 }
            });

            var squareMatrix = new Matrix(new List<List<int>>
            {
                new List<int> { 1, 2 },
                new List<int> { 3, 4 }
            });

            var nonSquareMatrix = new Matrix(new List<List<int>>
            {
                new List<int> { 1, 2, 3 },
                new List<int> { 4, 5, 6 }
            });

            Console.WriteLine("1. Демонстрация операторов:");

            matrix1.Print("Матрица 1:");
            matrix2.Print("Матрица 2:");

            
            var subtracted = matrix1 - 2;
            subtracted.Print("Матрица 1 - 2:");

            
            matrix1++;
            matrix1.Print("Матрица 1 после инкремента (++):");

            
            Console.WriteLine($"Матрица 1 != Матрица 2 (по модулю): {matrix1 != matrix2}");

            // Неявное преобразование в int
            int zeroCount = matrix1;
            Console.WriteLine($"Количество нулевых элементов в матрице 1: {zeroCount}");
            Console.WriteLine();

            
            Console.WriteLine("2. Демонстрация методов расширения:");

            // Метод расширения string
            string testString = "В строке есть числа 10, -5, 3 и 7";
            int sumInString = testString.SumIntegersInString();
            Console.WriteLine($"Строка: \"{testString}\"");
            Console.WriteLine($"Сумма целых чисел в строке: {sumInString}");
            Console.WriteLine();

            // Метод расширения 
            Console.WriteLine($"Квадратная матрица является квадратной: {squareMatrix.IsSquare()}");
            squareMatrix.Print("Квадратная матрица:");

            Console.WriteLine($"Не квадратная матрица является квадратной: {nonSquareMatrix.IsSquare()}");
            nonSquareMatrix.Print("Не квадратная матрица:");

            // индексатор
            Console.WriteLine("Демонстрация индексатора:");
            Console.WriteLine($"matrix1[0,0] = {matrix1[0, 0]}");
            Console.WriteLine($"matrix1[1,1] = {matrix1[1, 1]}");

            matrix1[2, 2] = 100;
            Console.WriteLine("После изменения matrix1[2,2] = 100:");
            matrix1.Print("Матрица 1:");

            
            var randomMatrix = new Matrix(3, 3);
            randomMatrix.Print("Случайная матрица 3x3:");

            //квадратность 
            Console.WriteLine($"Случайная матрица является квадратной: {randomMatrix.IsSquare()}");
            
            
            string emptyString = "";
            Console.WriteLine($"Сумма чисел в пустой строке: {emptyString.SumIntegersInString()}");

            //без чисел
            string noNumbers = "Hell World";
            Console.WriteLine($"Сумма чисел в строке без чисел: {noNumbers.SumIntegersInString()}");
            
        }
    }
}

