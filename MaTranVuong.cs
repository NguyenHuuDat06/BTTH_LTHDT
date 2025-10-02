using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace BTTH3
{
    // Lớp MaTran gốc
    class MaTran
    {
        protected int n, m;
        protected int[,] a;

        public MaTran(int n, int m)
        {
            this.n = n;
            this.m = m;
            a = new int[n, m];
        }

        public void Nhap()
        {
            Console.WriteLine($"Nhập ma trận {n}x{m}:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
        }

        public void Hien()
        {
            Console.WriteLine("Ma trận:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
        }
    }

    // Lớp MaTranVuong kế thừa MaTran
    class MaTranVuong : MaTran
    {
        public MaTranVuong(int n) : base(n, n) { }

        public int getDeterminant(int[,] mat = null, int size = -1)
        {
            if (mat == null) { mat = a; size = n; }
            if (size == 1) return mat[0, 0];
            if (size == 2) return mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0];

            int det = 0;
            for (int col = 0; col < size; col++)
            {
                int[,] minor = new int[size - 1, size - 1];
                for (int i = 1; i < size; i++)
                {
                    int k = 0;
                    for (int j = 0; j < size; j++)
                    {
                        if (j == col) continue;
                        minor[i - 1, k++] = mat[i, j];
                    }
                }
                det += (col % 2 == 0 ? 1 : -1) * mat[0, col] * getDeterminant(minor, size - 1);
            }
            return det;
        }

        public int duongCheoChinh()
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
                sum += a[i, i];
            return sum;
        }

        public int duongCheoPhu()
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
                sum += a[i, n - 1 - i];
            return sum;
        }

        public int duongCheoChinhK(int k)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                int j = i + k;
                if (j >= 0 && j < n)
                    sum += a[i, j];
            }
            return sum;
        }

        public int duongCheoPhuK(int k)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                int j = n - 1 - i + k;
                if (j >= 0 && j < n)
                    sum += a[i, j];
            }
            return sum;
        }
    }
}
