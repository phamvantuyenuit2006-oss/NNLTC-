# Ngôn Ngữ Lập Trình C# (.NET) - Tổng Hợp Bài Tập & Báo Cáo Thực Hành

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0%20%7C%2010.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Version" />
  <img src="https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# Version" />
  <img src="https://img.shields.io/badge/WinForms-Supported-0078D7?style=for-the-badge&logo=windows&logoColor=white" alt="WinForms" />
  <img src="https://img.shields.io/badge/Tests-43%20Passed%20(100%25)-brightgreen?style=for-the-badge&logo=xunit&logoColor=white" alt="Tests" />
  <img src="https://img.shields.io/badge/LINQPad-Supported-orange?style=for-the-badge" alt="LINQPad" />
  <img src="https://img.shields.io/badge/Status-Completed-success?style=for-the-badge" alt="Status" />
</p>

---

## 📌 Giới Thiệu
Kho lưu trữ (Repository) tổng hợp toàn bộ chương trình học, mã nguồn, bài tập thực hành, bài tập trắc nghiệm/ôn tập, kiểm thử tự động (xUnit Tests), script LINQPad, ứng dụng Windows Forms và báo cáo chi tiết (.docx, .pdf, .md, .html) cho môn học **Ngôn ngữ Lập trình C#** (NNLTC).

Toàn bộ dự án được phân chia theo từng buổi học một cách khoa học, chuẩn mực và có thể mở, biên dịch trực tiếp trên Visual Studio 2022 / VS Code / .NET CLI.

---

## 🗂️ Cấu Trúc Thư Mục Repository

