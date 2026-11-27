using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ITFitness.Controllers;

public sealed record HoaDonHienThi(
    int MaHoaDon,
    DateTime NgayLap,
    string HoiVien,
    string GoiTap,
    decimal SoTien,
    string PhuongThucThanhToan);

[Authorize]
public class HoaDonController(
    IConfiguration configuration,
    ILogger<HoaDonController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int? id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT hd.MaHoaDon, hd.NgayLap, hv.HoTen, gt.TenGoi,
                   hd.SoTien, hd.PhuongThucThanhToan
            FROM dbo.HoaDon AS hd
            JOIN dbo.HoiVien AS hv ON hv.MaHoiVien = hd.MaHoiVien
            JOIN dbo.GoiTap AS gt ON gt.MaGoiTap = hd.MaGoiTap
            ORDER BY hd.MaHoaDon DESC;
            """;

        var hoaDons = new List<HoaDonHienThi>();

        try
        {
            await using var connection = new SqlConnection(
                configuration.GetConnectionString("ITFitnessDb"));
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                hoaDons.Add(new HoaDonHienThi(
                    reader.GetInt32(0),
                    reader.GetDateTime(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDecimal(4),
                    reader.GetString(5)));
            }

            if (id.HasValue)
            {
                var chiTiet = hoaDons.Find(hoaDon => hoaDon.MaHoaDon == id.Value);
                if (chiTiet is null)
                {
                    return NotFound();
                }

                ViewData["ChiTiet"] = chiTiet;
            }
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Không tải được danh sách hóa đơn.");
            ViewData["Loi"] = "Không tải được hóa đơn từ SQL Server.";
        }

        return View(hoaDons);
    }
}