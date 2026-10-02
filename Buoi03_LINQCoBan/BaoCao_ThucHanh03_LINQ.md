# BÁO CÁO BÀI TẬP THỰC HÀNH 03 - LINQ CƠ BẢN

**BỘ GIÁO DỤC VÀ ĐÀO TẠO**  
**MÔN HỌC:** NGÔN NGỮ LẬP TRÌNH TRONG C# (.NET)  
**GIẢNG VIÊN HƯỚNG DẪN:** ThS. ĐỖ NĂNG TÀI (DNTAI)  

---

### THÔNG TIN SINH VIÊN
- **Họ và tên:** Phạm Văn Tuyên
- **Mã sinh viên:** 2026_HOTEN_MASV
- **Lớp:** Ngôn ngữ lập trình C# / Lập trình .NET
- **Môi trường thực thi:** Visual Studio Code (.NET 10) & LINQPad 8 (https://www.linqpad.net)
- **Tập tin nén nộp bài:** `Lab03_HoTen_MaSV.zip`

---

## I. MỤC TIÊU BÀI THỰC HÀNH
1. Hiểu và vận dụng thành thạo **LINQ (Language-Integrated Query)** để truy vấn dữ liệu trong mảng và danh sách đối tượng `List<T>`.
2. Sử dụng linh hoạt cả hai cú pháp: **Query Syntax** (`from...where...select`) và **Method Syntax** (`.Where().Select().OrderBy()`).
3. Vận dụng các phương thức mở rộng: `Count()`, `Sum()`, `Average()`, `Min()`, `Max()`, `Distinct()`, `GroupBy()`.
4. Làm chủ các phép kết hợp dữ liệu nâng cao trên hai nguồn: `join` (Inner Join), `GroupJoin`, `DefaultIfEmpty` (Left Outer Join, Full Outer Join).
5. Sử dụng công cụ **LINQPad** để kiểm thử câu lệnh với `.Dump()` và xây dựng ứng dụng Console hoàn chỉnh trên **VSCode**.

---

## II. NỘI DUNG VÀ KẾT QUẢ THỰC HIỆN TỪNG BÀI

### BÀI 2.1: TRUY VẤN MẢNG SỐ NGUYÊN
**Dữ liệu ban đầu:**
```csharp
int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0 };
```

- **a. Liệt kê các phần tử chia hết cho 4 và 3 (chia hết cho 12):**
  - **Query Syntax:** `from n in mangSo where n % 4 == 0 && n % 3 == 0 select n;`
  - **Method Syntax:** `mangSo.Where(n => n % 4 == 0 && n % 3 == 0);`
  - **Kết quả:** `12, 24, 0`
- **b. Liệt kê các phần tử nhỏ hơn hoặc bằng 3:**
  - **Method Syntax:** `mangSo.Where(n => n <= 3);`
  - **Kết quả:** `3, 0`
- **c. Dãy mới: số chẵn chia đôi, số lẻ giữ nguyên:**
  - **Method Syntax:** `mangSo.Select(n => n % 2 == 0 ? n / 2 : n);`
  - **Kết quả:** `25, 21, 8, 3, 9, 4, 6, 7, 12, 0`

---

### BÀI 2.2: TRUY VẤN MẢNG CHUỖI
**Dữ liệu ban đầu:**
```csharp
string[] mangChuoi = { "đầu", "lòng", "hai", "ả", "tố", "nga", "Thúy", "Kiều", "là", "chị", "em", "là", "Thúy", "Vân" };
```

- **a. Có 4 ký tự và sắp xếp tăng dần theo ký tự đầu tiên:**
  - **Code:** `mangChuoi.Where(s => s.Length == 4).OrderBy(s => s[0]);`
  - **Kết quả:** `Kiều, lòng, Thúy, Thúy`
- **b. Biến đổi dạng `<chữ thường> - <CHỮ HOA>`:**
  - **Code:** `mangChuoi.Select(s => $"{s.ToLower()} - {s.ToUpper()}");`
  - **Kết quả:** `đầu - ĐẦU`, `lòng - LÒNG`, `Thúy - THÚY`...
- **c. Chứa ký tự 'u':**
  - **Code:** `mangChuoi.Where(s => s.ToLower().Contains('u'));`
  - **Kết quả:** `đầu, Thúy, Thúy`
- **d. Từ bắt đầu bằng chữ in hoa (Thúy Kiều Thúy Vân):**
  - **Code:** `mangChuoi.Where(s => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]));`
  - **Kết quả:** `Thúy Kiều Thúy Vân`

---

### BÀI 3.1: THỐNG KÊ VÀ PHÂN NHÓM MẢNG SỐ
**Dữ liệu:** `int[] mangSo = { 50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85 };`

- **a. Thống kê số lượng:**
  - Tổng số phần tử: `11` (`mangSo.Count()`)
  - Số phần tử chẵn: `6` (`mangSo.Count(n => n % 2 == 0)`)
  - Số phần tử lẻ: `5` (`mangSo.Count(n => n % 2 != 0)`)
- **b. Tổng, Max, Min:**
  - Tổng giá trị: `305` | Max: `85` | Min: `1`
- **c. Số giá trị khác nhau (Distinct):**
  - `7` giá trị phân biệt: `50, 42, 12, 3, 9, 8, 1, 85`
- **d. Phân nhóm theo số dư khi chia cho 5:**
  - **Code:** `mangSo.GroupBy(n => n % 5).OrderBy(g => g.Key);`
  - **Kết quả:**
    - Dư 0: `50, 50, 85`
    - Dư 1: `1`
    - Dư 2: `42, 12, 42`
    - Dư 3: `3, 8, 3`
    - Dư 4: `9`

---

### BÀI 3.2: THỐNG KÊ MẢNG CHUỖI
- **a. Ngắn nhất và dài nhất:**
  - Ngắn nhất (6 ký tự): `Mì xào, Mì gói`
  - Dài nhất (16 ký tự): `Hủ tiếu Nam vang`
- **b. Phân nhóm theo từ đầu tiên:**
  - `Bánh` (3 món), `Bún` (3 món), `Cơm` (1 món), `Hủ` (2 món), `Mì` (3 món), `Nước` (2 món).
- **c. Đếm số món có từ đầu là "Bánh":** `3` món.

---

### BÀI 5.1 & 5.2: TRUY VẤN VÀ THỐNG KÊ LIST<MONHOC>
- **5.1.a:** Môn bắt đầu bằng "Lập trình": `4` môn.
- **5.1.b:** Môn hệ "CD" (Số tiết giảm dần, Mã môn tăng dần): `CC++ (128t)`, `JLCB (72t)`, `LINQ (64t)`...
- **5.1.c:** Môn chứa từ "web": chỉ chọn thuộc tính `TenMon` và `He`.
- **5.1.d:** Môn hệ "KTV" sắp xếp theo Mã môn: `HP2_1` &rarr; `HP5_2`.
- **5.2.a:** Tổng số môn: `18` môn.
- **5.2.c:** Tổng số tiết hệ KTV: `512` tiết.
- **5.2.f:** Môn có số tiết cao nhất: `CC++` (128 tiết).
- **5.2.g:** Thống kê theo Hệ (Tổng môn, Tổng tiết, Max, Min).
- **5.2.j:** Phân nhóm hệ KTV theo học phần HP2, HP3, HP4, HP5.
- **5.2.k:** Phân nhóm theo Hệ cho các môn có số tiết > 40.

---

### BÀI 6.2: JOIN VÀ CÁC TOÁN TỬ TẬP HỢP (MonHoc & He)
1. **Inner Join (6.2.a):** Liệt kê Tên hệ, Mã môn, Tên môn đối với các môn đã được gán hệ hợp lệ.
2. **Left Outer Join (6.2.b):** Liệt kê toàn bộ các Hệ, kể cả hệ chưa có môn học như `QT - Chứng chỉ quốc tế`.
3. **Full Outer Join (6.2.c):** Kết hợp Left Join và Right Join bằng toán tử `Union` để hiển thị cả hệ chưa có môn và môn chưa gán hệ (`XYZ`).
4. **Phần tử không khớp (6.2.d):** Lọc ra chính xác Hệ chưa có môn (`QT`) và Môn chưa có hệ (`XYZ`).
5. **Top 5 môn số tiết cao nhất (6.2.e):** `CC++` (128), `JLCB` (72), `HP2_1` (64), `HP2_2` (64), `HP3_1` (64).
6. **Thống kê môn mỗi hệ (6.2.f):** KTV: 8 môn, CD: 9 môn, QT: 0 môn.
7. **Đánh số thứ tự trong từng nhóm (6.2.i):** Sử dụng `Select((m, index) => new { STT = index + 1, ... })`.

---

## III. CẤU TRÚC THƯ MỤC NỘP BÀI

```
Lab03_HoTen_MaSV/
│
├── BaiThucHanhLINQ/                # Dự án C# .NET Console trên VS Code
│   ├── BaiThucHanhLINQ.csproj
│   ├── Program.cs                  # Hàm Main và điều phối chạy bài tập
│   ├── MonHoc.cs                   # Model đối tượng MonHoc
│   ├── He.cs                       # Model đối tượng He
│   ├── DuLieu.cs                   # Lớp cung cấp dữ liệu mẫu
│   ├── Bai21_MangSo.cs             # Mã nguồn bài 2.1
│   ├── Bai22_MangChuoi.cs          # Mã nguồn bài 2.2
│   ├── Bai31_ThongKeSo.cs          # Mã nguồn bài 3.1
│   ├── Bai32_ThongKeChuoi.cs       # Mã nguồn bài 3.2
│   ├── Bai51_TruyVanMonHoc.cs      # Mã nguồn bài 5.1
│   ├── Bai52_ThongKeMonHoc.cs      # Mã nguồn bài 5.2
│   └── Bai62_JoinTapHop.cs         # Mã nguồn bài 6.2
│
├── LINQPad/                        # Tập tin chạy trực tiếp trên LINQPad
│   ├── ThucHanh_LINQ_Full.linq     # Tập tin đầy đủ có .Dump()
│   ├── Bai2_LINQ_Tren_Mang.linq
│   ├── Bai3_ThongKe_PhanNhom.linq
│   ├── Bai5_TruyVan_List_MonHoc.linq
│   ├── Bai6_Join_HaiNguonDuLieu.linq
│   └── HuongDan_SuDung_LINQPad.md  # Hướng dẫn chi tiết sử dụng LINQPad
│
├── BaoCao_ThucHanh03_LINQ.html     # Báo cáo định dạng HTML chuyên nghiệp (có trang bìa)
├── BaoCao_ThucHanh03_LINQ.md       # Báo cáo định dạng Markdown
└── KetQuaChayConsole.txt          # Nhật ký toàn bộ kết quả thực thi Console
```
