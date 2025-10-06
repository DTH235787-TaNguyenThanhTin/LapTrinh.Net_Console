using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi01_Bai_7
{
    internal class TamGiac
    {
        private int _canh1;
        private int _canh2;
        private int _canh3;

        // Properties
        public int Canh1
        {
            get => _canh1;
            set => _canh1 = value;
        }
        public int Canh2
        {
            get => _canh2;
            set => _canh2 = value;
        }
        public int Canh3
        {
            get => _canh3;
            set => _canh3 = value;
        }
        public int ChuVi => TinhChuVi();
        public float DienTich => TinhDienTich();
        public string LoaiTamGiac => XacDinhLoai();

        // Constructors
        public TamGiac()
        {
            _canh1 = 2;
            _canh2 = 3;
            _canh3 = -5;
        }

        public TamGiac(int a, int b, int c)
        {
            _canh1 = a;
            _canh2 = b;
            _canh3 = c;
        }

        // Methods
        public int TinhChuVi()
        {
            return _canh1 + _canh2 + _canh3;
        }

        public float TinhDienTich()
        {
            if (!HopLe())
                return 0;
            float p = TinhChuVi() / 2.0f;
            return (float)Math.Sqrt(p * (p - _canh1) * (p - _canh2) * (p - _canh3));
        }

        private bool HopLe()
        {
            return _canh1 > 0 && _canh2 > 0 && _canh3 > 0 &&
                   _canh1 + _canh2 > _canh3 &&
                   _canh1 + _canh3 > _canh2 &&
                   _canh2 + _canh3 > _canh1;
        }

        private string XacDinhLoai()
        {
            if (!HopLe())
                return "Không phải tam giác";
            if (_canh1 == _canh2 && _canh2 == _canh3)
                return "Tam giác đều";
            if (_canh1 == _canh2 || _canh1 == _canh3 || _canh2 == _canh3)
                return "Tam giác cân";
            // Kiểm tra tam giác vuông
            int[] arr = new int[] { _canh1, _canh2, _canh3 };
            Array.Sort(arr);
            if (arr[0] * arr[0] + arr[1] * arr[1] == arr[2] * arr[2])
                return "Tam giác vuông";
            return "Tam giác thường";
        }

        public void HienThi()
        {
            Console.WriteLine("Cạnh 1: {0}, Cạnh 2: {1}, Cạnh 3: {2}", _canh1, _canh2, _canh3);
            Console.WriteLine("Chu vi: {0}", ChuVi);
            Console.WriteLine("Diện tích: {0:F2}", DienTich);
            Console.WriteLine("Loại tam giác: {0}", LoaiTamGiac);
        }
    }
}
