IF DB_ID(N'ITFitnessDB') IS NULL
    CREATE DATABASE ITFitnessDB;
GO

USE ITFitnessDB;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan (
        MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
        TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
        MatKhauBam NVARCHAR(255) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.HoiVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoiVien (
        MaHoiVien INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.GoiTap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GoiTap (
        MaGoiTap INT IDENTITY(1,1) PRIMARY KEY,
        TenGoi NVARCHAR(100) NOT NULL UNIQUE,
        LoaiGoi NVARCHAR(10) NOT NULL CHECK (LoaiGoi IN (N'Gym', N'Yoga')),
        ThoiHanThang INT NOT NULL CHECK (ThoiHanThang > 0),
        Gia DECIMAL(18,2) NOT NULL CHECK (Gia > 0)
    );
END;

IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoaDon (
        MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
        NgayLap DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        MaHoiVien INT NOT NULL REFERENCES dbo.HoiVien(MaHoiVien),
        MaGoiTap INT NOT NULL REFERENCES dbo.GoiTap(MaGoiTap),
        MaTaiKhoan INT NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
        SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien > 0),
        PhuongThucThanhToan NVARCHAR(30) NOT NULL DEFAULT N'Tiền mặt'
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HoiVien WHERE HoTen = N'An')
    INSERT INTO dbo.HoiVien (HoTen) VALUES (N'An');

IF NOT EXISTS (SELECT 1 FROM dbo.HoiVien WHERE HoTen = N'Bình')
    INSERT INTO dbo.HoiVien (HoTen) VALUES (N'Bình');

IF NOT EXISTS (SELECT 1 FROM dbo.GoiTap WHERE TenGoi = N'Gym 1 tháng')
    INSERT INTO dbo.GoiTap (TenGoi, LoaiGoi, ThoiHanThang, Gia)
    VALUES (N'Gym 1 tháng', N'Gym', 1, 300000);

IF NOT EXISTS (SELECT 1 FROM dbo.GoiTap WHERE TenGoi = N'Yoga 1 tháng')
    INSERT INTO dbo.GoiTap (TenGoi, LoaiGoi, ThoiHanThang, Gia)
    VALUES (N'Yoga 1 tháng', N'Yoga', 1, 400000);

SELECT MaHoiVien, HoTen FROM dbo.HoiVien ORDER BY MaHoiVien;
SELECT MaGoiTap, TenGoi, Gia FROM dbo.GoiTap ORDER BY MaGoiTap;
GO

IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'nhanvien'
)
BEGIN
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauBam)
    VALUES (
        N'nhanvien',
        N'AQAAAAIAAYagAAAAEHqYWszaZ6skvXy5Twv9MKLUXM6XNi9+fJrnb+t5oZ5Q86bHIjHdoUbzMo23wE5uUQ=='
    );
END;
GO