using System;
using System.Linq;

namespace BaiThucHanhLINQ;

/// <summary>
/// Bài 2.2: Truy vấn mảng chuỗi
/// Cho mảng: string[] mangChuoi = { "đầu", "lòng", "hai", "ả", "tố", "nga", "Thúy", "Kiều", "là", "chị", "em", "là", "Thúy", "Vân" };
/// </summary>
public static class Bai22_MangChuoi
{
    private static readonly string[] mangChuoi = {
        "đầu", "lòng", "hai", "ả", "tố", "nga",
        "Thúy", "Kiều", "là", "chị", "em", "là", "Thúy", "Vân"
    };

    public static void ChayBaiTap()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("                    BÀI 2.2: TRUY VẤN MẢNG CHUỖI                                ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        Console.WriteLine($"Mảng chuỗi ban đầu: [{string.Join(", ", mangChuoi)}]\n");

        CauA();
        CauB();
        CauC();
        CauD();
    }

    /// <summary>
    /// a. Liệt kê các phần tử có 4 ký tự và sắp xếp tăng dần theo ký tự đầu tiên
    /// </summary>
    public static void CauA()
    {
        Console.WriteLine("--- Câu a: Phần tử có 4 ký tự, sắp xếp tăng dần theo ký tự đầu tiên ---");

        // [Query Syntax]
        var queryA = from s in mangChuoi
                     where s.Length == 4
                     orderby s[0]
                     select s;

        // [Method Syntax]
        var methodA = mangChuoi.Where(s => s.Length == 4)
                               .OrderBy(s => s[0]);

        Console.WriteLine($"-> [Query Syntax] : {string.Join(", ", queryA)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(", ", methodA)}\n");
    }

    /// <summary>
    /// b. Biến đổi mỗi phần tử thành dạng: <chữ thường> - <CHỮ HOA>
    /// </summary>
    public static void CauB()
    {
        Console.WriteLine("--- Câu b: Biến đổi dạng <chữ thường> - <CHỮ HOA> ---");

        // [Query Syntax]
        var queryB = from s in mangChuoi
                     select $"{s.ToLower()} - {s.ToUpper()}";

        // [Method Syntax]
        var methodB = mangChuoi.Select(s => $"{s.ToLower()} - {s.ToUpper()}");

        Console.WriteLine("-> [Query Syntax]:");
        foreach (var item in queryB)
        {
            Console.WriteLine($"   {item}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// c. Liệt kê các phần tử có chứa ký tự 'u' (hoặc 'u'/'U')
    /// </summary>
    public static void CauC()
    {
        Console.WriteLine("--- Câu c: Liệt kê các phần tử có chứa ký tự 'u' ---");

        // [Query Syntax]
        var queryC = from s in mangChuoi
                     where s.ToLower().Contains('u')
                     select s;

        // [Method Syntax]
        var methodC = mangChuoi.Where(s => s.ToLower().Contains('u'));

        Console.WriteLine($"-> [Query Syntax] : {string.Join(", ", queryC)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(", ", methodC)}\n");
    }

    /// <summary>
    /// d. Liệt kê các từ “Thúy Kiều Thúy Vân” bằng cách chọn các phần tử bắt đầu bằng chữ in hoa
    /// </summary>
    public static void CauD()
    {
        Console.WriteLine("--- Câu d: Các phần tử bắt đầu bằng chữ in hoa ---");

        // [Query Syntax]
        var queryD = from s in mangChuoi
                     where !string.IsNullOrEmpty(s) && char.IsUpper(s[0])
                     select s;

        // [Method Syntax]
        var methodD = mangChuoi.Where(s => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]));

        Console.WriteLine($"-> [Query Syntax] : {string.Join(" ", queryD)}");
        Console.WriteLine($"-> [Method Syntax]: {string.Join(" ", methodD)}\n");
    }
}
