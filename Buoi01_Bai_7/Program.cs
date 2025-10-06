
using System;
namespace Buoi01_Bai_7;// Đảm bảo sử dụng đúng namespace chứa TamGiac

class Program
{
    static void Main(string[] args)
    {
        // Test mặc định
        TamGiac tg1 = new TamGiac();
        Console.WriteLine("Tam giác mặc định:");
        tg1.HienThi();

        // Test nhập tay
        Console.WriteLine("\nNhập 3 cạnh tam giác:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        TamGiac tg2 = new TamGiac(a, b, c);
        tg2.HienThi();
    }
}
}