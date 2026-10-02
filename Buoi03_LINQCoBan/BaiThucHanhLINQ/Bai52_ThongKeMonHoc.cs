using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 5.2: Thống kê và phân nhóm trên List<MonHoc>
/// </summary>
public static class Bai52_ThongKeMonHoc
{
    private static readonly List<MonHoc> dsMon = DuLieu.DS_Mon();

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("             BÀI 5.2: THỐNG KÊ VÀ PHÂN NHÓM TRÊN LIST<MONHOC>                   ");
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
        CauJ();
        CauK();
    }

    /// <summary>
    /// a. Cho biết tổng số môn hiện có
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Tổng số môn hiện có ---");
        int tongSoMon = dsMon.Count();
        Console.WriteLine($"-> Tổng số môn: {tongSoMon}\n");
    }

    /// <summary>
    /// b. Đếm số môn có tên bắt đầu bằng “Lập trình”
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Số môn có tên bắt đầu bằng 'Lập trình' ---");
        int soMonLapTrinh = dsMon.Count(m => m.TenMon.StartsWith("Lập trình"));
        Console.WriteLine($"-> Số môn bắt đầu bằng 'Lập trình': {soMonLapTrinh}\n");
    }

    /// <summary>
    /// c. Tính tổng số tiết của hệ Kỹ thuật viên (KTV)
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Tổng số tiết của hệ Kỹ thuật viên (KTV) ---");
        int tongTietKTV = dsMon.Where(m => m.He == "KTV").Sum(m => (int)m.SoTiet);
        Console.WriteLine($"-> Tổng số tiết hệ KTV: {tongTietKTV} tiết\n");
    }

    /// <summary>
    /// d. Cho biết tổng số môn của mỗi hệ: Hệ, Tổng số môn
    /// </summary>
    public static void CauD()
    {
        Console.WriteLine("--- Câu d: Tổng số môn của mỗi hệ ---");

        var kq = from m in dsMon
                 group m by (string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He) into g
                 select new { He = g.Key, TongSoMon = g.Count() };

        foreach (var item in kq)
        {
            Console.WriteLine($"   Hệ: {item.He,-14} | Số lượng môn: {item.TongSoMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// e. Nhóm theo Số tiết; in Số tiết và Tổng số môn, sắp xếp giảm dần theo Số tiết
    /// </summary>
    public static void CauE()
    {
        Console.WriteLine("--- Câu e: Nhóm theo Số tiết, sắp xếp giảm dần theo Số tiết ---");

        var kq = from m in dsMon
                 group m by m.SoTiet into g
                 orderby g.Key descending
                 select new { SoTiet = g.Key, TongSoMon = g.Count() };

        foreach (var item in kq)
        {
            Console.WriteLine($"   Số tiết: {item.SoTiet,3} | Tổng số môn: {item.TongSoMon}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// f. Cho biết thông tin môn học có số tiết cao nhất
    /// </summary>
    public static void CauF()
    {
        Console.WriteLine("--- Câu f: Thông tin môn học có số tiết cao nhất ---");

        byte maxTiet = dsMon.Max(m => m.SoTiet);
        var monCaoNhat = dsMon.Where(m => m.SoTiet == maxTiet);

        Console.WriteLine($"-> Số tiết cao nhất: {maxTiet} tiết");
        foreach (var m in monCaoNhat)
        {
            Console.WriteLine($"   {m}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// g. Thống kê theo Hệ: tổng số môn, tổng số tiết, số tiết cao nhất, số tiết thấp nhất
    /// </summary>
    public static void CauG()
    {
        Console.WriteLine("--- Câu g: Thống kê theo Hệ (Tổng môn, Tổng tiết, Max tiết, Min tiết) ---");

        var kq = from m in dsMon
                 group m by (string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He) into g
                 select new
                 {
                     He = g.Key,
                     TongSoMon = g.Count(),
                     TongSoTiet = g.Sum(x => (int)x.SoTiet),
                     MaxTiet = g.Max(x => x.SoTiet),
                     MinTiet = g.Min(x => x.SoTiet)
                 };

        foreach (var item in kq)
        {
            Console.WriteLine($"   Hệ: {item.He,-14} | Tổng môn: {item.TongSoMon,2} | Tổng tiết: {item.TongSoTiet,3} | Max: {item.MaxTiet,3} | Min: {item.MinTiet,3}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// h. Liệt kê các môn học được phân nhóm theo Hệ
    /// </summary>
    public static void CauH()
    {
        Console.WriteLine("--- Câu h: Liệt kê các môn học được phân nhóm theo Hệ ---");

        var nhomTheoHe = from m in dsMon
                         group m by (string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He) into g
                         select g;

        foreach (var g in nhomTheoHe)
        {
            Console.WriteLine($"\n  === HỆ: {g.Key} ({g.Count()} môn) ===");
            foreach (var m in g)
            {
                Console.WriteLine($"     {m}");
            }
        }
        Console.WriteLine();
    }

    /// <summary>
    /// i. Liệt kê các môn học được phân nhóm theo Số tiết và tăng dần theo Số tiết
    /// </summary>
    public static void CauI()
    {
        Console.WriteLine("--- Câu i: Liệt kê môn học phân nhóm theo Số tiết (tăng dần) ---");

        var nhomTheoTiet = from m in dsMon
                           group m by m.SoTiet into g
                           orderby g.Key ascending
                           select g;

        foreach (var g in nhomTheoTiet)
        {
            Console.WriteLine($"\n  === SỐ TIẾT: {g.Key} tiết ({g.Count()} môn) ===");
            foreach (var m in g)
            {
                Console.WriteLine($"     {m}");
            }
        }
        Console.WriteLine();
    }

    /// <summary>
    /// j. Với hệ KTV, phân nhóm theo học phần HP2, HP3, HP4, HP5; sắp xếp theo Mã môn
    /// </summary>
    public static void CauJ()
    {
        Console.WriteLine("--- Câu j: Hệ KTV phân nhóm theo học phần (HP2, HP3, HP4, HP5) ---");

        var nhomKTV = from m in dsMon
                      where m.He == "KTV"
                      let hocPhan = m.MaMon.Contains('_') ? m.MaMon.Split('_')[0] : m.MaMon
                      group m by hocPhan into g
                      orderby g.Key
                      select new
                      {
                          HocPhan = g.Key,
                          DanhSachMon = g.OrderBy(x => x.MaMon)
                      };

        foreach (var g in nhomKTV)
        {
            Console.WriteLine($"\n  === Học phần {g.HocPhan} ===");
            foreach (var m in g.DanhSachMon)
            {
                Console.WriteLine($"     {m}");
            }
        }
        Console.WriteLine();
    }

    /// <summary>
    /// k. Phân nhóm theo Hệ, chỉ lấy các môn có Số tiết > 40; trong mỗi nhóm sắp xếp theo Mã môn
    /// </summary>
    public static void CauK()
    {
        Console.WriteLine("--- Câu k: Phân nhóm theo Hệ cho các môn có Số tiết > 40, sắp xếp theo Mã môn ---");

        var nhomTietLonHon40 = from m in dsMon
                               where m.SoTiet > 40
                               group m by (string.IsNullOrEmpty(m.He) ? "(Chưa gán hệ)" : m.He) into g
                               select new
                               {
                                   He = g.Key,
                                   DanhSachMon = g.OrderBy(x => x.MaMon)
                               };

        foreach (var g in nhomTietLonHon40)
        {
            Console.WriteLine($"\n  === HỆ: {g.He} ===");
            foreach (var m in g.DanhSachMon)
            {
                Console.WriteLine($"     {m}");
            }
        }
        Console.WriteLine();
    }
}
