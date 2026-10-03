# Buổi 04: Lập Trình Windows Forms Cơ Bản (Phần 2) - controls nâng cao & xử lý sự kiện

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0%20Windows-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Version" />
  <img src="https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# WinForms" />
  <img src="https://img.shields.io/badge/Tests-15%20Passed%20(100%25)-brightgreen?style=for-the-badge&logo=xunit&logoColor=white" alt="Tests" />
  <img src="https://img.shields.io/badge/Status-Completed-success?style=for-the-badge" alt="Status" />
</p>

---

## 📌 Giới Thiệu Buổi Học
Buổi thực hành 04 tập trung vào việc thiết kế giao diện đồ họa **Windows Forms** chuẩn mực trong C#, làm chủ các controls thông dụng kết hợp xử lý sự kiện, ràng buộc dữ liệu, kiểm tra tính hợp lệ (Validation & ErrorProvider), quản lý trạng thái controls (Enabled/Disabled) và xây dựng kiến trúc mã nguồn tách biệt giữa **Giao diện (Forms)** và **Nghiệp vụ (Models)**.

### 🎯 Mục Tiêu Đạt Được:
- Làm chủ các Controls: `TextBox`, `Label`, `Button`, `RadioButton`, `CheckBox`, `GroupBox`, `Panel`, `ErrorProvider`, `MessageBox`.
- Bắt sự kiện chuyên sâu: `Click`, `CheckedChanged`, `TextChanged`, `KeyPress`, `FormClosing`, `Load`.
- Ràng buộc nhập liệu: Chặn nhập ký tự khác số (`KeyPress`), kiểm tra hợp lệ và hiển thị thông báo lỗi trực quan với `ErrorProvider`.
- Xây dựng mô hình lớp nghiệp vụ OOP (`TinhToan`, `PhuongTrinhBacHai`, `MangSoNguyen`, `HoaDonCafe`, `HoaDonKhachSan`).
- Viết bộ 15 Unit Test tự động với **xUnit** kiểm thử 100% các lớp logic.

---

## 🗂️ Cấu Trúc Thư Mục Buổi 04

```text
Buoi04_WinFormBasic2/
├── DeBai_ThucHanh04d_WinFormBasic2.pdf       # Đề bài thực hành gốc
├── README.md                                 # Hướng dẫn chi tiết & giải thích bài tập
│
├── 📂 Buoi04_WinFormBasic2/                  # Dự án Windows Forms chính (.NET 10 Windows)
│   ├── Program.cs                            # Điểm khởi chạy ứng dụng (Khởi động MainForm)
│   ├── Buoi04_WinFormBasic2.csproj           # Cấu hình project WinForms
│   │
│   ├── 📂 Models/                            # Các lớp nghiệp vụ OOP tách biệt
│   │   ├── TinhToan.cs                       # Bài Mẫu 1: Các phép toán +, -, *, /
│   │   ├── PhuongTrinhBacHai.cs              # Bài Tại Lớp 1: Giải PT bậc 1 & bậc 2
│   │   ├── MangSoNguyen.cs                   # Bài Tại Lớp 2: Xử lý toàn diện Mảng 1 chiều
│   │   ├── HoaDonCafe.cs                     # Bài Nâng Cao: Hóa đơn Cafe Sinh Viên
│   │   └── HoaDonKhachSan.cs                 # Bài Về Nhà: Hóa đơn KS Thanh Thanh
│   │
│   └── 📂 Forms/                             # Giao diện Windows Forms
│       ├── MainForm.cs                       # Dashboard trung tâm điều hướng 6 bài
│       ├── FrmBaiMau01_TinhToan.cs           # Form Bài Mẫu 1: Máy tính Radio
│       ├── FrmBaiMau02_DinhDangFont.cs       # Form Bài Mẫu 2: Định dạng Font & Màu
│       ├── FrmBaiTap01_GiaiPhuongTrinh.cs    # Form Bài Tại Lớp 1: Giải PT 1-2
│       ├── FrmBaiTap02_MangSoNguyen.cs       # Form Bài Tại Lớp 2: Mảng số nguyên
│       ├── FrmBaiTapNangCao_CafeSinhVien.cs  # Form Bài Nâng Cao: Cafe Sinh Viên
│       └── FrmBaiTapVeNha_KhachSanThanhThanh.cs # Form Bài Về Nhà: KS Thanh Thanh
│
└── 📂 Buoi04_WinFormBasic2.Tests/            # Dự án Unit Test tự động (xUnit)
    ├── Buoi04Tests.cs                        # 15 Test cases kiểm thử toàn bộ Models
    └── Buoi04_WinFormBasic2.Tests.csproj
```

---

## 🚀 Hướng Dẫn Chạy Ứng Dụng & Kiểm Thử

### 1. Khởi chạy Ứng dụng Windows Forms (MainForm Dashboard)
```bash
dotnet run --project Buoi04_WinFormBasic2/Buoi04_WinFormBasic2/Buoi04_WinFormBasic2.csproj
```
> Khi khởi chạy, giao diện **MainForm** sẽ hiển thị Dashboard trực quan gồm 6 thẻ tương ứng với 6 bài tập, cho phép người dùng mở và tương tác từng Form một cách dễ dàng.

### 2. Chạy Unit Tests Buổi 04
```bash
dotnet test Buoi04_WinFormBasic2/Buoi04_WinFormBasic2.Tests/Buoi04_WinFormBasic2.Tests.csproj
```
> **Kết quả:** `15 Passed` (100% Pass).

---

