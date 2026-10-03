using System;
using System.Collections.Generic;
using System.Linq;

namespace Buoi04_WinFormBasic2.Models
{
    /// <summary>
    /// Model quản lý hóa đơn quán Cafe Sinh Viên
    /// Phục vụ Bài tập nâng cao (Trang 7-8 trong tài liệu thực hành)
    /// </summary>
    public class HoaDonCafe
    {
        public string TenKhachHang { get; set; } = string.Empty;
        public int SoKhachHang { get; set; } = 1;
        public bool IsSinhVien { get; set; } = false;

        public string TenNuocUong { get; set; } = string.Empty;
        public decimal GiaNuocUong { get; set; } = 0;

        public List<(string Ten, decimal Gia)> DanhSachThucAn { get; } = new();

        public decimal TongTienThucAn => DanhSachThucAn.Sum(x => x.Gia);

        public decimal TongTienChuaGiam => GiaNuocUong + TongTienThucAn;

        public decimal PhanTramGiamGia => IsSinhVien ? 0.20m : 0.0m;

        public decimal TienGiamGia => TongTienChuaGiam * PhanTramGiamGia;

        public decimal ThanhTien => TongTienChuaGiam - TienGiamGia;

        public static readonly Dictionary<string, decimal> BangGiaNuoc = new()
        {
            { "Cafe đen", 20000m },
            { "Cafe đá", 25000m },
            { "Cafe sữa", 25000m },
            { "Cafe sữa đá", 30000m },
            { "Cafe kem", 35000m }
        };

        public static readonly Dictionary<string, decimal> BangGiaThucAn = new()
        {
            { "Bánh mỳ trứng", 15000m },
            { "Bánh mỳ cá", 15000m },
            { "Mỳ tôm trứng", 20000m },
            { "Mỳ xào bò", 30000m },
            { "Mỳ cay", 50000m }
        };

        public string TaoChiTietHoaDon()
        {
            var lines = new List<string>
            {
                "=== CHI TIẾT THANH TOÁN CAFE ===",
                $"Khách hàng: {TenKhachHang}",
                $"Số khách: {SoKhachHang}",
                $"Đối tượng: {(IsSinhVien ? "Sinh Viên (Giảm 20%)" : "Khách thường")}",
                $"Nước uống: {(string.IsNullOrEmpty(TenNuocUong) ? "Không chọn" : $"{TenNuocUong} ({GiaNuocUong:N0} đ)")}",
                $"Thức ăn ({DanhSachThucAn.Count} món):"
            };

            foreach (var item in DanhSachThucAn)
            {
                lines.Add($"  + {item.Ten}: {item.Gia:N0} đ");
            }

            lines.Add($"Tổng tiền gốc: {TongTienChuaGiam:N0} đ");
            if (IsSinhVien)
            {
                lines.Add($"Tiền giảm giá (20%): -{TienGiamGia:N0} đ");
            }
            lines.Add($"---------------------------------");
            lines.Add($"TỔNG THANH TOÁN: {ThanhTien:N0} đ");

            return string.Join(Environment.NewLine, lines);
        }
    }
}
