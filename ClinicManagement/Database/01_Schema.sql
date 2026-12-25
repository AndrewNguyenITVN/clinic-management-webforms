/*
  01_Schema.sql - Tạo database ClinicDb và 9 bảng.
  CẢNH BÁO: chạy lại file này sẽ XÓA toàn bộ dữ liệu trong 9 bảng.

  Cách chạy (tại thư mục chứa file .sln):
  sqlcmd -S "(localdb)\MSSQLLocalDB" -d master -b -f 65001 -i ClinicManagement\Database\01_Schema.sql
*/
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. DATABASE
-- Collation tiếng Việt để ORDER BY họ tên đúng thứ tự (a, ă, â, b...).
IF DB_ID(N'ClinicDb') IS NULL
    CREATE DATABASE ClinicDb COLLATE Vietnamese_100_CI_AS;
GO

USE ClinicDb;
GO

-- Nếu USE thất bại thì bỏ qua phần còn lại, tránh xóa hay tạo bảng nhầm database.
IF DB_NAME() <> N'ClinicDb'
BEGIN
    RAISERROR(N'Không chuyển được sang ClinicDb, dừng script.', 16, 1);
    SET NOEXEC ON;
END
GO

-- 2. XÓA BẢNG CŨ: bảng con trước, bảng cha sau, vì khóa ngoại không cho xóa cha khi còn con.
DROP TABLE IF EXISTS dbo.NhatKyTruyCap;
DROP TABLE IF EXISTS dbo.ChiTietDonThuoc;
DROP TABLE IF EXISTS dbo.DonThuoc;
DROP TABLE IF EXISTS dbo.LuotKham;
DROP TABLE IF EXISTS dbo.Thuoc;
DROP TABLE IF EXISTS dbo.BenhNhan;
DROP TABLE IF EXISTS dbo.NguoiDung;
DROP TABLE IF EXISTS dbo.Khoa;
DROP TABLE IF EXISTS dbo.VaiTro;
GO

-- 3. TẠO BẢNG: bảng cha trước, bảng con sau.
CREATE TABLE dbo.VaiTro
(
    VaiTroId    INT IDENTITY(1,1) NOT NULL,
    TenVaiTro   VARCHAR(20)       NOT NULL,   -- Admin, TiepNhan, BacSi: dùng cho User.IsInRole
    CONSTRAINT PK_VaiTro PRIMARY KEY (VaiTroId),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE (TenVaiTro)
);

CREATE TABLE dbo.Khoa
(
    KhoaId      INT IDENTITY(1,1) NOT NULL,
    TenKhoa     NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Khoa PRIMARY KEY (KhoaId),
    CONSTRAINT UQ_Khoa_TenKhoa UNIQUE (TenKhoa)
);

CREATE TABLE dbo.NguoiDung
(
    NguoiDungId  INT IDENTITY(1,1) NOT NULL,
    TenDangNhap  VARCHAR(50)       NOT NULL,
    MatKhauHash  VARBINARY(32)     NOT NULL,  -- PBKDF2-SHA256 cho ra 32 byte
    MatKhauSalt  VARBINARY(16)     NOT NULL,
    HoTen        NVARCHAR(100)     NOT NULL,
    VaiTroId     INT               NOT NULL,
    KhoaId       INT               NULL,      -- NULL với admin và tiếp nhận
    DangHoatDong BIT               NOT NULL CONSTRAINT DF_NguoiDung_DangHoatDong DEFAULT (1),
    SoLanSai     INT               NOT NULL CONSTRAINT DF_NguoiDung_SoLanSai DEFAULT (0),
    KhoaDenLuc   DATETIME2(0)      NULL,      -- "khóa đến lúc": hết giờ này mới đăng nhập lại được
    CONSTRAINT PK_NguoiDung PRIMARY KEY (NguoiDungId),
    CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_NguoiDung_VaiTro FOREIGN KEY (VaiTroId) REFERENCES dbo.VaiTro (VaiTroId),
    CONSTRAINT FK_NguoiDung_Khoa FOREIGN KEY (KhoaId) REFERENCES dbo.Khoa (KhoaId),
    CONSTRAINT CK_NguoiDung_SoLanSai CHECK (SoLanSai >= 0)
);

