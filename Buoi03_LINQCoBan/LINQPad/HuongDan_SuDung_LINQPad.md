# HƯỚNG DẪN THỰC HIỆN TRÊN LINQPAD (WWW.LINQPAD.NET)

## 1. Giới thiệu về LINQPad
**LINQPad** (tác giả Joseph Albahari) là công cụ chuyên dụng nhẹ, mạnh mẽ và phổ biến nhất trong giới lập trình viên .NET để:
- Thử nghiệm nhanh các câu truy vấn LINQ (LINQ to Objects, LINQ to SQL, EF Core).
- Viết và chạy ngay các đoạn mã C# (Expressions, Statements, Programs) mà không cần tạo toàn bộ Solution cồng kềnh.
- Hiển thị cấu trúc đối tượng trực quan dưới dạng bảng HTML tương tác thông qua phương thức mở rộng `.Dump()`.

---

## 2. Cách cài đặt và sử dụng LINQPad

1. **Tải phần mềm**:
   - Truy cập trang chủ: [https://www.linqpad.net](https://www.linqpad.net)
   - Chọn bản **LINQPad 8** (hỗ trợ .NET 8 / .NET 9 / .NET 10) hoặc **LINQPad 7 / 6** (.NET Core).
   - Có thể tải bản **Portable** (không cần cài đặt, chỉ cần giải nén và chạy ngay `LINQPad.exe`).

2. **Mở tập tin bài làm**:
   - Trong LINQPad, nhấn `Ctrl + O` (hoặc vào menu `File -> Open`).
   - Chọn tập tin `ThucHanh_LINQ_Full.linq` trong thư mục `LINQPad/`.
   - Đảm bảo góc trên bên trái chọn **Language: C# Program**.

3. **Chạy chương trình**:
   - Nhấn phím tắt **`F5`** hoặc bấm nút **`Run (nút tam giác xanh)`** trên thanh công cụ.
   - Kết quả sẽ được hiển thị ngay lập tức trong cửa sổ Output bên phải/dưới với giao diện bảng lưới (Grid) hoặc HTML tree rất trực quan.

---

## 3. Cấu trúc các file `.linq` đã chuẩn bị trong thư mục này:

| Tên File | Chức năng / Nội dung |
| :--- | :--- |
| **`ThucHanh_LINQ_Full.linq`** | Tập tin đầy đủ nhất (C# Program), tích hợp tất cả các bài từ Bài 2.1 đến Bài 6.2, sử dụng `.Dump()` phân nhóm chuyên nghiệp. |
| **`Bai2_LINQ_Tren_Mang.linq`** | Chuyên biệt cho Bài 2.1 (Mảng số nguyên) và Bài 2.2 (Mảng chuỗi). |
| **`Bai3_ThongKe_PhanNhom.linq`** | Chuyên biệt cho Bài 3.1 (Thống kê mảng số) và Bài 3.2 (Thống kê mảng chuỗi). |
| **`Bai5_TruyVan_List_MonHoc.linq`**| Chuyên biệt cho Bài 5.1 (Truy vấn List<MonHoc>) và Bài 5.2 (Thống kê List<MonHoc>). |
| **`Bai6_Join_HaiNguonDuLieu.linq`**| Chuyên biệt cho Bài 6.2 (Join hai nguồn dữ liệu MonHoc và He). |

---

## 4. Ghi chú so sánh kỹ thuật giữa LINQPad và Visual Studio Code

| Đặc điểm | LINQPad | VS Code (.NET Console App) |
| :--- | :--- | :--- |
| **Xuất kết quả** | Dùng phương thức `.Dump()` - tự động render bảng HTML, có thể đóng/mở nhánh dữ liệu phức tạp. | Dùng `Console.WriteLine()`, `string.Join()` hoặc vòng lặp `foreach` định dạng dạng chuỗi. |
| **Cú pháp LINQ** | Hỗ trợ 100% Query Syntax (`from...where...select`) và Method Syntax (`.Where().Select()`). | Tương tự LINQPad (cần `using System.Linq;`). |
| **Mục đích sử dụng**| Kiểm thử logic nhanh, phân tích cấu trúc dữ liệu, debug câu lệnh LINQ. | Triển khai ứng dụng hoàn chỉnh, đóng gói thành sản phẩm chạy độc lập. |
