using System;

namespace Buoi04_WinFormBasic2.Models
{
    /// <summary>
    /// Class TinhToan thực hiện các phép toán cơ bản (+, -, *, /) của 2 số
    /// Phục vụ Bài tập mẫu 1 (Trang 1-3 trong tài liệu thực hành)
    /// </summary>
    public class TinhToan
    {
        private float _a;
        private float _b;

        public float a
        {
            get { return _a; }
            set { _a = value; }
        }

        public float b
        {
            get { return _b; }
            set { _b = value; }
        }

        public TinhToan()
        {
            _a = 0;
            _b = 0;
        }

        public TinhToan(float a, float b)
        {
            _a = a;
            _b = b;
        }

        public float Cong()
        {
            return _a + _b;
        }

        public float Tru()
        {
            return _a - _b;
        }

        public float Nhan()
        {
            return _a * _b;
        }

        public float Chia()
        {
            if (Math.Abs(_b) < 1e-9f)
            {
                throw new DivideByZeroException("Phép chia cho 0 không hợp lệ!");
            }
            return _a / _b;
        }
    }
}
