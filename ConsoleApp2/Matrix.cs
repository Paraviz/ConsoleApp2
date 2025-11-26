using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab2
{
    public class Matrix
    {
        private List<List<int>> num;

        public Matrix()
        {
            num = new List<List<int>>();
        }

        public Matrix(List<List<int>> numb)
        {
            this.num = numb;
        }

        // Конструктор для матрицы заданного размера
        public Matrix(int rows, int cols)
        {
            num = new List<List<int>>();
            var random = new Random();
            for (int i = 0; i < rows; i++)
            {
                var row = new List<int>();
                for (int j = 0; j < cols; j++)
                {
                    row.Add(random.Next(-5, 10)); 
                }
                num.Add(row);
            }
        }

        // Индексатор 
        public int this[int row, int col]
        {
            get
            {
                if (num == null || row < 0 || row >= num.Count || col < 0 || col >= num[row].Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона матрицы");
                return num[row][col];
            }
            set
            {
                if (num == null || row < 0 || row >= num.Count || col < 0 || col >= num[row].Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона матрицы");
                num[row][col] = value;
            }
        }

        public static Matrix operator -(Matrix matrix, int number)
        {
            if (matrix.num == null) throw new InvalidOperationException("Матрица не инициализирована");

            List<List<int>> result = new List<List<int>>();

            foreach (var row in matrix.num)
            {
                List<int> newRow = new List<int>();
                foreach (var element in row)
                {
                    newRow.Add(element - number);
                }
                result.Add(newRow);
            }

            return new Matrix(result);
        }

        public static Matrix operator ++(Matrix matrix)
        {
            if (matrix.num == null) throw new InvalidOperationException("Матрица не инициализирована");

            for (int i = 0; i < matrix.num.Count; i++)
            {
                for (int j = 0; j < matrix.num[i].Count; j++)
                {
                    matrix.num[i][j]++;
                }
            }

            return matrix;
        }

        public static bool operator ==(Matrix matrix1, Matrix matrix2)
        {
            if (ReferenceEquals(matrix1, matrix2))
                return true;

            if (matrix1 is null || matrix2 is null)
                return false;

            if (matrix1.num == null || matrix2.num == null)
                return false;

            if (matrix1.num.Count != matrix2.num.Count)
                return false;

            for (int i = 0; i < matrix1.num.Count; i++)
            {
                if (matrix1.num[i].Count != matrix2.num[i].Count)
                    return false;

                for (int j = 0; j < matrix1.num[i].Count; j++)
                {
                    if (Math.Abs(matrix1.num[i][j]) != Math.Abs(matrix2.num[i][j]))
                        return false;
                }
            }

            return true;
        }

        
        public static bool operator !=(Matrix matrix1, Matrix matrix2)
        {
            return !(matrix1 == matrix2);
        }

        // количество нулевых элементов
        public static implicit operator int(Matrix matrix)
        {
            if (matrix.num == null)
                return 0;

            int zeroCount = 0;
            foreach (var row in matrix.num)
            {
                foreach (var element in row)
                {
                    if (element == 0)
                        zeroCount++;
                }
            }

            return zeroCount;
        }

        public override bool Equals(object obj)
        {
            if (obj is Matrix other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return num?.GetHashCode() ?? 0;
        }

        public void Print(string title = "Матрица:")
        {
            Console.WriteLine(title);
            if (num == null || num.Count == 0)
            {
                Console.WriteLine("Матрица пуста");
                return;
            }

            foreach (var row in num)
            {
                Console.WriteLine(string.Join("\t", row));
            }
            Console.WriteLine();
        }

        //  доступа к частям матрици
        public List<List<int>> Num
        {
            get => num;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Массив не может быть null");

                for (int i = 0; i < value.Count; i++)
                {
                    if (value[i] == null)
                        throw new ArgumentException($"Строка с индексом {i} не может быть null");
                }

                this.num = value;
            }
        }

        //  количества строк
        public int Rows => num?.Count ?? 0;

        //  количества столбцов
        public int Cols => num?.Count > 0 ? num[0].Count : 0;
    }

    
}