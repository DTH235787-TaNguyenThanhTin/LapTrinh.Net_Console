using System;
namespace Buoi01_Bai_8;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Nhập hệ số từ bàn phím
        Console.Write("Nhập hệ số a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhập hệ số b: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Nhập hệ số c: ");
        int c = int.Parse(Console.ReadLine());

        PTBacHai pt = new PTBacHai(a, b, c);
        pt.HienThi();
        pt.Giai();
    }
}