CREATE TABLE dbo.BenhNhan
(
    BenhNhanId   INT IDENTITY(1,1) NOT NULL,
    MaBN         VARCHAR(10)       NOT NULL,  -- dạng BN000123
    HoTen        NVARCHAR(100)     NOT NULL,
    NgaySinh     DATE              NOT NULL,
    GioiTinh     NVARCHAR(5)       NOT NULL,
    SoDienThoai  VARCHAR(15)       NOT NULL,  -- kiểu chữ để giữ số 0 ở đầu
    DiaChi       NVARCHAR(200)     NULL,
    SoTheBHYT    VARCHAR(15)       NULL,
    NgayTao      DATETIME2(0)      NOT NULL CONSTRAINT DF_BenhNhan_NgayTao DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_BenhNhan PRIMARY KEY (BenhNhanId),
    CONSTRAINT UQ_BenhNhan_MaBN UNIQUE (MaBN),
    CONSTRAINT CK_BenhNhan_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác'))
);

CREATE TABLE dbo.LuotKham
(
    LuotKhamId   INT IDENTITY(1,1) NOT NULL,
    BenhNhanId   INT               NOT NULL,
    KhoaId       INT               NOT NULL,
    BacSiId      INT               NULL,      -- NULL khi chưa phân bác sĩ
    NgayKham     DATETIME2(0)      NOT NULL CONSTRAINT DF_LuotKham_NgayKham DEFAULT (SYSDATETIME()),
    LyDoKham     NVARCHAR(500)     NOT NULL,
    ChanDoan     NVARCHAR(500)     NULL,      -- chỉ có sau khi khám
    MaICD        VARCHAR(10)       NULL,
    TrangThai    TINYINT           NOT NULL CONSTRAINT DF_LuotKham_TrangThai DEFAULT (0),
    SoThuTu      INT               NOT NULL,
    CONSTRAINT PK_LuotKham PRIMARY KEY (LuotKhamId),
    CONSTRAINT FK_LuotKham_BenhNhan FOREIGN KEY (BenhNhanId) REFERENCES dbo.BenhNhan (BenhNhanId),
    CONSTRAINT FK_LuotKham_Khoa FOREIGN KEY (KhoaId) REFERENCES dbo.Khoa (KhoaId),
    CONSTRAINT FK_LuotKham_BacSi FOREIGN KEY (BacSiId) REFERENCES dbo.NguoiDung (NguoiDungId),
    -- 0 chờ khám, 1 đang khám, 2 đã khám, 3 hủy
    CONSTRAINT CK_LuotKham_TrangThai CHECK (TrangThai IN (0, 1, 2, 3)),
    CONSTRAINT CK_LuotKham_SoThuTu CHECK (SoThuTu > 0)
);

CREATE TABLE dbo.Thuoc
(
    ThuocId      INT IDENTITY(1,1) NOT NULL,
    TenThuoc     NVARCHAR(150)     NOT NULL,
    HoatChat     NVARCHAR(150)     NOT NULL,
    DonViTinh    NVARCHAR(20)      NOT NULL,
    DonGia       DECIMAL(18,2)     NOT NULL,  -- tiền phải chính xác, FLOAT gây sai số làm tròn
    TonKho       INT               NOT NULL CONSTRAINT DF_Thuoc_TonKho DEFAULT (0),
    CONSTRAINT PK_Thuoc PRIMARY KEY (ThuocId),
    CONSTRAINT CK_Thuoc_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CK_Thuoc_TonKho CHECK (TonKho >= 0)
);

