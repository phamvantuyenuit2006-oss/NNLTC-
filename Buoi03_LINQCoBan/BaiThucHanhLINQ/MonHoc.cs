namespace BaiThucHanhLINQ;

/// <summary>
/// Đại diện cho đối tượng Môn học
/// </summary>
public class MonHoc
{
    public string MaMon { get; set; } = "";
    public string TenMon { get; set; } = "";
    public string He { get; set; } = "";
    public byte SoTiet { get; set; }

    public override string ToString()
    {
        return $"[{MaMon,-6}] {TenMon,-42} | Hệ: {(string.IsNullOrEmpty(He) ? "N/A" : He),-4} | Số tiết: {SoTiet,3}";
    }
}
