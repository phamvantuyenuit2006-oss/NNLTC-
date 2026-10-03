using System;
using System.Collections.Generic;

namespace Buoi04_WinFormBasic2.Models
{
    /// <summary>
    /// Model quản lý hóa đơn trả phòng Khách sạn Thanh Thanh
    /// Phục vụ Bài tập về nhà (Trang 8-9 trong tài liệu thực hành)
    /// </summary>
    public class HoaDonKhachSan
    {
        public string HoTen { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public int SoNgayO { get; set; } = 1;

        public string LoaiPhong { get; set; } = "Phòng đơn";
        public decimal DonGiaPhong { get; set; } = 300000m;

        // Tiện nghi (mỗi tiện nghi +10.000đ)
        public bool HasTivi { get; set; } = false;
        public bool HasInternet { get; set; } = false;
        public bool HasMayNuocNong { get; set; } = false;

        // Dịch vụ
        public bool HasKaraoke { get; set; } = false; // 50.000đ / lần
        public bool HasAnSang { get; set; } = false;  // 15.000đ / 1 ngày * SoNgayO

        public const decimal GIA_PHONG_DON = 300000m;
        public const decimal GIA_PHONG_DOI = 350000m;
        public const decimal GIA_PHONG_BA = 400000m;

        public const decimal GIA_TIEN_NGHI_MOI_LOAI = 10000m;
        public const decimal GIA_KARAOKE = 50000m;
        public const decimal GIA_AN_SANG_NGAY = 15000m;

        public decimal TienPhong => DonGiaPhong * SoNgayO;

        public decimal TienTienNghi
        {
            get
            {
                int count = 0;
                if (HasTivi) count++;
                if (HasInternet) count++;
                if (HasMayNuocNong) count++;
                return count * GIA_TIEN_NGHI_MOI_LOAI;
            }
        }

        public decimal TienDichVu
        {
            get
            {
                decimal total = 0;
                if (HasKaraoke) total += GIA_KARAOKE;
                if (HasAnSang) total += GIA_AN_SANG_NGAY * SoNgayO;
                return total;
            }
        }

        public decimal ThanhTien => TienPhong + TienTienNghi + TienDichVu;

        public string TaoChiTiet()
        {
            var lines = new List<string>
            {
                "=== HÓA ĐƠN TRẢ PHÒNG KHÁCH SẠN THANH THANH ===",
                $"Khách hàng: {HoTen}",
                $"Địa chỉ: {DiaChi}",
                $"Số ngày ở: {SoNgayO} ngày",
                $"Loại phòng: {LoaiPhong} ({DonGiaPhong:N0} đ/ngày) = {TienPhong:N0} đ",
                $"Tiện nghi: {TienTienNghi:N0} đ (Tivi: {(HasTivi ? "Có" : "Không")}, Internet: {(HasInternet ? "Có" : "Không")}, Nước nóng: {(HasMayNuocNong ? "Có" : "Không")})",
                $"Dịch vụ: {TienDichVu:N0} đ (Karaoke: {(HasKaraoke ? "Có" : "Không")}, Ăn sáng: {(HasAnSang ? "Có" : "Không")})",
                "----------------------------------------------",
                $"TỔNG THÀNH TIỀN: {ThanhTien:N0} VNĐ"
            };

            return string.Join(Environment.NewLine, lines);
        }
    }
}
