<Query Kind="Statements" />

// BÀI 2.1: TRUY VẤN MẢNG SỐ NGUYÊN
int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0 };
mangSo.Dump("Mảng số ban đầu");

// a. Liệt kê các phần tử chia hết cho 4 và 3
var cau21_a = from n in mangSo where n % 4 == 0 && n % 3 == 0 select n;
cau21_a.Dump("2.1.a - Chia hết cho 4 và 3");

// b. Liệt kê các phần tử nhỏ hơn hoặc bằng 3
var cau21_b = mangSo.Where(n => n <= 3);
cau21_b.Dump("2.1.b - Nhỏ hơn hoặc bằng 3");

// c. Tạo dãy mới: số chẵn chia đôi, số lẻ giữ nguyên
var cau21_c = mangSo.Select(n => n % 2 == 0 ? n / 2 : n);
cau21_c.Dump("2.1.c - Dãy mới (Chẵn chia đôi, lẻ giữ nguyên)");

// BÀI 2.2: TRUY VẤN MẢNG CHUỖI
string[] mangChuoi = { "đầu", "lòng", "hai", "ả", "tố", "nga", "Thúy", "Kiều", "là", "chị", "em", "là", "Thúy", "Vân" };
mangChuoi.Dump("Mảng chuỗi ban đầu");

// a. Có 4 ký tự, sắp xếp tăng dần theo ký tự đầu tiên
var cau22_a = mangChuoi.Where(s => s.Length == 4).OrderBy(s => s[0]);
cau22_a.Dump("2.2.a - 4 ký tự, sắp tăng theo ký tự đầu");

// b. Dạng: <chữ thường> - <CHỮ HOA>
var cau22_b = mangChuoi.Select(s => $"{s.ToLower()} - {s.ToUpper()}");
cau22_b.Dump("2.2.b - <thường> - <HOA>");

// c. Chứa ký tự 'u'
var cau22_c = mangChuoi.Where(s => s.ToLower().Contains('u'));
cau22_c.Dump("2.2.c - Có chứa 'u'");

// d. Từ bắt đầu bằng chữ in hoa
var cau22_d = mangChuoi.Where(s => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]));
cau22_d.Dump("2.2.d - Bắt đầu bằng chữ in hoa");
