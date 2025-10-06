using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi01_Bai_8
{
    internal class PTBacHai
    {
        public int Soa { get; set; }
        public int Sob { get; set; }
        public int Soc { get; set; }

        // Constructors
        public PTBacHai()
        {
            Soa = 0;
            Sob = 0;
            Soc = 0;
        }

        public PTBacHai(int a, int b, int c)
        {
            Soa = a;
            Sob = b;
            Soc = c;
        }

        // Solve quadratic equation
        public void Giai()
        {
            if (Soa == 0)
            {
                if (Sob == 0)
                {
                    if (Soc == 0)
                        Console.WriteLine("Phương trình vô số nghiệm.");
                    else
                        Console.WriteLine("Phương trình vô nghiệm.");
                }
                else
                {
                    double x = -1.0 * Soc / Sob;
                    Console.WriteLine($"Phương trình có một nghiệm: x = {x}");
                }
                return;
            }

            double delta = Sob * Sob - 4 * Soa * Soc;
            if (delta < 0)
            {
                Console.WriteLine("Phương trình vô nghiệm.");
            }
            else if (delta == 0)
            {
                double x = -1.0 * Sob / (2 * Soa);
                Console.WriteLine($"Phương trình có nghiệm kép: x = {x}");
            }
            else
            {
                double x1 = (-Sob + Math.Sqrt(delta)) / (2 * Soa);
                double x2 = (-Sob - Math.Sqrt(delta)) / (2 * Soa);
                Console.WriteLine($"Phương trình có 2 nghiệm phân biệt: x1 = {x1}, x2 = {x2}");
            }
        }

        // Display equation
        public void HienThi()
        {
            Console.WriteLine($"Phương trình: {Soa}x^2 + {Sob}x + {Soc} = 0");
        }
    }
}
