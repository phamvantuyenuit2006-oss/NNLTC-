# BÁO CÁO BÀI TẬP THỰC HÀNH 04d: LẬP TRÌNH WINDOWS FORMS CƠ BẢN {2}

**Học phần:** Ngôn ngữ lập trình C# (.NET)  
**Sinh viên thực hiện:** Phạm Văn Tuyên  
**Mã sinh viên:** 24521876  
**Lớp:** Kỹ thuật Phần mềm  
**Môi trường phát triển:** Visual Studio Code / Visual Studio 2022, .NET 10.0 SDK  
**Repository:** [https://github.com/phamvantuyenuit2006-oss/NNLTC-](https://github.com/phamvantuyenuit2006-oss/NNLTC-)

---

## 1. MỤC TIÊU BÀI THỰC HÀNH
1. Nắm vững kỹ thuật thiết kế giao diện đồ họa Windows Forms bằng ngôn ngữ C# trên nền tảng .NET.
2. Sử dụng thành thạo các Controls cơ bản và nâng cao: `TextBox`, `Label`, `Button`, `RadioButton`, `CheckBox`, `GroupBox`, `Panel`, `ErrorProvider`, `MessageBox`.
3. Xử lý các sự kiện tương tác (`Click`, `CheckedChanged`, `TextChanged`, `KeyPress`, `FormClosing`, `Load`).
4. Bắt lỗi và ràng buộc dữ liệu 2 mức:
   - Chặn nhập ký tự không phải số (`KeyPress`).
   - Cảnh báo lỗi dữ liệu trực quan bằng `ErrorProvider`.
5. Thiết kế kiến trúc hướng đối tượng tách biệt rõ ràng giữa tầng **Giao diện (Forms)** và tầng **Nghiệp vụ (Models)**.
6. Viết bộ kiểm thử tự động **xUnit Unit Tests** kiểm thử 100% các lớp logic nghiệp vụ.

---

## 2. NỘI DUNG VÀ KẾT QUẢ TỪNG BÀI TẬP

### 2.1. Bài Tập Mẫu 1: Máy Tính +, -, x, / Của Hai Số
- **Form:** `FrmBaiMau01_TinhToan.cs`
- **Class nghiệp vụ:** `TinhToan.cs`
- **Chức năng:**
  - Nhập vào 2 số thực $a, b$.
  - 4 `RadioButton` cho phép chọn phép tính: Cộng (+), Trừ (-), Nhân (x), Chia (/).
  - Khi click nút **Tính**: Thực hiện kiểm tra lỗi bằng `ErrorProvider`. Nếu hợp lệ, khởi tạo đối tượng `TinhToan` và gọi phương thức tương ứng (`Cong()`, `Tru()`, `Nhan()`, `Chia()`).
  - Xử lý chia cho 0: Báo lỗi "Phép chia bị lỗi! Số b không thể bằng 0."
  - Xuất kết quả vào `TextBox` và hiển thị `MessageBox`.
  - Bắt sự kiện `FormClosing` xác nhận trước khi đóng form.

### 2.2. Bài Tập Mẫu 2: Định Dạng Font Style & Màu Sắc Cho Label
- **Form:** `FrmBaiMau02_DinhDangFont.cs`
- **Chức năng:**
  - Định dạng nội dung Label tiêu đề theo lựa chọn của người dùng:
    - **Font Style:** Regular, Bold, Italic, Bold and Italic.
    - **Color:** AutoColor (Đen), Red (Đỏ), Green (Xanh lá), Blue (Xanh dương).
  - Tự động cập nhật trực tiếp (`Live update`) giao diện qua sự kiện `CheckedChanged`.
  - Nút **Exit** có hộp thoại xác nhận thoát.

### 2.3. Bài Tập Tại Lớp 1: Giải Phương Trình Bậc Nhất & Bậc Hai
- **Form:** `FrmBaiTap01_GiaiPhuongTrinh.cs`
- **Class nghiệp vụ:** `PhuongTrinhBacHai.cs`
- **Chức năng:**
  - Tùy chọn giải:
    - Phương trình bậc nhất: $ax + b = 0$ (ô nhập $c$ tự động bị mờ/khóa).
    - Phương trình bậc hai: $ax^2 + bx + c = 0$ (hiển thị đầy đủ cả 3 ô $a, b, c$).
  - **Quản lý trạng thái nút Giải:** Khi form load, nút Giải bị mờ (`Enabled = false`). Khi người dùng nhập đủ và đúng các hệ số cần thiết, nút Giải tự động sáng lên.
  - Khi click nút **Giải**: Tính toán và hiển thị kết quả chi tiết, sau đó nút Giải mờ đi theo đúng quy trình đề bài.

### 2.4. Bài Tập Tại Lớp 2: Quản Lý & Thao Tác Mảng Số Nguyên
- **Form:** `FrmBaiTap02_MangSoNguyen.cs`
- **Class nghiệp vụ:** `MangSoNguyen.cs`
- **Chức năng:**
  - Nhập mảng số nguyên từ chuỗi (ví dụ: `5 6 4 7 8 9 10 5 6 3 2 1`).
  - **Sắp xếp:** Hỗ trợ sắp xếp Tăng dần và Giảm dần.
  - **Tìm kiếm:** Tìm theo giá trị (trả về tất cả vị trí xuất hiện) hoặc tìm theo vị trí chỉ mục (trả về giá trị tại vị trí đó).
  - **Thêm / Xóa:** Thêm phần tử mới vào vị trí bất kỳ; Xóa theo giá trị hoặc xóa theo chỉ mục.
  - **Tính tổng:** Tổng toàn bộ mảng, tổng các số chẵn, tổng các số lẻ.
  - **Max - Min:** Tìm giá trị lớn nhất và nhỏ nhất trong mảng.
  - **Thay thế:** Thay thế giá trị cũ bằng giá trị mới hoặc thay thế tại chỉ mục chỉ định.

### 2.5. Bài Tập Nâng Cao: Quản Lý Thu Tiền Quán Cafe Sinh Viên
- **Form:** `FrmBaiTapNangCao_CafeSinhVien.cs`
- **Class nghiệp vụ:** `HoaDonCafe.cs`
- **Chức năng:**
  - Nhập Tên khách hàng, Số lượng khách (chỉ cho phép nhập số).
  - Chọn Nước uống (Cafe đen, Cafe đá, Cafe sữa, Cafe sữa đá, Cafe kem) và Thức ăn (Bánh mỳ trứng, Bánh mỳ cá, Mỳ tôm trứng, Mỳ xào bò, Mỳ cay).
  - Tùy chọn `Sinh viên ?`: Giảm giá 20% tổng hóa đơn.
  - **Quy trình nút bấm:**
    - `Form_Load`: Nút **Tính tiền**, **Nhập lại**, **Thanh toán** bị mờ.
    - Nhập đủ thông tin -> Nút **Tính tiền** sáng lên.
    - Click **Tính tiền** -> Xuất MessageBox chi tiết hóa đơn, kích hoạt nút **Nhập lại** và **Thanh toán**.
    - Click **Thanh toán** -> Cộng dồn vào biến tích lũy tổng số khách và tổng doanh thu trong ngày, reset form sẵn sàng cho nhóm khách mới.

### 2.6. Bài Tập Về Nhà: Quản Lý Trả Phòng Khách Sạn Thanh Thanh
- **Form:** `FrmBaiTapVeNha_KhachSanThanhThanh.cs`
- **Class nghiệp vụ:** `HoaDonKhachSan.cs`
- **Chức năng:**
  - Nhập Họ tên, Địa chỉ, Số ngày ở (chỉ nhập số nguyên > 0).
  - Chọn Loại phòng (Phòng đơn: 300k/ngày, Phòng đôi: 350k/ngày, Phòng ba: 400k/ngày).
  - Chọn Tiện nghi (+10k/mỗi tiện nghi: Tivi, Internet, Máy nước nóng).
  - Chọn Dịch vụ (Karaoke: 50k, Ăn sáng: 15k/ngày * số ngày ở).
  - **Quy trình hoạt động:**
    - Khi nhập đủ thông tin -> Nút **Thanh toán** kích hoạt.
    - Click **Thanh toán** -> Tính thành tiền = Tiền phòng + Tiền tiện nghi + Tiền dịch vụ; hiển thị lên ô `Thành tiền` và lưu vào biến tổng kết ngày. Nút **Nhập mới** và **Tổng Kết Ngày** sáng lên.
    - Click **Tổng Kết Ngày** -> Xuất báo cáo tổng số lượt khách và tổng doanh thu trong ngày, reset biến tích lũy về 0.

---

## 3. KẾT QUẢ KIỂM THỬ TỰ ĐỘNG (XUNIT)
- Bộ 15 Test cases kiểm thử toàn diện các logic tính toán:
  - `TinhToanTests`: 3 passed.
  - `PhuongTrinhBacHaiTests`: 6 passed.
  - `MangSoNguyenTests`: 3 passed.
  - `HoaDonCafeTests`: 2 passed.
  - `HoaDonKhachSanTests`: 1 passed.
- **Tổng kết kiểm thử toàn Solution:** `43/43 Tests Passed` (100% thành công, 0 lỗi).

---

## 4. KẾT LUẬN
- Dự án đáp ứng 100% các yêu cầu từ lý thuyết, bài tập mẫu, bài tập tại lớp, bài tập nâng cao và bài tập về nhà theo đúng tài liệu thực hành `NNLTCS - Thuc Hanh 04d - BT WinForm Basic 2.pdf`.
- Cấu trúc thư mục sạch đẹp, mã nguồn được tổ chức module hóa, hỗ trợ mở trực tiếp trên VSCode, Visual Studio và biên dịch qua .NET CLI.