```text
NNLTC-/
├── .gitignore
├── README.md                                 # Tài liệu tổng quan toàn bộ repository
├── NNLTCSharp.slnx                           # Solution chính (.NET Solution quản lý toàn bộ dự án)
│
├── 📂 Buoi01_ClassLibrary_UnitTest/          # Buổi 01 - Phần 1: Thư viện & Kiểm thử
│   ├── Buoi01Prj/                            # Console App minh họa StartupObject & gọi MyLib
│   ├── MyLib/                                # Class Library giải phương trình bậc hai (GiaiPTBac2)
│   └── MyLib.Tests/                          # 9 Unit Test xUnit tự động kiểm thử toàn diện MyLib
│
├── 📂 Buoi01_NgonNguLapTrinhCSharp/          # Buổi 01 - Phần 2: Cú pháp & Cấu trúc cơ bản C#
│   ├── Phan1_NhapXuatCoBan/                  # Nhập xuất, ép kiểu, xử lý dữ liệu cơ bản
│   ├── Phan2_ThamSoPhuongThuc/               # Tham số ref, out, params, in
│   ├── Phan3_Chuoi/                          # Xử lý chuỗi (String, StringBuilder, Regex)
│   ├── Phan4_XayDungLop/                     # Khái niệm lớp, thuộc tính, constructor
│   ├── Phan5_MangArrayList/                  # Mảng 1D, 2D, Jagged array, ArrayList
│   ├── Program.cs                            # Menu chạy 17 bài tập thực hành cơ bản
│   ├── NNLTC.csproj                          # Project Console App
│   ├── BAITAP_THUCHANH_01.md                 # Hướng dẫn chi tiết bài tập Thực hành 01
│   └── CAU_HOI_ON_TAP.md                     # Bộ câu hỏi ôn tập lý thuyết & trắc nghiệm
│
├── 📂 Buoi02_LapTrinhHuongDoiTuong/          # Buổi 02: Lập trình hướng đối tượng (OOP)
│   ├── ThucHanh02/                           # 18 bài tập OOP (3 phần: Cơ bản, Nâng cao, Đa hình/Interface)
│   ├── ThucHanh02.Tests/                     # 15 Unit Test xUnit kiểm thử toàn diện các lớp OOP
│   ├── Demo_GenericComparable/               # Thuật toán Generic Sort/Search (Contact, Car, Circle, Human)
│   ├── Demo_GenericComparable.Tests/         # 4 Unit Test kiểm thử giải thuật Generic
│   ├── BAITAP_THUCHANH_02.md                 # Đề bài & hướng dẫn chi tiết Thực hành 02
│   └── Lab02_BaoCao_PhamVanTuyen.docx        # Báo cáo thực hành Buổi 02 hoàn chỉnh
│
├── 📂 Buoi03_LINQCoBan/                      # Buổi 03: Language Integrated Query (LINQ)
│   ├── BaiThucHanhLINQ/                      # Dự án C# Console App giải đầy đủ Bài 2 -> Bài 6
│   │   ├── Models.cs / He.cs / MonHoc.cs     # Các lớp mô hình dữ liệu (Data Models)
│   │   ├── DuLieu.cs                         # Bộ dữ liệu mẫu chuẩn (Mock Data)
│   │   ├── Bai21_MangSo.cs                   # Lọc, sắp xếp số lẻ giảm dần
│   │   ├── Bai22_MangChuoi.cs                # Lọc chuỗi theo độ dài & ký tự bắt đầu
│   │   ├── Bai31_ThongKeSo.cs                # Max, Min, Sum, Count, Phân đoạn phân tử
│   │   ├── Bai32_ThongKeChuoi.cs             # Độ dài chuỗi ngắn/dài nhất, gom nhóm theo chữ cái
│   │   ├── Bai51_TruyVanMonHoc.cs            # Truy vấn danh sách đối tượng (Mã, Tên, Số TC, Loại môn)
│   │   ├── Bai52_ThongKeMonHoc.cs            # Thống kê, đếm số môn theo loại, gom nhóm GroupBy
│   │   ├── Bai62_JoinTapHop.cs               # Inner Join & Group Join giữa MonHoc và HeDaoTao
│   │   ├── Program.cs                        # Menu tương tác chạy trực tiếp trên Console
│   │   └── BaiThucHanhLINQ.csproj            # File cấu hình Project
│   ├── LINQPad/                              # Các file truy vấn trên công cụ LINQPad
│   │   ├── ThucHanh_LINQ_Full.linq           # Toàn bộ bài thực hành trên LINQPad (.Dump())
│   │   ├── Bai2_LINQ_Tren_Mang.linq          # Script LINQPad Bài 2
│   │   ├── Bai3_ThongKe_PhanNhom.linq        # Script LINQPad Bài 3
│   │   ├── Bai5_TruyVan_List_MonHoc.linq     # Script LINQPad Bài 5
│   │   ├── Bai6_Join_HaiNguonDuLieu.linq     # Script LINQPad Bài 6
│   │   └── HuongDan_SuDung_LINQPad.md        # Hướng dẫn chi tiết cài đặt và chạy LINQPad
│   ├── BaoCao_ThucHanh03_LinQ.docx           # Tập tin báo cáo Word hoàn chỉnh
│   ├── BaoCao_ThucHanh03_LinQ.pdf            # Bản PDF báo cáo
│   ├── BaoCao_ThucHanh03_LINQ.html           # Bản xem trước HTML báo cáo
│   ├── KetQuaChayConsole.txt                 # Nhật ký kết quả thực thi Console
│   ├── DeBai_ThucHanh03_LinQ.pdf             # Đề bài thực hành gốc
│   └── Lab03_HoTen_MaSV.zip                  # Gói nén nộp bài theo quy chuẩn
│
└── 📂 Buoi04_WinFormBasic2/                  # Buổi 04: Lập trình Windows Forms Cơ bản 2
    ├── DeBai_ThucHanh04d_WinFormBasic2.pdf   # Đề bài thực hành gốc
    ├── README.md                             # Tài liệu chi tiết & hướng dẫn chạy từng Form
    ├── BaoCao_ThucHanh04_WinFormBasic2.md    # Báo cáo thực hành dạng Markdown
    ├── BaoCao_ThucHanh04_WinFormBasic2.html  # Báo cáo thực hành dạng HTML
    ├── Lab04_HoTen_MaSV.zip                  # Gói nén bài làm nộp bài
    │
    ├── 📂 Buoi04_WinFormBasic2/              # Dự án Windows Forms chính
    │   ├── Program.cs                        # Khởi chạy MainForm Dashboard launcher
    │   ├── 📂 Models/                        # Tầng nghiệp vụ (Business Models)
    │   │   ├── TinhToan.cs                   # Lớp tính toán +, -, *, /
    │   │   ├── PhuongTrinhBacHai.cs          # Lớp giải PT bậc 1 & bậc 2
    │   │   ├── MangSoNguyen.cs               # Lớp thao tác mảng số nguyên
    │   │   ├── HoaDonCafe.cs                 # Lớp tính hóa đơn Cafe Sinh Viên
    │   │   └── HoaDonKhachSan.cs             # Lớp tính hóa đơn Khách sạn Thanh Thanh
    │   └── 📂 Forms/                         # Tầng giao diện (UI Forms)
    │       ├── MainForm.cs                   # Menu Dashboard chọn mở 6 bài tập
    │       ├── FrmBaiMau01_TinhToan.cs       # Giao diện Bài mẫu 1: Máy tính Radio
    │       ├── FrmBaiMau02_DinhDangFont.cs   # Giao diện Bài mẫu 2: Định dạng Font & Màu
    │       ├── FrmBaiTap01_GiaiPhuongTrinh.cs# Giao diện Bài 1 tại lớp: Phương trình 1-2
    │       ├── FrmBaiTap02_MangSoNguyen.cs   # Giao diện Bài 2 tại lớp: Mảng số nguyên
    │       ├── FrmBaiTapNangCao_CafeSinhVien.cs # Giao diện Bài nâng cao: Cafe Sinh Viên
    │       └── FrmBaiTapVeNha_KhachSanThanhThanh.cs # Giao diện Bài về nhà: KS Thanh Thanh
    │
    └── 📂 Buoi04_WinFormBasic2.Tests/        # Bộ kiểm thử tự động xUnit
        └── Buoi04Tests.cs                    # 15 Test cases kiểm thử 100% logic
```

