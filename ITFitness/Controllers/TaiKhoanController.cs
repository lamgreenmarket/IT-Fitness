using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ITFitness.Controllers;

public class TaiKhoanController(
    IConfiguration configuration,
    ILogger<TaiKhoanController> logger) : Controller
{
    [HttpGet]
    public IActionResult DangNhap()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(
        string? tenDangNhap,
        string? matKhau,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) ||
            string.IsNullOrEmpty(matKhau))
        {
            ModelState.AddModelError("", "Vui lòng nhập tên đăng nhập và mật khẩu.");
            return View();
        }

        const string sql = """
            SELECT MaTaiKhoan, TenDangNhap, MatKhauBam
            FROM dbo.TaiKhoan
            WHERE TenDangNhap = @TenDangNhap;
            """;

        try
        {
            await using var connection = new SqlConnection(
                configuration.GetConnectionString("ITFitnessDb"));
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar, 50)
                .Value = tenDangNhap.Trim();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                var maTaiKhoan = reader.GetInt32(0);
                var tenTaiKhoan = reader.GetString(1);
                var matKhauBam = reader.GetString(2);
                var hasher = new PasswordHasher<string>();

                var ketQua = hasher.VerifyHashedPassword(
                    tenTaiKhoan, matKhauBam, matKhau);

                if (ketQua != PasswordVerificationResult.Failed)
                {
                    var identity = new ClaimsIdentity(
                        new[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, maTaiKhoan.ToString()),
                            new Claim(ClaimTypes.Name, tenTaiKhoan)
                        },
                        "ITFitnessCookie");

                    await HttpContext.SignInAsync(
                        "ITFitnessCookie", new ClaimsPrincipal(identity));

                    return RedirectToAction("Index", "BanGoiTap");
                }
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu chưa đúng.");
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Không truy cập được cơ sở dữ liệu khi đăng nhập.");
            ModelState.AddModelError("", "Không kết nối được cơ sở dữ liệu. Vui lòng thử lại.");
        }

        return View();
    }
}