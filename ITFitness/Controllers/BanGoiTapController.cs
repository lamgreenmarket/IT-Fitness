using ITFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
namespace ITFitness.Controllers;

[Authorize]
public class BanGoiTapController : Controller
{
    private readonly string _connectionString;
    private readonly ILogger<BanGoiTapController> _logger;

    public BanGoiTapController(
        IConfiguration configuration,
        ILogger<BanGoiTapController> logger)
    {
        _connectionString = configuration.GetConnectionString("ITFitnessDb")
            ?? throw new InvalidOperationException(
                "Thiếu chuỗi kết nối ConnectionStrings:ITFitnessDb.");
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new BanGoiTapViewModel();

        const string sql = """
            SELECT MaHoiVien, HoTen
            FROM dbo.HoiVien
            ORDER BY MaHoiVien;

            SELECT MaGoiTap, TenGoi, Gia
            FROM dbo.GoiTap
            ORDER BY MaGoiTap;
            """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                model.HoiViens.Add(new HoiVienLuaChon(
                    reader.GetInt32(0), reader.GetString(1)));
            }

            await reader.NextResultAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                model.GoiTaps.Add(new GoiTapLuaChon(
                    reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
            }
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Không đọc được dữ liệu bán gói tập.");
            model.ThongBaoLoi = "Không tải được dữ liệu từ SQL Server.";
        }

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhanThuTien(
    int? maHoiVien,
    int? maGoiTap,
    CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid ||
            maHoiVien is null or <= 0 ||
            maGoiTap is null or <= 0)
        {
            TempData["LoiHoaDon"] = "Vui lòng chọn hội viên và gói tập.";
            return RedirectToAction(nameof(Index));
        }

        var maNhanVien = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(maNhanVien, out var maTaiKhoan) || maTaiKhoan <= 0)
        {
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        const string sql = """
        INSERT INTO dbo.HoaDon
            (MaHoiVien, MaGoiTap, MaTaiKhoan, SoTien)
        OUTPUT INSERTED.MaHoaDon
        SELECT hv.MaHoiVien, gt.MaGoiTap, tk.MaTaiKhoan, gt.Gia
        FROM dbo.HoiVien AS hv
        CROSS JOIN dbo.GoiTap AS gt
        CROSS JOIN dbo.TaiKhoan AS tk
        WHERE hv.MaHoiVien = @MaHoiVien
          AND gt.MaGoiTap = @MaGoiTap
          AND tk.MaTaiKhoan = @MaTaiKhoan;
        """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@MaHoiVien", SqlDbType.Int).Value = maHoiVien.Value;
            command.Parameters.Add("@MaGoiTap", SqlDbType.Int).Value = maGoiTap.Value;
            command.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;

            var ketQua = await command.ExecuteScalarAsync(cancellationToken);

            if (ketQua is int maHoaDon)
            {
                TempData["ThanhCongHoaDon"] = $"Đã lưu hóa đơn HD{maHoaDon:D3}.";
            }
            else
            {
                TempData["LoiHoaDon"] = "Hội viên, gói tập hoặc tài khoản không còn hợp lệ.";
            }
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Lỗi khi lưu hóa đơn bán gói tập.");
            TempData["LoiHoaDon"] = "Không xác nhận được kết quả lưu. Hãy kiểm tra hóa đơn trước khi thử lại.";
        }

        return RedirectToAction(nameof(Index));
    }
}