CREATE TABLE dbo.DonThuoc
(
    DonThuocId   INT IDENTITY(1,1) NOT NULL,
    LuotKhamId   INT               NOT NULL,
    NgayKe       DATETIME2(0)      NOT NULL CONSTRAINT DF_DonThuoc_NgayKe DEFAULT (SYSDATETIME()),
    LoiDan       NVARCHAR(500)     NULL,
    CONSTRAINT PK_DonThuoc PRIMARY KEY (DonThuocId),
    CONSTRAINT UQ_DonThuoc_LuotKhamId UNIQUE (LuotKhamId),  -- mỗi lượt khám tối đa một đơn
    CONSTRAINT FK_DonThuoc_LuotKham FOREIGN KEY (LuotKhamId) REFERENCES dbo.LuotKham (LuotKhamId)
);

CREATE TABLE dbo.ChiTietDonThuoc
(
    ChiTietDonThuocId INT IDENTITY(1,1) NOT NULL,
    DonThuocId   INT               NOT NULL,
    ThuocId      INT               NOT NULL,
    SoLuong      INT               NOT NULL,
    DonGia       DECIMAL(18,2)     NOT NULL,  -- giá lúc kê đơn, để đơn cũ không đổi khi thuốc đổi giá
    CachDung     NVARCHAR(200)     NOT NULL,
    CONSTRAINT PK_ChiTietDonThuoc PRIMARY KEY (ChiTietDonThuocId),
    CONSTRAINT FK_ChiTietDonThuoc_DonThuoc FOREIGN KEY (DonThuocId) REFERENCES dbo.DonThuoc (DonThuocId),
    CONSTRAINT FK_ChiTietDonThuoc_Thuoc FOREIGN KEY (ThuocId) REFERENCES dbo.Thuoc (ThuocId),
    CONSTRAINT CK_ChiTietDonThuoc_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietDonThuoc_DonGia CHECK (DonGia >= 0)
);

CREATE TABLE dbo.NhatKyTruyCap
(
    NhatKyId     BIGINT IDENTITY(1,1) NOT NULL,  -- BIGINT vì nhật ký tăng rất nhanh
    NguoiDungId  INT               NOT NULL,
    HanhDong     NVARCHAR(50)      NOT NULL,
    BangLienQuan VARCHAR(50)       NOT NULL,
    BanGhiId     INT               NULL,
    ThoiGian     DATETIME2(0)      NOT NULL CONSTRAINT DF_NhatKyTruyCap_ThoiGian DEFAULT (SYSDATETIME()),
    DiaChiIP     VARCHAR(45)       NULL,         -- 45 ký tự đủ cho IPv6
    CONSTRAINT PK_NhatKyTruyCap PRIMARY KEY (NhatKyId),
    CONSTRAINT FK_NhatKyTruyCap_NguoiDung FOREIGN KEY (NguoiDungId) REFERENCES dbo.NguoiDung (NguoiDungId)
);
GO

-- 4. INDEX (PRIMARY KEY và UNIQUE đã tự có index; khóa ngoại thì không)
-- Báo cáo theo khoảng ngày, đếm lượt khám hôm nay.
CREATE INDEX IX_LuotKham_NgayKham ON dbo.LuotKham (NgayKham);
-- Danh sách chờ: lọc theo khoa của bác sĩ và trạng thái.
CREATE INDEX IX_LuotKham_KhoaId_TrangThai ON dbo.LuotKham (KhoaId, TrangThai);
-- Lịch sử khám của một bệnh nhân, lần gần nhất trước.
CREATE INDEX IX_LuotKham_BenhNhanId_NgayKham ON dbo.LuotKham (BenhNhanId, NgayKham DESC);
-- Tìm bệnh nhân và kiểm tra trùng số. Không UNIQUE vì cha mẹ có thể dùng chung số cho con.
CREATE INDEX IX_BenhNhan_SoDienThoai ON dbo.BenhNhan (SoDienThoai);
-- Nhật ký tăng rất nhanh và luôn được lọc theo khoảng ngày.
CREATE INDEX IX_NhatKyTruyCap_ThoiGian ON dbo.NhatKyTruyCap (ThoiGian);
GO

SELECT COUNT(*) AS SoBang FROM sys.tables;
GO
SET NOEXEC OFF;
GO
