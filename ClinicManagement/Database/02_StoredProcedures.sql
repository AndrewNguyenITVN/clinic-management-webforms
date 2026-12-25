/*
  02_StoredProcedures.sql - Stored procedure cho bệnh nhân, khoa, người dùng, thống kê.
  Chạy lại nhiều lần được, không ảnh hưởng dữ liệu.

  Cách chạy (tại thư mục chứa file .sln, sau 01_Schema.sql):
  sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\02_StoredProcedures.sql

  Tiền tố usp_ thay cho sp_: SQL Server tìm tên sp_ trong database master trước.
*/
USE ClinicDb;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Tìm theo họ tên, mã BN hoặc số điện thoại; chỉ trả về đúng một trang.
CREATE OR ALTER PROCEDURE dbo.usp_BenhNhan_TimKiem
    @TuKhoa         NVARCHAR(100) = NULL,
    @Trang          INT = 1,
    @KichThuocTrang INT = 20,
    @TongSoDong     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @TuKhoa = LTRIM(RTRIM(ISNULL(@TuKhoa, N'')));
    IF @Trang IS NULL OR @Trang < 1 SET @Trang = 1;
    IF @KichThuocTrang IS NULL OR @KichThuocTrang NOT BETWEEN 1 AND 100 SET @KichThuocTrang = 20;

    -- %, _ và [ là ký tự đặc biệt của LIKE; thêm \ để tìm đúng chữ người dùng gõ.
    DECLARE @Mau NVARCHAR(210) =
        REPLACE(REPLACE(REPLACE(REPLACE(@TuKhoa, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') + N'%';

    -- Collation CI_AI bỏ qua dấu: gõ "nguyen" vẫn ra "Nguyễn" (riêng đ và d vẫn khác nhau).
    SELECT @TongSoDong = COUNT(*)
    FROM dbo.BenhNhan
    WHERE @TuKhoa = N''
       OR MaBN LIKE @Mau ESCAPE N'\'
       OR SoDienThoai LIKE @Mau ESCAPE N'\'
       OR HoTen COLLATE Latin1_General_100_CI_AI LIKE N'%' + @Mau ESCAPE N'\';

    SELECT BenhNhanId, MaBN, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, SoTheBHYT, NgayTao
    FROM dbo.BenhNhan
    WHERE @TuKhoa = N''
       OR MaBN LIKE @Mau ESCAPE N'\'
       OR SoDienThoai LIKE @Mau ESCAPE N'\'
       OR HoTen COLLATE Latin1_General_100_CI_AI LIKE N'%' + @Mau ESCAPE N'\'
    ORDER BY BenhNhanId DESC    -- cột duy nhất, để không dòng nào bị lặp hay sót giữa các trang
    OFFSET (@Trang - 1) * @KichThuocTrang ROWS
    FETCH NEXT @KichThuocTrang ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BenhNhan_LayTheoId
    @BenhNhanId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT BenhNhanId, MaBN, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, SoTheBHYT, NgayTao
    FROM dbo.BenhNhan
    WHERE BenhNhanId = @BenhNhanId;
END
GO

-- Những người đang dùng một số điện thoại, để cảnh báo trước khi lưu.
-- @BoQuaId là người đang được sửa: không tự báo trùng với chính mình.
CREATE OR ALTER PROCEDURE dbo.usp_BenhNhan_LayTheoSoDienThoai
    @SoDienThoai VARCHAR(15),
    @BoQuaId     INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (5) BenhNhanId, MaBN, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, SoTheBHYT, NgayTao
    FROM dbo.BenhNhan
    WHERE SoDienThoai = @SoDienThoai
      AND BenhNhanId <> @BoQuaId
    ORDER BY BenhNhanId;
END
GO

-- Thêm bệnh nhân, tự sinh mã tiếp theo và trả về qua tham số OUTPUT.
CREATE OR ALTER PROCEDURE dbo.usp_BenhNhan_Them
    @HoTen        NVARCHAR(100),
    @NgaySinh     DATE,
    @GioiTinh     NVARCHAR(5),
    @SoDienThoai  VARCHAR(15),
    @DiaChi       NVARCHAR(200) = NULL,
    @SoTheBHYT    VARCHAR(15) = NULL,
    @BenhNhanId   INT OUTPUT,
    @MaBN         VARCHAR(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;    -- có lỗi thì tự rollback cả transaction

    BEGIN TRANSACTION;

    -- UPDLOCK, HOLDLOCK giữ khóa đến khi COMMIT: hai người thêm cùng lúc
    -- phải chờ nhau, nên không thể nhận cùng một số.
    DECLARE @So INT;
    SELECT @So = ISNULL(MAX(CAST(SUBSTRING(MaBN, 3, 8) AS INT)), 0) + 1
    FROM dbo.BenhNhan WITH (UPDLOCK, HOLDLOCK);

    SET @MaBN = 'BN' + FORMAT(@So, '000000');

    INSERT INTO dbo.BenhNhan (MaBN, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, SoTheBHYT)
    VALUES (@MaBN, @HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @DiaChi, @SoTheBHYT);

    SET @BenhNhanId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;
END
GO

-- Không có tham số MaBN: mã bệnh nhân không được đổi.
-- Không SET NOCOUNT ON để ExecuteNonQuery trả về số dòng đã sửa (0 = không tìm thấy).
CREATE OR ALTER PROCEDURE dbo.usp_BenhNhan_Sua
    @BenhNhanId   INT,
    @HoTen        NVARCHAR(100),
    @NgaySinh     DATE,
    @GioiTinh     NVARCHAR(5),
    @SoDienThoai  VARCHAR(15),
    @DiaChi       NVARCHAR(200) = NULL,
    @SoTheBHYT    VARCHAR(15) = NULL
AS
BEGIN
    UPDATE dbo.BenhNhan
    SET HoTen = @HoTen,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        SoDienThoai = @SoDienThoai,
        DiaChi = @DiaChi,
        SoTheBHYT = @SoTheBHYT
    WHERE BenhNhanId = @BenhNhanId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Khoa_LayTatCa
AS
BEGIN
    SET NOCOUNT ON;

    SELECT KhoaId, TenKhoa
    FROM dbo.Khoa
    ORDER BY TenKhoa;
END
GO

-- Chỉ trả về Id và họ tên, không để lộ cột mật khẩu.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_LayBacSiTheoKhoa
    @KhoaId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT nd.NguoiDungId, nd.HoTen
    FROM dbo.NguoiDung nd
    INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
    WHERE vt.TenVaiTro = 'BacSi'
      AND nd.KhoaId = @KhoaId
      AND nd.DangHoatDong = 1
    ORDER BY nd.HoTen;
END
GO

-- Đăng ký khám và cấp số thứ tự trong ngày theo khoa.
-- @KetQua: 0 thành công, 1 đang có số chưa khám xong ở khoa này (@SoThuTu là số đó),
--          2 không có bệnh nhân, 3 khoa hoặc bác sĩ không hợp lệ.
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_DangKy
    @BenhNhanId INT,
    @KhoaId     INT,
    @BacSiId    INT = NULL,
    @LyDoKham   NVARCHAR(500),
    @KetQua     TINYINT OUTPUT,
    @SoThuTu    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;    -- có lỗi thì tự rollback cả transaction

    SET @KetQua = 0;
    SET @SoThuTu = NULL;

    BEGIN TRANSACTION;

    -- Khóa dòng của khoa đến khi COMMIT: người đăng ký sau vào cùng khoa phải chờ ở đây,
    -- nên không thể đọc cùng một số lớn nhất. Khoa khác là dòng khác, không phải chờ.
    DECLARE @KhoaDaKhoa INT;
    SELECT @KhoaDaKhoa = KhoaId
    FROM dbo.Khoa WITH (UPDLOCK, HOLDLOCK)
    WHERE KhoaId = @KhoaId;

    -- Lấy giờ sau khi hết chờ và dùng chung cho cả tính số lẫn ghi, để không lệch ngày lúc nửa đêm.
    DECLARE @BayGio DATETIME2(0) = SYSDATETIME();
    DECLARE @HomNay DATE = CAST(@BayGio AS DATE);
    DECLARE @NgayMai DATE = DATEADD(DAY, 1, @HomNay);

    IF @KhoaDaKhoa IS NULL
       OR (@BacSiId IS NOT NULL AND NOT EXISTS
          (SELECT 1
           FROM dbo.NguoiDung nd
           INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
           WHERE nd.NguoiDungId = @BacSiId
             AND nd.KhoaId = @KhoaId
             AND nd.DangHoatDong = 1
             AND vt.TenVaiTro = 'BacSi'))
        SET @KetQua = 3;
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.BenhNhan WHERE BenhNhanId = @BenhNhanId)
        SET @KetQua = 2;
    ELSE
    BEGIN
        -- 0 chờ khám, 1 đang khám. Đã khám xong hoặc đã hủy thì được đăng ký lại.
        SELECT TOP (1) @SoThuTu = SoThuTu
        FROM dbo.LuotKham
        WHERE BenhNhanId = @BenhNhanId
          AND KhoaId = @KhoaId
          AND NgayKham >= @HomNay AND NgayKham < @NgayMai
          AND TrangThai IN (0, 1)
        ORDER BY SoThuTu DESC;

        IF @SoThuTu IS NOT NULL
            SET @KetQua = 1;
        ELSE
        BEGIN
            -- Tính cả lượt đã hủy, để số đã phát cho người này không phát lại cho người khác.
            SELECT @SoThuTu = ISNULL(MAX(SoThuTu), 0) + 1
            FROM dbo.LuotKham
            WHERE KhoaId = @KhoaId
              AND NgayKham >= @HomNay AND NgayKham < @NgayMai;

            INSERT INTO dbo.LuotKham (BenhNhanId, KhoaId, BacSiId, NgayKham, LyDoKham, TrangThai, SoThuTu)
            VALUES (@BenhNhanId, @KhoaId, @BacSiId, @BayGio, @LyDoKham, 0, @SoThuTu);
        END
    END

    COMMIT TRANSACTION;
END
GO

-- Các lượt chờ khám và đang khám trong hôm nay, xếp theo số thứ tự.
-- Ba procedure đọc lượt khám bên dưới: @KhoaId là khoa được phép xem, NULL là mọi khoa (chỉ dành cho admin).
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_LayDanhSachCho
    @KhoaId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @HomNay DATE = CAST(SYSDATETIME() AS DATE);

    SELECT l.LuotKhamId, l.BenhNhanId, l.KhoaId, l.BacSiId, l.NgayKham, l.LyDoKham,
           l.ChanDoan, l.MaICD, l.TrangThai, l.SoThuTu,
           bn.MaBN, bn.HoTen AS HoTenBenhNhan, bn.NgaySinh, bn.GioiTinh, bn.SoTheBHYT,
           k.TenKhoa, bs.HoTen AS TenBacSi
    FROM dbo.LuotKham l
    INNER JOIN dbo.BenhNhan bn ON bn.BenhNhanId = l.BenhNhanId
    INNER JOIN dbo.Khoa k ON k.KhoaId = l.KhoaId
    LEFT JOIN dbo.NguoiDung bs ON bs.NguoiDungId = l.BacSiId    -- LEFT JOIN: lượt chưa phân bác sĩ vẫn phải hiện
    WHERE l.NgayKham >= @HomNay AND l.NgayKham < DATEADD(DAY, 1, @HomNay)
      AND l.TrangThai IN (0, 1)
      AND (@KhoaId IS NULL OR l.KhoaId = @KhoaId)
    ORDER BY k.TenKhoa, l.SoThuTu;
END
GO

-- Lượt khám của khoa khác thì không trả về dòng nào, giống như không tồn tại.
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_LayTheoId
    @LuotKhamId INT,
    @KhoaId     INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT l.LuotKhamId, l.BenhNhanId, l.KhoaId, l.BacSiId, l.NgayKham, l.LyDoKham,
           l.ChanDoan, l.MaICD, l.TrangThai, l.SoThuTu,
           bn.MaBN, bn.HoTen AS HoTenBenhNhan, bn.NgaySinh, bn.GioiTinh, bn.SoTheBHYT,
           k.TenKhoa, bs.HoTen AS TenBacSi
    FROM dbo.LuotKham l
    INNER JOIN dbo.BenhNhan bn ON bn.BenhNhanId = l.BenhNhanId
    INNER JOIN dbo.Khoa k ON k.KhoaId = l.KhoaId
    LEFT JOIN dbo.NguoiDung bs ON bs.NguoiDungId = l.BacSiId
    WHERE l.LuotKhamId = @LuotKhamId
      AND (@KhoaId IS NULL OR l.KhoaId = @KhoaId);
END
GO

-- 5 lần khám xong gần nhất của bệnh nhân, trừ lượt đang mở.
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_LayLichSu
    @BenhNhanId INT,
    @BoQuaId    INT,
    @KhoaId     INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (5) l.LuotKhamId, l.BenhNhanId, l.KhoaId, l.BacSiId, l.NgayKham, l.LyDoKham,
           l.ChanDoan, l.MaICD, l.TrangThai, l.SoThuTu,
           bn.MaBN, bn.HoTen AS HoTenBenhNhan, bn.NgaySinh, bn.GioiTinh, bn.SoTheBHYT,
           k.TenKhoa, bs.HoTen AS TenBacSi
    FROM dbo.LuotKham l
    INNER JOIN dbo.BenhNhan bn ON bn.BenhNhanId = l.BenhNhanId
    INNER JOIN dbo.Khoa k ON k.KhoaId = l.KhoaId
    LEFT JOIN dbo.NguoiDung bs ON bs.NguoiDungId = l.BacSiId
    WHERE l.BenhNhanId = @BenhNhanId
      AND l.LuotKhamId <> @BoQuaId
      AND l.TrangThai = 2
      AND (@KhoaId IS NULL OR l.KhoaId = @KhoaId)
    ORDER BY l.NgayKham DESC, l.LuotKhamId DESC;
END
GO

-- Bác sĩ gọi một lượt đang chờ vào khám và trở thành người phụ trách lượt đó.
-- Kiểm tra và ghi trong cùng một câu UPDATE: hai bác sĩ gọi cùng lúc thì chỉ một người được.
-- Không SET NOCOUNT ON để ExecuteNonQuery trả về số dòng đã sửa (0 = không gọi được).
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_GoiKham
    @LuotKhamId INT,
    @BacSiId    INT
AS
BEGIN
    DECLARE @HomNay DATE = CAST(SYSDATETIME() AS DATE);

    -- Khoa của bác sĩ lấy từ database, không nhận từ trang web.
    UPDATE l
    SET TrangThai = 1,
        BacSiId = @BacSiId
    FROM dbo.LuotKham l
    INNER JOIN dbo.NguoiDung nd ON nd.KhoaId = l.KhoaId
    INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
    WHERE l.LuotKhamId = @LuotKhamId
      AND l.TrangThai = 0
      AND l.NgayKham >= @HomNay AND l.NgayKham < DATEADD(DAY, 1, @HomNay)
      AND nd.NguoiDungId = @BacSiId
      AND nd.DangHoatDong = 1
      AND vt.TenVaiTro = 'BacSi';
END
GO

-- Lưu chẩn đoán. @HoanThanh = 1 thì chuyển sang đã khám, sau đó không sửa được nữa.
-- Chỉ bác sĩ đang phụ trách lượt khám mới lưu được. Trả về số dòng đã sửa.
CREATE OR ALTER PROCEDURE dbo.usp_LuotKham_LuuKham
    @LuotKhamId INT,
    @BacSiId    INT,
    @ChanDoan   NVARCHAR(500),
    @MaICD      VARCHAR(10),
    @HoanThanh  BIT
AS
BEGIN
    UPDATE l
    SET ChanDoan = @ChanDoan,
        MaICD = @MaICD,
        TrangThai = CASE WHEN @HoanThanh = 1 THEN 2 ELSE 1 END
    FROM dbo.LuotKham l
    INNER JOIN dbo.NguoiDung nd ON nd.NguoiDungId = l.BacSiId AND nd.KhoaId = l.KhoaId
    WHERE l.LuotKhamId = @LuotKhamId
      AND l.TrangThai = 1
      AND l.BacSiId = @BacSiId
      AND nd.DangHoatDong = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Thuoc_LayTatCa
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ThuocId, TenThuoc, HoatChat, DonViTinh, DonGia, TonKho
    FROM dbo.Thuoc
    ORDER BY TenThuoc;
END
GO

-- Thêm thuốc mới. Không SET NOCOUNT ON để C# biết số dòng: 0 nghĩa là đã có thuốc trùng tên.
CREATE OR ALTER PROCEDURE dbo.usp_Thuoc_Them
    @TenThuoc  NVARCHAR(150),
    @HoatChat  NVARCHAR(150),
    @DonViTinh NVARCHAR(20),
    @DonGia    DECIMAL(18,2),
    @TonKho    INT
AS
BEGIN
    -- Kiểm tra và thêm trong cùng một câu. UPDLOCK, HOLDLOCK: hai người thêm cùng tên một lúc thì người sau phải chờ.
    INSERT INTO dbo.Thuoc (TenThuoc, HoatChat, DonViTinh, DonGia, TonKho)
    SELECT @TenThuoc, @HoatChat, @DonViTinh, @DonGia, @TonKho
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Thuoc WITH (UPDLOCK, HOLDLOCK) WHERE TenThuoc = @TenThuoc);
END
GO

-- Sửa đơn giá và tồn kho. @TonKhoCu là số người sửa đang nhìn thấy: nếu kho đã đổi (bác sĩ vừa kê đơn)
-- thì không ghi gì và trả về 0 dòng, để không đè mất phần vừa trừ.
CREATE OR ALTER PROCEDURE dbo.usp_Thuoc_CapNhat
    @ThuocId  INT,
    @DonGia   DECIMAL(18,2),
    @TonKho   INT,
    @TonKhoCu INT
AS
BEGIN
    UPDATE dbo.Thuoc
    SET DonGia = @DonGia,
        TonKho = @TonKho
    WHERE ThuocId = @ThuocId
      AND TonKho = @TonKhoCu;
END
GO

-- Bốn procedure dưới đây phục vụ kê đơn. Ba procedure ghi được C# gọi trong cùng một SqlTransaction,
-- nên không tự BEGIN/COMMIT: có lỗi ở bước nào thì C# hủy tất cả.

-- Tạo đơn rỗng. @DonThuocId là NULL nếu lượt khám không do bác sĩ này đang khám,
-- chưa có chẩn đoán, hoặc đã có đơn.
CREATE OR ALTER PROCEDURE dbo.usp_DonThuoc_Them
    @LuotKhamId INT,
    @BacSiId    INT,
    @LoiDan     NVARCHAR(500) = NULL,
    @DonThuocId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @DonThuocId = NULL;

    -- UPDLOCK giữ dòng lượt khám đến hết transaction: bấm lưu hai lần thì lần sau phải chờ,
    -- rồi thấy đơn đã có ở câu kiểm tra bên dưới.
    DECLARE @DuocKe INT;
    SELECT @DuocKe = l.LuotKhamId
    FROM dbo.LuotKham l WITH (UPDLOCK)
    INNER JOIN dbo.NguoiDung nd ON nd.NguoiDungId = l.BacSiId AND nd.KhoaId = l.KhoaId
    WHERE l.LuotKhamId = @LuotKhamId
      AND l.BacSiId = @BacSiId
      AND l.TrangThai = 1
      AND l.ChanDoan IS NOT NULL
      AND nd.DangHoatDong = 1;

    IF @DuocKe IS NULL OR EXISTS (SELECT 1 FROM dbo.DonThuoc WHERE LuotKhamId = @LuotKhamId)
        RETURN;

    INSERT INTO dbo.DonThuoc (LuotKhamId, LoiDan) VALUES (@LuotKhamId, @LoiDan);
    SET @DonThuocId = SCOPE_IDENTITY();
END
GO

-- Trừ kho nếu đủ hàng. @DonGia là giá hiện tại của thuốc, hoặc NULL nếu không trừ được.
-- @TonKho là số còn trong kho sau khi gọi.
CREATE OR ALTER PROCEDURE dbo.usp_Thuoc_TruTonKho
    @ThuocId INT,
    @SoLuong INT,
    @DonGia  DECIMAL(18,2) OUTPUT,
    @TonKho  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @DonGia = NULL;

    -- Kiểm tra và trừ trong cùng một câu: hai đơn lưu cùng lúc không thể cùng lấy những viên cuối.
    UPDATE dbo.Thuoc
    SET TonKho = TonKho - @SoLuong,
        @DonGia = DonGia
    WHERE ThuocId = @ThuocId
      AND TonKho >= @SoLuong
      AND @SoLuong > 0;     -- số âm sẽ thành cộng thêm vào kho

    SELECT @TonKho = TonKho FROM dbo.Thuoc WHERE ThuocId = @ThuocId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ChiTietDonThuoc_Them
    @DonThuocId INT,
    @ThuocId    INT,
    @SoLuong    INT,
    @DonGia     DECIMAL(18,2),
    @CachDung   NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ChiTietDonThuoc (DonThuocId, ThuocId, SoLuong, DonGia, CachDung)
    VALUES (@DonThuocId, @ThuocId, @SoLuong, @DonGia, @CachDung);
END
GO

-- Đơn đã lưu, mỗi thuốc một dòng. @KhoaId như ở usp_LuotKham_LayTheoId.
-- Giá lấy từ ChiTietDonThuoc (giá lúc kê), không lấy giá hiện tại của Thuoc.
CREATE OR ALTER PROCEDURE dbo.usp_DonThuoc_LayTheoLuotKham
    @LuotKhamId INT,
    @KhoaId     INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.DonThuocId, d.LuotKhamId, d.NgayKe, d.LoiDan,
           c.ChiTietDonThuocId, c.ThuocId, c.SoLuong, c.DonGia, c.CachDung,
           t.TenThuoc, t.DonViTinh
    FROM dbo.DonThuoc d
    INNER JOIN dbo.LuotKham l ON l.LuotKhamId = d.LuotKhamId
    INNER JOIN dbo.ChiTietDonThuoc c ON c.DonThuocId = d.DonThuocId
    INNER JOIN dbo.Thuoc t ON t.ThuocId = c.ThuocId
    WHERE d.LuotKhamId = @LuotKhamId
      AND (@KhoaId IS NULL OR l.KhoaId = @KhoaId)
    ORDER BY c.ChiTietDonThuocId;
END
GO

-- Ba số liệu của trang chủ, gộp trong một lần gọi. Không tính lượt đã hủy (TrangThai = 3).
CREATE OR ALTER PROCEDURE dbo.usp_TrangChu_LaySoLieu
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @HomNay DATE = CAST(SYSDATETIME() AS DATE);
    DECLARE @NgayMai DATE = DATEADD(DAY, 1, @HomNay);
    DECLARE @DauThang DATE = DATEFROMPARTS(YEAR(@HomNay), MONTH(@HomNay), 1);

    -- So sánh theo khoảng thay vì CAST(NgayKham AS DATE) = @HomNay để dùng tốt index trên NgayKham.
    SELECT
        (SELECT COUNT(*) FROM dbo.LuotKham
         WHERE NgayKham >= @HomNay AND NgayKham < @NgayMai AND TrangThai <> 3) AS LuotKhamHomNay,
        (SELECT COUNT(*) FROM dbo.LuotKham
         WHERE NgayKham >= @HomNay AND NgayKham < @NgayMai AND TrangThai = 0) AS DangCho,
        (SELECT COUNT(*) FROM dbo.BenhNhan
         WHERE NgayTao >= @DauThang AND NgayTao < @NgayMai) AS BenhNhanMoiTrongThang;
END
GO

-- Ba procedure báo cáo dưới đây tính cả hai ngày đầu và cuối, không tính lượt đã hủy (TrangThai = 3).

-- Mỗi ngày trong khoảng một dòng, kể cả ngày không có lượt khám nào.
CREATE OR ALTER PROCEDURE dbo.usp_BaoCao_LuotKhamTheoNgay
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- CTE đệ quy sinh ra danh sách ngày, vì bảng LuotKham không có dòng nào cho ngày vắng khách.
    WITH CacNgay AS
    (
        SELECT @TuNgay AS Ngay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay) FROM CacNgay WHERE Ngay < @DenNgay
    )
    -- COUNT(l.LuotKhamId) bỏ qua NULL nên ngày trống ra 0; COUNT(*) sẽ ra 1.
    SELECT n.Ngay, COUNT(l.LuotKhamId) AS SoLuot
    FROM CacNgay n
    LEFT JOIN dbo.LuotKham l
        ON l.NgayKham >= n.Ngay AND l.NgayKham < DATEADD(DAY, 1, n.Ngay)
       AND l.TrangThai <> 3     -- đặt ở ON; đặt ở WHERE thì ngày trống bị loại mất
    GROUP BY n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 366);  -- mặc định chỉ cho 100 lần lặp
END
GO

-- Mỗi khoa một dòng, kể cả khoa không có lượt khám nào.
CREATE OR ALTER PROCEDURE dbo.usp_BaoCao_LuotKhamTheoKhoa
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT k.TenKhoa, COUNT(l.LuotKhamId) AS SoLuot
    FROM dbo.Khoa k
    LEFT JOIN dbo.LuotKham l
        ON l.KhoaId = k.KhoaId
       AND l.NgayKham >= @TuNgay AND l.NgayKham < DATEADD(DAY, 1, @DenNgay)
       AND l.TrangThai <> 3
    GROUP BY k.KhoaId, k.TenKhoa
    ORDER BY k.TenKhoa;
END
GO

-- 10 thuốc có mặt trong nhiều đơn nhất. Xếp theo số đơn, không theo số lượng,
-- vì đơn vị khác nhau: một tuýp kem không so được với 30 viên thuốc.
CREATE OR ALTER PROCEDURE dbo.usp_BaoCao_TopThuoc
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (10) t.TenThuoc, t.DonViTinh,
           COUNT(DISTINCT c.DonThuocId) AS SoDon, SUM(c.SoLuong) AS TongSoLuong
    FROM dbo.ChiTietDonThuoc c
    INNER JOIN dbo.DonThuoc d ON d.DonThuocId = c.DonThuocId
    INNER JOIN dbo.LuotKham l ON l.LuotKhamId = d.LuotKhamId
    INNER JOIN dbo.Thuoc t ON t.ThuocId = c.ThuocId
    WHERE l.NgayKham >= @TuNgay AND l.NgayKham < DATEADD(DAY, 1, @DenNgay)
      AND l.TrangThai <> 3
    GROUP BY t.ThuocId, t.TenThuoc, t.DonViTinh
    ORDER BY SoDon DESC, TongSoLuong DESC, t.TenThuoc;
END
GO

-- Danh sách lượt khám để xuất Excel: tính cả hai ngày đầu và cuối, không tính lượt đã hủy (giống các báo cáo trên).
CREATE OR ALTER PROCEDURE dbo.usp_BaoCao_DanhSachLuotKham
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT l.LuotKhamId, l.BenhNhanId, l.KhoaId, l.BacSiId, l.NgayKham, l.LyDoKham,
           l.ChanDoan, l.MaICD, l.TrangThai, l.SoThuTu,
           bn.MaBN, bn.HoTen AS HoTenBenhNhan, bn.NgaySinh, bn.GioiTinh, bn.SoTheBHYT,
           k.TenKhoa, bs.HoTen AS TenBacSi
    FROM dbo.LuotKham l
    INNER JOIN dbo.BenhNhan bn ON bn.BenhNhanId = l.BenhNhanId
    INNER JOIN dbo.Khoa k ON k.KhoaId = l.KhoaId
    LEFT JOIN dbo.NguoiDung bs ON bs.NguoiDungId = l.BacSiId    -- LEFT JOIN: lượt chưa phân bác sĩ vẫn phải có
    WHERE l.NgayKham >= @TuNgay AND l.NgayKham < DATEADD(DAY, 1, @DenNgay)
      AND l.TrangThai <> 3
    ORDER BY l.NgayKham, l.LuotKhamId;
END
GO

-- Ghi một dòng nhật ký. Thời gian do cột ThoiGian tự lấy giờ của SQL Server.
CREATE OR ALTER PROCEDURE dbo.usp_NhatKy_Ghi
    @NguoiDungId  INT,
    @HanhDong     NVARCHAR(50),
    @BangLienQuan VARCHAR(50),
    @BanGhiId     INT = NULL,
    @DiaChiIP     VARCHAR(45) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.NhatKyTruyCap (NguoiDungId, HanhDong, BangLienQuan, BanGhiId, DiaChiIP)
    VALUES (@NguoiDungId, @HanhDong, @BangLienQuan, @BanGhiId, @DiaChiIP);
END
GO

-- Một trang nhật ký, mới nhất trước, tính cả hai ngày đầu và cuối. @NguoiDungId là NULL thì lấy mọi người.
CREATE OR ALTER PROCEDURE dbo.usp_NhatKy_TimKiem
    @NguoiDungId    INT = NULL,
    @TuNgay         DATE,
    @DenNgay        DATE,
    @Trang          INT = 1,
    @KichThuocTrang INT = 20,
    @TongSoDong     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @TongSoDong = COUNT(*)
    FROM dbo.NhatKyTruyCap
    WHERE ThoiGian >= @TuNgay AND ThoiGian < DATEADD(DAY, 1, @DenNgay)
      AND (@NguoiDungId IS NULL OR NguoiDungId = @NguoiDungId);

    -- BanGhiId trỏ tới bảng nào là tùy BangLienQuan: đơn thuốc -> lượt khám -> bệnh nhân.
    -- LEFT JOIN: bản ghi không còn thì dòng nhật ký vẫn phải hiện.
    SELECT nk.NhatKyId, nk.NguoiDungId, nk.HanhDong, nk.BangLienQuan, nk.BanGhiId, nk.ThoiGian, nk.DiaChiIP,
           nd.TenDangNhap, nd.HoTen AS HoTenNguoiDung, bn.MaBN
    FROM dbo.NhatKyTruyCap nk
    INNER JOIN dbo.NguoiDung nd ON nd.NguoiDungId = nk.NguoiDungId
    LEFT JOIN dbo.DonThuoc dt ON nk.BangLienQuan = 'DonThuoc' AND dt.DonThuocId = nk.BanGhiId
    LEFT JOIN dbo.LuotKham l
        ON l.LuotKhamId = CASE nk.BangLienQuan WHEN 'LuotKham' THEN nk.BanGhiId ELSE dt.LuotKhamId END
    LEFT JOIN dbo.BenhNhan bn
        ON bn.BenhNhanId = CASE nk.BangLienQuan WHEN 'BenhNhan' THEN nk.BanGhiId ELSE l.BenhNhanId END
    WHERE nk.ThoiGian >= @TuNgay AND nk.ThoiGian < DATEADD(DAY, 1, @DenNgay)
      AND (@NguoiDungId IS NULL OR nk.NguoiDungId = @NguoiDungId)
    ORDER BY nk.ThoiGian DESC, nk.NhatKyId DESC    -- nhiều dòng có thể cùng một giây, nên thêm khóa chính
    OFFSET (@Trang - 1) * @KichThuocTrang ROWS
    FETCH NEXT @KichThuocTrang ROWS ONLY;
END
GO

-- Danh sách cho trang quản trị. Không trả về hash và salt.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_LayTatCa
AS
BEGIN
    SET NOCOUNT ON;

    SELECT nd.NguoiDungId, nd.TenDangNhap, nd.HoTen, vt.TenVaiTro, k.TenKhoa, nd.DangHoatDong, nd.KhoaDenLuc
    FROM dbo.NguoiDung nd
    INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
    LEFT JOIN dbo.Khoa k ON k.KhoaId = nd.KhoaId    -- LEFT JOIN: admin và tiếp nhận không thuộc khoa nào
    ORDER BY vt.TenVaiTro, nd.TenDangNhap;
END
GO

-- Chạy ở mỗi lần mở trang, để tài khoản bị khóa hoặc vừa đổi mật khẩu mất quyền ngay.
-- MaPhien rút từ salt: đặt lại mật khẩu thì salt đổi, MaPhien đổi theo và cookie cũ không còn khớp.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_LayPhien
    @NguoiDungId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT nd.NguoiDungId, nd.TenDangNhap, nd.HoTen, vt.TenVaiTro, nd.KhoaId, nd.DangHoatDong,
           CONVERT(VARCHAR(16), HASHBYTES('SHA2_256', nd.MatKhauSalt), 2) AS MaPhien
    FROM dbo.NguoiDung nd
    INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
    WHERE nd.NguoiDungId = @NguoiDungId;
END
GO

-- Khóa (0) hoặc mở khóa (1). Mở khóa thì xóa luôn số lần nhập sai. Trả về 0 dòng nếu không có người này.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_DatTrangThai
    @NguoiDungId  INT,
    @DangHoatDong BIT
AS
BEGIN
    UPDATE dbo.NguoiDung
    SET DangHoatDong = @DangHoatDong,
        SoLanSai = CASE WHEN @DangHoatDong = 1 THEN 0 ELSE SoLanSai END,
        KhoaDenLuc = CASE WHEN @DangHoatDong = 1 THEN NULL ELSE KhoaDenLuc END
    WHERE NguoiDungId = @NguoiDungId;
END
GO

-- Đặt mật khẩu mới và bỏ khóa tạm do nhập sai nhiều lần. Trả về 0 dòng nếu không có người này.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_DatMatKhau
    @NguoiDungId INT,
    @MatKhauHash VARBINARY(32),
    @MatKhauSalt VARBINARY(16)
AS
BEGIN
    UPDATE dbo.NguoiDung
    SET MatKhauHash = @MatKhauHash,
        MatKhauSalt = @MatKhauSalt,
        SoLanSai = 0,
        KhoaDenLuc = NULL
    WHERE NguoiDungId = @NguoiDungId;
END
GO

-- Dùng khi đăng nhập. Đây là procedure duy nhất trả về hash và salt.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_LayTheoTenDangNhap
    @TenDangNhap VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT nd.NguoiDungId, nd.TenDangNhap, nd.MatKhauHash, nd.MatKhauSalt, nd.HoTen,
           nd.VaiTroId, vt.TenVaiTro, nd.KhoaId, nd.DangHoatDong, nd.SoLanSai, nd.KhoaDenLuc,
           CONVERT(VARCHAR(16), HASHBYTES('SHA2_256', nd.MatKhauSalt), 2) AS MaPhien     -- giống usp_NguoiDung_LayPhien
    FROM dbo.NguoiDung nd
    INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
    WHERE nd.TenDangNhap = @TenDangNhap;
END
GO

-- Cộng số lần sai và khóa khi đủ @SoLanToiDa. Trả về giờ hết khóa, hoặc NULL nếu chưa bị khóa.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_GhiDangNhapSai
    @NguoiDungId INT,
    @SoLanToiDa  INT,
    @SoPhutKhoa  INT,
    @KhoaDenLuc  DATETIME2(0) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BayGio DATETIME2(0) = SYSDATETIME();

    -- Tính và ghi trong một câu UPDATE: nhiều lần thử cùng lúc phải chờ nhau, không bị đếm thiếu.
    -- Lần khóa trước đã hết hạn thì đếm lại từ 1.
    UPDATE nd
    SET SoLanSai = m.SoLanMoi,
        KhoaDenLuc = CASE WHEN m.SoLanMoi >= @SoLanToiDa THEN DATEADD(MINUTE, @SoPhutKhoa, @BayGio) END
    FROM dbo.NguoiDung nd
    CROSS APPLY (SELECT CASE WHEN nd.KhoaDenLuc IS NULL THEN nd.SoLanSai + 1 ELSE 1 END AS SoLanMoi) m
    WHERE nd.NguoiDungId = @NguoiDungId
      AND (nd.KhoaDenLuc IS NULL OR nd.KhoaDenLuc <= @BayGio);    -- đang khóa thì không gia hạn thêm

    SELECT @KhoaDenLuc = KhoaDenLuc FROM dbo.NguoiDung WHERE NguoiDungId = @NguoiDungId;
END
GO

-- Xóa số lần sai. Không SET NOCOUNT ON để biết số dòng: 0 nghĩa là tài khoản vừa bị khóa
-- bởi các lần thử khác chạy cùng lúc, khi đó không cho đăng nhập.
CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_GhiDangNhapDung
    @NguoiDungId INT
AS
BEGIN
    UPDATE dbo.NguoiDung
    SET SoLanSai = 0,
        KhoaDenLuc = NULL
    WHERE NguoiDungId = @NguoiDungId
      AND (KhoaDenLuc IS NULL OR KhoaDenLuc <= SYSDATETIME());
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_Dem
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) FROM dbo.NguoiDung;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_NguoiDung_Them
    @TenDangNhap VARCHAR(50),
    @MatKhauHash VARBINARY(32),
    @MatKhauSalt VARBINARY(16),
    @HoTen       NVARCHAR(100),
    @TenVaiTro   VARCHAR(20),
    @KhoaId      INT = NULL,
    @NguoiDungId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @VaiTroId INT = (SELECT VaiTroId FROM dbo.VaiTro WHERE TenVaiTro = @TenVaiTro);
    IF @VaiTroId IS NULL
        THROW 50002, N'Vai trò không tồn tại.', 1;

    INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauHash, MatKhauSalt, HoTen, VaiTroId, KhoaId)
    VALUES (@TenDangNhap, @MatKhauHash, @MatKhauSalt, @HoTen, @VaiTroId, @KhoaId);

    SET @NguoiDungId = SCOPE_IDENTITY();
