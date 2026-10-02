using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 5.1: Truy vấn cơ bản trên List<MonHoc>
/// </summary>
public static class Bai51_TruyVanMonHoc
{
    private static readonly List<MonHoc> dsMon = DuLieu.DS_Mon();

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("               BÀI 5.1: TRUY VẤN CƠ BẢN TRÊN LIST<MONHOC>                       ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        CauA();
        CauB();
        CauC();
        CauD();
    }

    /// <summary>
    /// a. Liệt kê tên các môn học bắt đầu bằng “Lập trình”
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Tên các môn học bắt đầu bằng 'Lập trình' ---");

        // [Query Syntax]
        var queryA = from m in dsMon
                     where m.TenMon.StartsWith("Lập trình")
                     select m.TenMon;

        // [Method Syntax]
        var methodA = dsMon.Where(m => m.TenMon.StartsWith("Lập trình"))
                           .Select(m => m.TenMon);

        Console.WriteLine("-> [Danh sách tên môn]:");
        foreach (var ten in methodA)
        {
            Console.WriteLine($"   - {ten}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// b. Liệt kê các môn thuộc hệ “CD”, sắp xếp số tiết giảm dần rồi mã môn tăng dần
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Môn thuộc hệ 'CD', sắp xếp Số tiết giảm dần rồi Mã môn tăng dần ---");

        // [Query Syntax]
        var queryB = from m in dsMon
                     where m.He == "CD"
                     orderby m.SoTiet descending, m.MaMon ascending
                     select m;

        // [Method Syntax]
        var methodB = dsMon.Where(m => m.He == "CD")
                           .OrderByDescending(m => m.SoTiet)
                           .ThenBy(m => m.MaMon);

        Console.WriteLine("-> [Kết quả]:");
        foreach (var m in methodB)
        {
            Console.WriteLine($"   {m}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// c. Liệt kê các môn có tên chứa từ “web”, chỉ lấy Tên môn và Hệ
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Các môn có tên chứa từ 'web' (chỉ lấy Tên môn và Hệ) ---");

        // [Query Syntax]
        var queryC = from m in dsMon
                     where m.TenMon.ToLower().Contains("web")
                     select new { m.TenMon, m.He };

        // [Method Syntax]
        var methodC = dsMon.Where(m => m.TenMon.ToLower().Contains("web"))
                           .Select(m => new { m.TenMon, m.He });

        Console.WriteLine("-> [Kết quả]:");
        foreach (var item in methodC)
        {
            Console.WriteLine($"   Tên môn: {item.TenMon,-45} | Hệ: {item.He}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// d. Liệt kê các môn thuộc hệ “KTV”, sắp xếp tăng dần theo Mã môn
    /// </summary>
    public static void CauD()
    {
        Console.WriteLine("--- Câu d: Môn thuộc hệ 'KTV', sắp xếp tăng dần theo Mã môn ---");

        // [Query Syntax]
        var queryD = from m in dsMon
                     where m.He == "KTV"
                     orderby m.MaMon ascending
                     select m;

        // [Method Syntax]
        var methodD = dsMon.Where(m => m.He == "KTV")
                           .OrderBy(m => m.MaMon);

        Console.WriteLine("-> [Kết quả]:");
        foreach (var m in methodD)
        {
            Console.WriteLine($"   {m}");
        }
        Console.WriteLine();
    }
}
