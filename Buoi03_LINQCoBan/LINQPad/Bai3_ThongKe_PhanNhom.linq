<Query Kind="Statements" />

// BÀI 3.1: THỐNG KÊ MẢNG SỐ
int[] mangSo = { 50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85 };
mangSo.Dump("Mảng số ban đầu");

// a. Tổng số, số chẵn, số lẻ
new {
    TongSo = mangSo.Count(),
    SoChan = mangSo.Count(n => n % 2 == 0),
    SoLe = mangSo.Count(n => n % 2 != 0)
}.Dump("3.1.a - Thống kê số lượng phần tử");

// b. Tổng giá trị, Max, Min
new {
    TongGiaTri = mangSo.Sum(),
    Max = mangSo.Max(),
    Min = mangSo.Min()
}.Dump("3.1.b - Tổng, Max, Min");

// c. Số giá trị khác nhau
new {
    DistinctValues = mangSo.Distinct(),
    CountDistinct = mangSo.Distinct().Count()
}.Dump("3.1.c - Các giá trị khác nhau");

// d. Phân nhóm theo số dư chia cho 5
mangSo.GroupBy(n => n % 5)
      .OrderBy(g => g.Key)
      .Select(g => new { SoDu = g.Key, SoLuong = g.Count(), PhanTu = g.ToList() })
      .Dump("3.1.d - Phân nhóm theo số dư chia 5");

// BÀI 3.2: THỐNG KÊ MẢNG CHUỖI
string[] monAn = {
    "Bún bò Huế", "Hủ tiếu heo", "Bánh canh", "Bánh mì",
    "Nước Cà phê", "Mì quảng", "Cơm tấm", "Nước Chanh dây", "Mì xào",
    "Bún riêu", "Bánh cuốn", "Mì gói", "Bún chả", "Hủ tiếu Nam vang"
};
monAn.Dump("Danh sách món ăn");

// a. Ngắn nhất và dài nhất
int minLen = monAn.Min(s => s.Length);
int maxLen = monAn.Max(s => s.Length);
new {
    NganNhat = monAn.Where(s => s.Length == minLen),
    DaiNhat = monAn.Where(s => s.Length == maxLen)
}.Dump("3.2.a - Món ngắn nhất & dài nhất");

// b. Phân nhóm theo từ đầu tiên
monAn.GroupBy(s => s.Trim().Split(' ')[0])
     .OrderBy(g => g.Key)
     .Select(g => new { TuDau = g.Key, SoLuong = g.Count(), MonAn = g.ToList() })
     .Dump("3.2.b - Phân nhóm theo từ đầu tiên");

// c. Đếm số món có từ đầu là "Bánh"
monAn.Count(s => s.Trim().Split(' ')[0] == "Bánh").Dump("3.2.c - Số món bắt đầu bằng 'Bánh'");
