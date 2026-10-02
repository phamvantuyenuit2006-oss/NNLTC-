using System;
using System.Text;

namespace BaiThucHanhLINQ;

class Program
{
    static void Main(string[] args)
    {
        // Cấu hình mã hóa UTF-8 để hiển thị tiếng Việt có dấu chuẩn xác trên console
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("================================================================================");
        Console.WriteLine("          BÁO CÁO THỰC HÀNH 03: TRUY VẤN DỮ LIỆU VỚI LINQ CƠ BẢN                ");
        Console.WriteLine("          Sinh viên: Phạm Văn Tuyên                                             ");
        Console.WriteLine("          Ngôn ngữ lập trình trong C# (.NET 10 / C# 14)                         ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();
        Console.WriteLine();

        if (args.Length > 0 && args[0].ToLower() == "--all")
        {
            ChayTatCaBaiTap();
            return;
        }

        // Chạy tuần tự tất cả các bài tập theo yêu cầu đề bài
        ChayTatCaBaiTap();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("================================================================================");
        Console.WriteLine("              HOÀN THÀNH TẤT CẢ CÁC BÀI TẬP THỰC HÀNH LINQ                      ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();
    }

    /// <summary>
    /// Chạy lần lượt các hàm bài tập theo đúng gợi ý tổ chức chương trình của đề bài
    /// </summary>
    static void ChayTatCaBaiTap()
    {
        // Bài 2.1: LINQ trên mảng số
        Bai21();

        // Bài 2.2: LINQ trên mảng chuỗi
        Bai22();

        // Bài 3.1: Thống kê mảng số
        Bai31();

        // Bài 3.2: Thống kê mảng chuỗi
        Bai32();

        // Bài 5.1: Truy vấn cơ bản List<MonHoc>
        Bai51();

        // Bài 5.2: Thống kê List<MonHoc>
        Bai52();

        // Bài 6.2: Join hai nguồn dữ liệu
        Bai62();
    }

    static void Bai21() => Bai21_MangSo.ChayBaiTap();
    static void Bai22() => Bai22_MangChuoi.ChayBaiTap();
    static void Bai31() => Bai31_ThongKeSo.ChayBaiTap();
    static void Bai32() => Bai32_ThongKeChuoi.ChayBaiTap();
    static void Bai51() => Bai51_TruyVanMonHoc.ChayBaiTap();
    static void Bai52() => Bai52_ThongKeMonHoc.ChayBaiTap();
    static void Bai62() => Bai62_JoinTapHop.ChayBaiTap();
}
