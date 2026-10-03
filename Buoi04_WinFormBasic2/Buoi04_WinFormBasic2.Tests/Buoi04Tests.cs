using System;
using System.Collections.Generic;
using Buoi04_WinFormBasic2.Models;
using Xunit;

namespace Buoi04_WinFormBasic2.Tests
{
    public class TinhToanTests
    {
        [Fact]
        public void Test_Cong_Tru_Nhan()
        {
            var tt = new TinhToan(10.5f, 4.5f);
            Assert.Equal(15.0f, tt.Cong());
            Assert.Equal(6.0f, tt.Tru());
            Assert.Equal(47.25f, tt.Nhan());
        }

        [Fact]
        public void Test_Chia_HopLe()
        {
            var tt = new TinhToan(15.0f, 3.0f);
            Assert.Equal(5.0f, tt.Chia());
        }

        [Fact]
        public void Test_Chia_ChoKhong()
        {
            var tt = new TinhToan(10.0f, 0f);
            Assert.Throws<DivideByZeroException>(() => tt.Chia());
        }
    }

    public class PhuongTrinhBacHaiTests
    {
        [Fact]
        public void Test_BacNhat_CoNghiem()
        {
            string res = PhuongTrinhBacHai.GiaiBacNhat(2, -4);
            Assert.Contains("x = 2.00", res);
        }

        [Fact]
        public void Test_BacNhat_VoNghiem()
        {
            string res = PhuongTrinhBacHai.GiaiBacNhat(0, 5);
            Assert.Equal("Phương trình vô nghiệm", res);
        }

        [Fact]
        public void Test_BacNhat_VoSoNghiem()
        {
            string res = PhuongTrinhBacHai.GiaiBacNhat(0, 0);
            Assert.Equal("Phương trình có vô số nghiệm", res);
        }

        [Fact]
        public void Test_BacHai_NghiemKep()
        {
            // x^2 - 2x + 1 = 0 -> x = 1.00
            string res = PhuongTrinhBacHai.GiaiBacHai(1, -2, 1);
            Assert.Contains("x1 = x2 = 1.00", res);
        }

        [Fact]
        public void Test_BacHai_HaiNghiemPhanBiet()
        {
            // x^2 - 3x + 2 = 0 -> x1 = 2.00, x2 = 1.00
            string res = PhuongTrinhBacHai.GiaiBacHai(1, -3, 2);
            Assert.Contains("x1 = 2.00", res);
            Assert.Contains("x2 = 1.00", res);
        }

        [Fact]
        public void Test_BacHai_VoNghiem()
        {
            // x^2 + 1 = 0
            string res = PhuongTrinhBacHai.GiaiBacHai(1, 0, 1);
            Assert.Equal("Phương trình vô nghiệm", res);
        }
    }

    public class MangSoNguyenTests
    {
        [Fact]
        public void Test_Parse_And_Sort()
        {
            var m = MangSoNguyen.Parse("5 2 9 1 7");
            Assert.Equal(5, m.Count);

            m.SapXepTang();
            Assert.Equal("1 2 5 7 9", m.ToString());

            m.SapXepGiam();
            Assert.Equal("9 7 5 2 1", m.ToString());
        }

        [Fact]
        public void Test_TimKiem_And_Them_Xoa()
        {
            var m = MangSoNguyen.Parse("10 20 30 20 40");
            
            // Tìm theo giá trị
            var indices = m.TimTheoGiaTri(20);
            Assert.Equal(new List<int> { 1, 3 }, indices);

            // Tìm theo vị trí
            Assert.Equal(30, m.TimTheoViTri(2));

            // Thêm tại vị trí
            m.ThemTaiViTri(2, 99);
            Assert.Equal("10 20 99 30 20 40", m.ToString());

            // Xóa theo vị trí
            m.XoaTheoViTri(2);
            Assert.Equal("10 20 30 20 40", m.ToString());

            // Xóa tất cả theo giá trị
            int count = m.XoaTatCaTheoGiaTri(20);
            Assert.Equal(2, count);
            Assert.Equal("10 30 40", m.ToString());
        }

        [Fact]
        public void Test_Tong_Max_Min_ThayThe()
        {
            var m = MangSoNguyen.Parse("1 2 3 4 5 6");
            Assert.Equal(21, m.TinhTongMang());
            Assert.Equal(12, m.TinhTongChan()); // 2 + 4 + 6 = 12
            Assert.Equal(9, m.TinhTongLe());    // 1 + 3 + 5 = 9
            Assert.Equal(6, m.TimMax());
            Assert.Equal(1, m.TimMin());

            m.ThayTheTheoGiaTri(3, 300);
            Assert.Equal("1 2 300 4 5 6", m.ToString());

            m.ThayTheTheoViTri(0, 100);
            Assert.Equal("100 2 300 4 5 6", m.ToString());
        }
    }

    public class HoaDonCafeTests
    {
        [Fact]
        public void Test_TinhTien_KhongGiamGia()
        {
            var hd = new HoaDonCafe
            {
                TenKhachHang = "Nguyễn Văn A",
                SoKhachHang = 2,
                IsSinhVien = false,
                TenNuocUong = "Cafe sữa",
                GiaNuocUong = 25000m
            };
            hd.DanhSachThucAn.Add(("Bánh mỳ trứng", 15000m));
            hd.DanhSachThucAn.Add(("Mỳ cay", 50000m));

            // Gốc: 25k + 15k + 50k = 90k
            Assert.Equal(90000m, hd.TongTienChuaGiam);
            Assert.Equal(0m, hd.TienGiamGia);
            Assert.Equal(90000m, hd.ThanhTien);
        }

        [Fact]
        public void Test_TinhTien_SinhVienGiam20PhanTram()
        {
            var hd = new HoaDonCafe
            {
                TenKhachHang = "Trần Thị B",
                SoKhachHang = 1,
                IsSinhVien = true,
                TenNuocUong = "Cafe kem",
                GiaNuocUong = 35000m
            };
            hd.DanhSachThucAn.Add(("Bánh mỳ cá", 15000m));

            // Gốc: 35k + 15k = 50k
            // Giảm 20%: 10k -> Còn 40k
            Assert.Equal(50000m, hd.TongTienChuaGiam);
            Assert.Equal(10000m, hd.TienGiamGia);
            Assert.Equal(40000m, hd.ThanhTien);
        }
    }

    public class HoaDonKhachSanTests
    {
        [Fact]
        public void Test_TinhTien_KhachSanThanhThanh()
        {
            // Theo ví dụ trên đề bài:
            // Khách: Lê Quang Anh, 3 ngày
            // Phòng đơn: 300.000 * 3 = 900.000đ
            // Tiện nghi: Tivi (10k), Internet (10k), Nước nóng (10k) = 30.000đ
            // Dịch vụ: Ăn sáng (15k * 3 = 45.000đ)
            // Tổng: 900.000 + 30.000 + 45.000 = 975.000 VNĐ
            var hd = new HoaDonKhachSan
            {
                HoTen = "Lê Quang Anh",
                DiaChi = "TP Hồ Chí Minh",
                SoNgayO = 3,
                LoaiPhong = "Phòng đơn",
                DonGiaPhong = 300000m,
                HasTivi = true,
                HasInternet = true,
                HasMayNuocNong = true,
                HasKaraoke = false,
                HasAnSang = true
            };

            Assert.Equal(900000m, hd.TienPhong);
            Assert.Equal(30000m, hd.TienTienNghi);
            Assert.Equal(45000m, hd.TienDichVu);
            Assert.Equal(975000m, hd.ThanhTien);
        }
    }
}
