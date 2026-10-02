using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 6.2: Join và các toán tử tập hợp trên hai nguồn dữ liệu (MonHoc và He)
/// </summary>
public static class Bai62_JoinTapHop
{
    private static readonly List<MonHoc> dsMon = DuLieu.DS_Mon();
    private static readonly List<He> dsHe = DuLieu.DS_He();

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("             BÀI 6.2: JOIN VÀ CÁC TOÁN TỬ TẬP HỢP TRÊN HAI NGUỒN DỮ LIỆU        ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        CauA();
        CauB();
        CauC();
        CauD();
        CauE();
        CauF();
        CauG();
        CauH();
        CauI();
    }

    /// <summary>
    /// a. Dùng join (Inner Join) để liệt kê: Tên hệ, Mã môn, Tên môn
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Dùng inner join liệt kê: Tên hệ, Mã môn, Tên môn ---");

        // [Query Syntax]
        var queryA = from m in dsMon
                     join h in dsHe on m.He equals h.MaHe
                     select new
                     {
                         TenHe = h.TenHe,
                         MaMon = m.MaMon,
                         TenMon = m.TenMon
                     };

        // [Method Syntax]
        var methodA = dsMon.Join(dsHe,
                                 m => m.He,
                                 h => h.MaHe,
                                 (m, h) => new { TenHe = h.TenHe, MaMon = m.MaMon, TenMon = m.TenMon });