---

## 🚀 Hướng Dẫn Biên Dịch & Chạy Ứng Dụng

### 1. Build Toàn Bộ Solution
```bash
dotnet build NNLTCSharp.slnx
```

### 2. Chạy Toàn Bộ 43 Unit Tests (xUnit)
```bash
dotnet test NNLTCSharp.slnx
```
> **Kết quả:** `43 Passed` (0 Failed, 0 Skipped, 100% Pass trên tất cả các buổi học).

---

### 3. Chạy Từng Buổi Thực Hành

#### 🔹 Buổi 01: Class Library & Kiến thức cơ bản
```bash
# Chạy chương trình Buổi 01 (Gọi MyLib)
dotnet run --project Buoi01_ClassLibrary_UnitTest/Buoi01Prj/Buoi01Prj.csproj

# Chạy Unit Tests Buổi 01
dotnet test Buoi01_ClassLibrary_UnitTest/MyLib.Tests/MyLib.Tests.csproj

# Chạy 17 bài tập tổng hợp Buổi 01
dotnet run --project Buoi01_NgonNguLapTrinhCSharp/NNLTC.csproj
```

#### 🔹 Buổi 02: Lập trình hướng đối tượng (OOP)
```bash
# Chạy Menu 18 bài tập OOP
dotnet run --project Buoi02_LapTrinhHuongDoiTuong/ThucHanh02/ThucHanh02.csproj

# Chạy Unit Tests OOP (15 tests)
dotnet test Buoi02_LapTrinhHuongDoiTuong/ThucHanh02.Tests/ThucHanh02.Tests.csproj

# Chạy Demo Generic Sort & Search
dotnet run --project Buoi02_LapTrinhHuongDoiTuong/Demo_GenericComparable/GenericSortSearch.csproj
```

#### 🔹 Buổi 03: Language Integrated Query (LINQ Cơ bản)
```bash
# Chạy Console tương tác LINQ
dotnet run --project Buoi03_LINQCoBan/BaiThucHanhLINQ/BaiThucHanhLINQ.csproj
```

#### 🔹 Buổi 04: Lập trình Windows Forms Cơ bản 2
```bash
# Khởi chạy MainForm Dashboard (chọn trực tiếp 6 bài tập)
dotnet run --project Buoi04_WinFormBasic2/Buoi04_WinFormBasic2/Buoi04_WinFormBasic2.csproj

# Chạy 15 Unit Tests cho Buổi 04
dotnet test Buoi04_WinFormBasic2/Buoi04_WinFormBasic2.Tests/Buoi04_WinFormBasic2.Tests.csproj
```

---

## 📋 Tóm Tắt Nội Dung Chi Tiết Các Buổi

| Buổi | Chủ Đề Trọng Tâm | Dự Án / Project | Kiểm Thử / Báo Cáo |
| :--- | :--- | :--- | :--- |
| **Buổi 01** | Class Library, `<StartupObject>`, xUnit Test, 17 bài C# căn bản | `MyLib`, `Buoi01Prj`, `NNLTC` | 9 xUnit Tests, `CAU_HOI_ON_TAP.md` |
| **Buổi 02** | OOP (Lớp cơ bản, Operator Overloading, Kế thừa, Đa hình, Interface, Generic) | `ThucHanh02`, `Demo_GenericComparable` | 19 xUnit Tests, `Lab02_BaoCao_PhamVanTuyen.docx` |
| **Buổi 03** | LINQ to Objects, Query & Method Syntax, GroupBy, Inner Join, Group Join | `BaiThucHanhLINQ`, `LINQPad` | `BaoCao_ThucHanh03_LinQ.docx`, `BaoCao_ThucHanh03_LinQ.pdf` |
| **Buổi 04** | Windows Forms nâng cao (ErrorProvider, Radio/Checkbox, PT 1-2, Mảng số, Cafe, Khách sạn) | `Buoi04_WinFormBasic2`, `MainForm` | 15 xUnit Tests, `BaoCao_ThucHanh04_WinFormBasic2.html` |

---

## 🛠️ Công Cụ & Môi Trường Phát Triển
- **IDE / Editor:** Visual Studio 2022, Visual Studio Code (C# Dev Kit).
- **Runtime / SDK:** .NET 9.0 / .NET 10.0 SDK (Windows Desktop).
- **Testing Framework:** xUnit, FluentAssertions, Coverlet.
- **Data Query Tool:** LINQPad 8 (Hỗ trợ `.linq` với phương thức `.Dump()`).

---

## 👤 Thông Tin Tác Giả
- **Họ và tên:** Phạm Văn Tuyên
- **Mã số sinh viên:** 24521876
- **Repository:** [https://github.com/phamvantuyenuit2006-oss/NNLTC-](https://github.com/phamvantuyenuit2006-oss/NNLTC-)