END
GO

-- Chỉ dùng cho dữ liệu mẫu: chia đều lượt khám chưa có bác sĩ cho bác sĩ cùng khoa.
-- Được gọi từ 03_SeedData.sql và sau khi tạo tài khoản mẫu.
CREATE OR ALTER PROCEDURE dbo.usp_DuLieuMau_GanBacSi
AS
BEGIN
    SET NOCOUNT ON;

    WITH BacSi AS
    (
        SELECT nd.NguoiDungId, nd.KhoaId,
               ROW_NUMBER() OVER (PARTITION BY nd.KhoaId ORDER BY nd.NguoiDungId) - 1 AS Stt,
               COUNT(*) OVER (PARTITION BY nd.KhoaId) AS SoBacSi
        FROM dbo.NguoiDung nd
        INNER JOIN dbo.VaiTro vt ON vt.VaiTroId = nd.VaiTroId
        WHERE vt.TenVaiTro = 'BacSi'
    )
    UPDATE lk
    SET BacSiId = bs.NguoiDungId
    FROM dbo.LuotKham lk
    INNER JOIN BacSi bs ON bs.KhoaId = lk.KhoaId AND bs.Stt = lk.SoThuTu % bs.SoBacSi
    WHERE lk.BacSiId IS NULL;
END
GO