        foreach (var item in methodA)
        {
            Console.WriteLine($"   Hệ: {item.TenHe,-20} | [{item.MaMon,-6}] {item.TenMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// b. Liệt kê cả những hệ chưa có môn học (Left Outer Join: GroupJoin + DefaultIfEmpty)
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Liệt kê cả những hệ chưa có môn học (Left Outer Join) ---");

        // [Query Syntax]
        var queryB = from h in dsHe
                     join m in dsMon on h.MaHe equals m.He into gMon
                     from subM in gMon.DefaultIfEmpty()
                     select new
                     {
                         MaHe = h.MaHe,
                         TenHe = h.TenHe,
                         MaMon = subM?.MaMon ?? "(Chưa có môn)",
                         TenMon = subM?.TenMon ?? "(Chưa có môn học nào)"
                     };

        foreach (var item in queryB)
        {
            Console.WriteLine($"   [{item.MaHe,-4}] {item.TenHe,-20} | Mã MH: {item.MaMon,-6} | Tên MH: {item.TenMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// c. Liệt kê cả hệ chưa có môn học và môn học chưa khai báo hệ (Full Outer Join = Left Join U Right Join)
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Liệt kê cả hệ chưa có môn và môn học chưa khai báo hệ (Full Outer Join) ---");

        // 1. Left Join: Từ He -> Mon
        var leftJoin = from h in dsHe
                       join m in dsMon on h.MaHe equals m.He into gMon
                       from subM in gMon.DefaultIfEmpty()
                       select new
                       {
                           MaHe = h.MaHe,
                           TenHe = h.TenHe,
                           MaMon = subM?.MaMon ?? "(Trống)",
                           TenMon = subM?.TenMon ?? "(Trống)"
                       };

        // 2. Right Join: Từ Mon -> He
        var rightJoin = from m in dsMon
                        join h in dsHe on m.He equals h.MaHe into gHe
                        from subH in gHe.DefaultIfEmpty()
                        select new
                        {
                            MaHe = subH?.MaHe ?? "(Chưa gán)",
                            TenHe = subH?.TenHe ?? "(Chưa gán hệ)",
                            MaMon = m.MaMon,
                            TenMon = m.TenMon
                        };

        // 3. Hợp nhất bằng Union để tạo Full Outer Join
        var fullJoin = leftJoin.Union(rightJoin);

        foreach (var item in fullJoin)
        {
            Console.WriteLine($"   Hệ: [{item.MaHe,-8}] {item.TenHe,-22} | Mã: {item.MaMon,-6} | Tên: {item.TenMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// d. Chỉ liệt kê những hệ chưa có môn học và những môn học chưa khai báo hệ
    /// </summary>
    public static void CauD()
    {
        Console.WriteLine("--- Câu d: Chỉ liệt kê hệ chưa có môn học VÀ môn học chưa khai báo hệ ---");

        // 1. Hệ chưa có môn học nào
        var heChuaCoMon = from h in dsHe
                          where !dsMon.Any(m => m.He == h.MaHe)
                          select new { Loai = "Hệ chưa có môn", Ma = h.MaHe, Ten = h.TenHe };

        // 2. Môn học chưa được khai báo hệ (hoặc hệ không tồn tại trong DS Hệ)
        var monChuaCoHe = from m in dsMon
                          where string.IsNullOrEmpty(m.He) || !dsHe.Any(h => h.MaHe == m.He)
                          select new { Loai = "Môn chưa có hệ", Ma = m.MaMon, Ten = m.TenMon };

        var ketQua = heChuaCoMon.Union(monChuaCoHe);

        foreach (var item in ketQua)
        {
            Console.WriteLine($"   [{item.Loai,-18}] Mã: {item.Ma,-6} | Tên: {item.Ten}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// e. Lấy 5 môn học đầu tiên có số tiết giảm dần; hiển thị Tên hệ, Mã môn, Tên môn, Số tiết
    /// </summary>
    public static void CauE()
    {
        Console.WriteLine("--- Câu e: 5 môn học đầu tiên có số tiết giảm dần (Hiển thị Tên hệ, Mã môn, Tên môn, Số tiết) ---");

        var top5 = (from m in dsMon
                    join h in dsHe on m.He equals h.MaHe into gHe
                    from subH in gHe.DefaultIfEmpty()
                    orderby m.SoTiet descending
                    select new
                    {
                        TenHe = subH?.TenHe ?? "(Chưa có hệ)",
                        MaMon = m.MaMon,
                        TenMon = m.TenMon,
                        SoTiet = m.SoTiet
                    }).Take(5);

        int stt = 1;
        foreach (var item in top5)
        {
            Console.WriteLine($"   {stt++}. [{item.MaMon,-6}] {item.TenMon,-42} | Hệ: {item.TenHe,-18} | {item.SoTiet,3} tiết");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// f. Cho biết tổng số môn học của mỗi hệ: Mã hệ, Tên hệ, Tổng số môn
    /// </summary>
    public static void CauF()
    {
        Console.WriteLine("--- Câu f: Tổng số môn học của mỗi hệ (GroupJoin) ---");

        var thongKeHe = from h in dsHe
                        join m in dsMon on h.MaHe equals m.He into gMon
                        select new
                        {
                            MaHe = h.MaHe,
                            TenHe = h.TenHe,
                            TongSoMon = gMon.Count()
                        };

        foreach (var item in thongKeHe)
        {
            Console.WriteLine($"   Mã hệ: {item.MaHe,-4} | Tên hệ: {item.TenHe,-20} | Tổng số môn: {item.TongSoMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// g. Cho biết có bao nhiêu loại Số tiết khác nhau trong danh sách môn học
    /// </summary>
    public static void CauG()
    {
        Console.WriteLine("--- Câu g: Số lượng loại Số tiết khác nhau trong danh sách môn học ---");

        var loaiSoTiet = dsMon.Select(m => m.SoTiet).Distinct().OrderBy(t => t);
        int soLoai = loaiSoTiet.Count();

        Console.WriteLine($"-> Các mức số tiết phân biệt: [{string.Join(", ", loaiSoTiet)}]");
        Console.WriteLine($"-> Tổng số loại số tiết      : {soLoai}\n");
    }

    /// <summary>
    /// h. Tìm môn học đầu tiên có tên bắt đầu bằng “Lập trình”
    /// </summary>
    public static void CauH()
    {
        Console.WriteLine("--- Câu h: Môn học đầu tiên có tên bắt đầu bằng 'Lập trình' ---");

        var monDauTien = dsMon.FirstOrDefault(m => m.TenMon.StartsWith("Lập trình"));

        if (monDauTien != null)
        {
            Console.WriteLine($"-> Tìm thấy môn: {monDauTien}\n");
        }
        else
        {
            Console.WriteLine("-> Không tìm thấy môn phù hợp.\n");
        }
    }

    /// <summary>
    /// i. Liệt kê các môn theo từng hệ, đánh số thứ tự trong mỗi nhóm
    /// </summary>
    public static void CauI()
    {
        Console.WriteLine("--- Câu i: Liệt kê các môn theo từng hệ, đánh số thứ tự trong mỗi nhóm ---");

        var nhomTheoHe = dsMon.GroupBy(m => string.IsNullOrEmpty(m.He) ? "Chưa gán hệ" : m.He)
                              .Select(g => new
                              {
                                  He = g.Key,
                                  DanhSachDanhSo = g.Select((m, index) => new
                                  {
                                      STT = index + 1,
                                      MonHoc = m
                                  })
                              });

        foreach (var group in nhomTheoHe)
        {
            Console.WriteLine($"\n  === HỆ: {group.He} ===");
            foreach (var item in group.DanhSachDanhSo)
            {
                Console.WriteLine($"     {item.STT,2}. {item.MonHoc}");
            }
        }
        Console.WriteLine();
    }
}