## 📋 Chi Tiết Từng Bài Tập

### 1️⃣ Bài Tập Mẫu 1: Máy Tính +, -, x, / (`FrmBaiMau01_TinhToan`)
- **Yêu cầu:** Nhập vào 2 số $a, b$, chọn phép toán tương ứng bằng `RadioButton` và hiển thị kết quả.
- **Tính năng nổi bật:**
  - Chặn ký tự khác số ngay khi gõ (`KeyPress`).
  - Sử dụng `ErrorProvider` để cảnh báo lỗi nhập liệu rỗng hoặc sai định dạng.
  - Xử lý ngoại lệ chia cho 0 an toàn.
  - Tách riêng lớp nghiệp vụ `TinhToan` với các phương thức `Cong()`, `Tru()`, `Nhan()`, `Chia()`.

### 2️⃣ Bài Tập Mẫu 2: Định Dạng Font & Màu Sắc (`FrmBaiMau02_DinhDangFont`)
- **Yêu cầu:** Cho phép người dùng tùy biến kiểu chữ (`Regular`, `Bold`, `Italic`, `Bold and Italic`) và màu sắc (`AutoColor`, `Red`, `Green`, `Blue`) của Label tiêu đề.
- **Tính năng nổi bật:**
  - Cập nhật trực tiếp (`Live update`) ngay khi người dùng chọn `RadioButton`.
  - Hộp thoại xác nhận `MessageBox` trước khi thoát form.

### 3️⃣ Bài Tập Tại Lớp 1: Giải Phương Trình Bậc 1 & 2 (`FrmBaiTap01_GiaiPhuongTrinh`)
- **Yêu cầu:** Giải phương trình bậc nhất ($ax + b = 0$) và bậc hai ($ax^2 + bx + c = 0$).
- **Tính năng nổi bật:**
  - Tự động bật/tắt ô nhập $c$ theo loại phương trình được chọn.
  - Nút **Giải** tự động sáng lên khi người dùng nhập đủ dữ liệu hợp lệ và tự động mờ đi (`Enabled = false`) sau khi thực thi.
  - Lớp `PhuongTrinhBacHai` xử lý chính xác tất cả trường hợp nghiệm (vô nghiệm, vô số nghiệm, nghiệm duy nhất, nghiệm kép, 2 nghiệm phân biệt).

### 4️⃣ Bài Tập Tại Lớp 2: Thao Tác Toàn Diện Mảng Số Nguyên (`FrmBaiTap02_MangSoNguyen`)
- **Yêu cầu:** Xây dựng ứng dụng quản lý mảng 1 chiều số nguyên với đầy đủ các thao tác thuật toán.
- **Tính năng nổi bật:**
  - Nhập mảng linh hoạt từ chuỗi số cách nhau bằng dấu cách/phẩy.
  - **Sắp xếp:** Tăng dần, Giảm dần.
  - **Tìm kiếm:** Theo giá trị (trả về danh sách vị trí), theo chỉ mục.
  - **Thêm / Xóa:** Thêm tại vị trí chỉ định, xóa theo giá trị hoặc theo vị trí.
  - **Thống kê:** Tổng mảng, tổng chẵn, tổng lẻ, tìm Max, tìm Min.
  - **Thay thế:** Thay thế theo giá trị hoặc theo vị trí.

### 5️⃣ Bài Tập Nâng Cao: Quản Lý Thu Tiền Cafe Sinh Viên (`FrmBaiTapNangCao_CafeSinhVien`)
- **Yêu cầu:** Ứng dụng tính tiền quán Cafe Sinh Viên có chính sách giảm giá 20% cho sinh viên.
- **Bảng giá:**
  - Nước: Cafe đen (20k), Cafe đá (25k), Cafe sữa (25k), Cafe sữa đá (30k), Cafe kem (35k).
  - Thức ăn: Bánh mỳ trứng (15k), Bánh mỳ cá (15k), Mỳ tôm trứng (20k), Mỳ xào bò (30k), Mỳ cay (50k).
- **Quy trình xử lý:**
  - Kiểm tra điều kiện nhập liệu để kích hoạt nút **Tính tiền**.
  - Hiển thị hóa đơn chi tiết qua MessageBox, kích hoạt nút **Nhập lại** và **Thanh toán**.
  - Nút **Thanh toán** cộng dồn vào tổng số khách và tổng doanh thu trong ngày, sau đó reset form đón khách mới.

### 6️⃣ Bài Tập Về Nhà: Quản Lý Trả Phòng Khách Sạn Thanh Thanh (`FrmBaiTapVeNha_KhachSanThanhThanh`)
- **Yêu cầu:** Quản lý tính tiền trả phòng khách sạn dựa trên loại phòng, tiện nghi, dịch vụ và số ngày ở.
- **Bảng giá chuẩn:**
  - Phòng đơn: 300.000đ/ngày | Phòng đôi: 350.000đ/ngày | Phòng ba: 400.000đ/ngày.
  - Tiện nghi: Tivi (+10k), Internet (+10k), Máy nước nóng (+10k).
  - Dịch vụ: Karaoke (+50k), Ăn sáng (+15k/ngày * số ngày ở).
- **Tính năng:**
  - Tính tiền tự động và hiển thị `Thành tiền`.
  - Tích lũy báo cáo tổng kết cuối ngày: Tổng số lượt người và Tổng số tiền thu được.
  - Nút **Tổng Kết Ngày** xuất báo cáo và reset bộ đếm ngày về 0 theo đúng yêu cầu đề bài.
