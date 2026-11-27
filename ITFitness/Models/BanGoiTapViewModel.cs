namespace ITFitness.Models;

public sealed record HoiVienLuaChon(int MaHoiVien, string HoTen);

public sealed record GoiTapLuaChon(int MaGoiTap, string TenGoi, decimal Gia);

public sealed class BanGoiTapViewModel
{
    public List<HoiVienLuaChon> HoiViens { get; } = new();
    public List<GoiTapLuaChon> GoiTaps { get; } = new();
    public string? ThongBaoLoi { get; set; }
}