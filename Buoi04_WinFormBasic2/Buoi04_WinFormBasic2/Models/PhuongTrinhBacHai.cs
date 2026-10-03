using System;

namespace Buoi04_WinFormBasic2.Models
{
    /// <summary>
    /// Class PhuongTrinhBacHai hỗ trợ giải phương trình bậc nhất (ax + b = 0)
    /// và phương trình bậc hai (ax^2 + bx + c = 0).
    /// Phục vụ Bài tập tại lớp 1 (Trang 4-5 trong tài liệu thực hành)
    /// </summary>
    public class PhuongTrinhBacHai
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public PhuongTrinhBacHai()
        {
            A = 0;
            B = 0;
            C = 0;
        }

        public PhuongTrinhBacHai(double a, double b, double c = 0)
        {
            A = a;
            B = b;
            C = c;
        }

        /// <summary>
        /// Giải phương trình bậc nhất: a*x + b = 0
        /// </summary>
        public static string GiaiBacNhat(double a, double b)
        {
            const double EPS = 1e-9;
            if (Math.Abs(a) < EPS)
            {
                if (Math.Abs(b) < EPS)
                {
                    return "Phương trình có vô số nghiệm";
                }
                else
                {
                    return "Phương trình vô nghiệm";
                }
            }
            double x = -b / a;
            return $"Phương trình có nghiệm x = {x:F2}";
        }

        /// <summary>
        /// Giải phương trình bậc hai: a*x^2 + b*x + c = 0
        /// </summary>
        public static string GiaiBacHai(double a, double b, double c)
        {
            const double EPS = 1e-9;
            if (Math.Abs(a) < EPS)
            {
                // Khi a = 0, trở về phương trình bậc nhất b*x + c = 0
                return GiaiBacNhat(b, c);
            }

            double delta = b * b - 4 * a * c;
            if (delta < -EPS)
            {
                return "Phương trình vô nghiệm";
            }
            else if (Math.Abs(delta) <= EPS)
            {
                double x = -b / (2 * a);
                return $"Phương trình có nghiệm kép x1 = x2 = {x:F2}";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                return $"Phương trình có 2 nghiệm: x1 = {x1:F2} ; x2 = {x2:F2}";
            }
        }
    }
}
