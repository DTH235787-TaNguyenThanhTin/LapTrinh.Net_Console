using System;

namespace Buoi01_Bai_4
{
    internal class MangSoNguyen
    {
        public MangSoNguyen()
        {
        }

        internal void InMang(int[] a)
        {
            foreach (var item in a)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        internal void NhapMang(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write($"Nhập phần tử thứ {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out a[i]))
                {
                    Console.Write("Giá trị không hợp lệ. Nhập lại: ");
                }
            }
        }

        internal int NhapSoDuong()
        {
            int n;
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input, out n) && n > 0)
                {
                    return n;
                }
                Console.Write("Vui lòng nhập một số nguyên dương: ");
            }
        }

        internal void SapXepTangDan(int[] a)
        {
            Array.Sort(a);
        }

        internal int TimSoLonNhat(int[] a)
        {
            if (a == null || a.Length == 0)
                throw new ArgumentException("Mảng không hợp lệ.");
            int max = a[0];
            foreach (var item in a)
            {
                if (item > max)
                    max = item;
            }
            return max;
        }

        internal int TimSoNhoNhat(int[] a)
        {
            if (a == null || a.Length == 0)
                throw new ArgumentException("Mảng không hợp lệ.");
            int min = a[0];
            foreach (var item in a)
            {
                if (item < min)
                    min = item;
            }
            return min;
        }

        internal int TinhTong(int[] a)
        {
            int sum = 0;
            foreach (var item in a)
            {
                sum += item;
            }
            return sum;
        }
    }
}