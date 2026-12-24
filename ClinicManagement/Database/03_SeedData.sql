/*
  03_SeedData.sql - Dữ liệu mẫu, HOÀN TOÀN GIẢ LẬP (tên, số điện thoại, số thẻ BHYT đều bịa).
  Đơn thuốc chỉ để minh họa phần mềm, không phải hướng dẫn điều trị.

  CẢNH BÁO: chạy lại sẽ xóa và tạo lại bệnh nhân, lượt khám, thuốc, đơn thuốc.
  Vai trò, khoa, người dùng và nhật ký được giữ nguyên.
  Ngày khám tính lùi từ hôm nay, nên chạy lại trước khi demo để có danh sách chờ.

  Cách chạy (tại thư mục chứa file .sln, sau 02_StoredProcedures.sql):
  sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\03_SeedData.sql
*/
USE ClinicDb;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;    -- có lỗi thì rollback hết, không để dữ liệu dở dang
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @HomNay DATE = CAST(SYSDATETIME() AS DATE);

-- 1. XÓA DỮ LIỆU MẪU CŨ (bảng con trước)
DELETE FROM dbo.ChiTietDonThuoc;
DELETE FROM dbo.DonThuoc;
DELETE FROM dbo.LuotKham;
DELETE FROM dbo.Thuoc;
DELETE FROM dbo.BenhNhan;

-- 2. VAI TRÒ VÀ KHOA: chỉ thêm khi chưa có, vì NguoiDung đang tham chiếu tới
INSERT INTO dbo.VaiTro (TenVaiTro)
SELECT v.Ten
FROM (VALUES (1, 'Admin'), (2, 'TiepNhan'), (3, 'BacSi')) v (ThuTu, Ten)
WHERE NOT EXISTS (SELECT 1 FROM dbo.VaiTro vt WHERE vt.TenVaiTro = v.Ten)
ORDER BY v.ThuTu;

INSERT INTO dbo.Khoa (TenKhoa)
SELECT v.Ten
FROM (VALUES (1, N'Nội tổng quát'), (2, N'Da liễu'), (3, N'Nhi')) v (ThuTu, Ten)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Khoa k WHERE k.TenKhoa = v.Ten)
ORDER BY v.ThuTu;

DECLARE @KhoaNoi INT = (SELECT KhoaId FROM dbo.Khoa WHERE TenKhoa = N'Nội tổng quát');
DECLARE @KhoaDaLieu INT = (SELECT KhoaId FROM dbo.Khoa WHERE TenKhoa = N'Da liễu');
DECLARE @KhoaNhi INT = (SELECT KhoaId FROM dbo.Khoa WHERE TenKhoa = N'Nhi');

-- 3. 40 THUỐC (vài thuốc để tồn kho thấp để thử cảnh báo sắp hết)
INSERT INTO dbo.Thuoc (TenThuoc, HoatChat, DonViTinh, DonGia, TonKho) VALUES
(N'Paracetamol 500mg',            N'Paracetamol',                   N'Viên',    500, 5000),
(N'Paracetamol 250mg',            N'Paracetamol',                   N'Gói',    2500, 1200),
(N'Ibuprofen 400mg',              N'Ibuprofen',                     N'Viên',   1200, 1500),
(N'Meloxicam 7,5mg',              N'Meloxicam',                     N'Viên',   1500, 1000),
(N'Eperison 50mg',                N'Eperison hydroclorid',          N'Viên',   2200,  900),
(N'Amlodipin 5mg',                N'Amlodipin',                     N'Viên',    900, 4000),
(N'Losartan 50mg',                N'Losartan kali',                 N'Viên',   1800, 3000),
(N'Enalapril 10mg',               N'Enalapril maleat',              N'Viên',   1300, 1800),
(N'Metformin 500mg',              N'Metformin hydroclorid',         N'Viên',   1000, 4500),
(N'Gliclazid MR 30mg',            N'Gliclazid',                     N'Viên',   2600, 2000),
(N'Atorvastatin 20mg',            N'Atorvastatin',                  N'Viên',   2000, 2500),
(N'Rosuvastatin 10mg',            N'Rosuvastatin',                  N'Viên',   3200,   20),
(N'Omeprazol 20mg',               N'Omeprazol',                     N'Viên',   1500, 3000),
(N'Esomeprazol 40mg',             N'Esomeprazol',                   N'Viên',   4500,   12),
(N'Domperidon 10mg',              N'Domperidon',                    N'Viên',    800, 1500),
(N'Nhôm - magnesi hydroxyd',      N'Nhôm hydroxyd, magnesi hydroxyd', N'Gói',  3500, 1100),
(N'Sucralfat 1g',                 N'Sucralfat',                     N'Gói',    4000,  800),
(N'Amoxicillin 500mg',            N'Amoxicillin',                   N'Viên',   1400, 3500),
(N'Amoxicillin 250mg',            N'Amoxicillin',                   N'Gói',    3000, 1500),
(N'Amoxicillin/Clavulanat 625mg', N'Amoxicillin, acid clavulanic',  N'Viên',   7500,  900),
(N'Azithromycin 250mg',           N'Azithromycin',                  N'Viên',   5500,  600),
(N'Cefixim 100mg',                N'Cefixim',                       N'Gói',    6000,  700),
(N'Cefuroxim 500mg',              N'Cefuroxim',                     N'Viên',   8500,    5),
(N'Acetylcystein 200mg',          N'Acetylcystein',                 N'Gói',    2200, 1800),
(N'Dextromethorphan 15mg',        N'Dextromethorphan',              N'Viên',    900, 1200),
(N'Siro ho thảo dược',            N'Cao lá thường xuân',            N'Chai',  38000,  150),
(N'Loratadin 10mg',               N'Loratadin',                     N'Viên',    700, 2000),
(N'Cetirizin 10mg',               N'Cetirizin',                     N'Viên',    600, 2200),
(N'Fexofenadin 180mg',            N'Fexofenadin',                   N'Viên',   4800,  900),
(N'Kem Clotrimazol 1%',           N'Clotrimazol',                   N'Tuýp',  18000,  200),
(N'Kem Hydrocortison 1%',         N'Hydrocortison',                 N'Tuýp',  25000,  180),
(N'Kem Betamethason 0,05%',       N'Betamethason dipropionat',      N'Tuýp',  28000,  160),
(N'Gel Adapalen 0,1%',            N'Adapalen',                      N'Tuýp',  75000,    8),
(N'Gel Benzoyl peroxid 5%',       N'Benzoyl peroxid',               N'Tuýp',  90000,   90),
(N'Dầu gội Ketoconazol 2%',       N'Ketoconazol',                   N'Chai',  65000,  110),
(N'Kem dưỡng ẩm Urê 10%',         N'Urê',                           N'Tuýp',  55000,  140),
(N'Oresol',                       N'Glucose khan, muối điện giải',  N'Gói',    2000, 1600),
(N'Kẽm 10mg',                     N'Kẽm gluconat',                  N'Gói',    3000, 1000),
(N'Men vi sinh',                  N'Bacillus clausii',              N'Ống',    7000,  800),
(N'Natri clorid 0,9% nhỏ mũi',    N'Natri clorid',                  N'Lọ',     5000,  600);

-- 4. 200 BỆNH NHÂN
CREATE TABLE #Ho     (Id INT, Ho NVARCHAR(20));
CREATE TABLE #TenNam (Id INT, Ten NVARCHAR(30));
CREATE TABLE #TenNu  (Id INT, Ten NVARCHAR(30));
CREATE TABLE #DiaChi (Id INT, DiaChi NVARCHAR(100));

INSERT INTO #Ho VALUES
(0,N'Nguyễn'),(1,N'Trần'),(2,N'Lê'),(3,N'Phạm'),(4,N'Huỳnh'),(5,N'Phan'),(6,N'Vũ'),(7,N'Võ'),(8,N'Đặng'),(9,N'Bùi'),
(10,N'Đỗ'),(11,N'Hồ'),(12,N'Ngô'),(13,N'Dương'),(14,N'Lý'),(15,N'Trương'),(16,N'Đinh'),(17,N'Lâm'),(18,N'Mai'),(19,N'Cao');
INSERT INTO #TenNam VALUES
(0,N'Văn Hùng'),(1,N'Minh Quân'),(2,N'Quốc Bảo'),(3,N'Gia Huy'),(4,N'Thanh Tùng'),(5,N'Đức Anh'),(6,N'Hoàng Nam'),
(7,N'Hữu Phước'),(8,N'Tuấn Kiệt'),(9,N'Văn Đạt'),(10,N'Trọng Nghĩa'),(11,N'Công Thành'),(12,N'Nhật Minh'),(13,N'Xuân Trường'),
(14,N'Chí Hiếu'),(15,N'Anh Khoa'),(16,N'Văn Lộc'),(17,N'Quang Vinh'),(18,N'Thành Long'),(19,N'Phúc Khang');
INSERT INTO #TenNu VALUES
(0,N'Thị Lan'),(1,N'Ngọc Ánh'),(2,N'Thu Hà'),(3,N'Thanh Trúc'),(4,N'Bích Ngọc'),(5,N'Thị Mỹ Duyên'),(6,N'Kim Ngân'),
(7,N'Phương Thảo'),(8,N'Thùy Linh'),(9,N'Hồng Nhung'),(10,N'Quỳnh Như'),(11,N'Thị Hoa'),(12,N'Gia Hân'),(13,N'Bảo Trân'),
(14,N'Ngọc Hân'),(15,N'Thị Tuyết'),(16,N'Khánh Vy'),(17,N'Mai Anh'),(18,N'Diễm My'),(19,N'Yến Nhi');
INSERT INTO #DiaChi VALUES
(0,N'đường Nguyễn Trãi, phường Ninh Kiều, TP. Cần Thơ'),(1,N'đường 30 Tháng 4, phường Ninh Kiều, TP. Cần Thơ'),
(2,N'đường Trần Hưng Đạo, phường Ninh Kiều, TP. Cần Thơ'),(3,N'đường Cách Mạng Tháng 8, phường Bình Thủy, TP. Cần Thơ'),
(4,N'đường Lê Hồng Phong, phường Bình Thủy, TP. Cần Thơ'),(5,N'đường Phạm Hùng, phường Cái Răng, TP. Cần Thơ'),
(6,N'đường 26 Tháng 3, phường Ô Môn, TP. Cần Thơ');

-- Dãy số 1..200. NEWID() cho số ngẫu nhiên khác nhau ở từng dòng;
-- & 2147483647 bỏ dấu âm. Lưu ra bảng tạm để giá trị không bị tính lại.
SELECT n, CHECKSUM(NEWID()) & 2147483647 AS R
INTO #So
FROM (SELECT TOP (200) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
      FROM sys.all_objects) x;

INSERT INTO dbo.BenhNhan (MaBN, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, SoTheBHYT, NgayTao)
SELECT
    'BN' + FORMAT(s.n, '000000'),
    h.Ho + N' ' + CASE WHEN s.n % 2 = 1 THEN nam.Ten ELSE nu.Ten END,
    -- 30% là trẻ em (1-15 tuổi), còn lại là người lớn (17-82 tuổi)
    CASE WHEN s.n % 10 < 3 THEN DATEADD(DAY, -(365 + s.R % (14 * 365)), @HomNay)
         ELSE DATEADD(DAY, -(17 * 366 + s.R % (65 * 365)), @HomNay) END,
    CASE WHEN s.n % 2 = 1 THEN N'Nam' ELSE N'Nữ' END,
    '0900000' + FORMAT(s.n, '000'),
    N'Số ' + CAST(1 + s.R % 300 AS NVARCHAR(5)) + N', ' + d.DiaChi,
    CASE WHEN s.n % 4 = 0 THEN NULL
         WHEN s.n % 10 < 3 THEN 'TE100' + FORMAT(s.n, '0000000000')
         ELSE 'DN400' + FORMAT(s.n, '0000000000') END,
    -- 120 người đăng ký từ trước, 80 người đăng ký rải trong 80 ngày gần nhất
    DATEADD(HOUR, 7, CAST(DATEADD(DAY,
        CASE WHEN s.n <= 120 THEN -(90 + (120 - s.n) * 2) ELSE -(200 - s.n) END, @HomNay) AS DATETIME2(0)))
FROM #So s
-- Ghép họ và tên sao cho không trùng nhau trong 200 người
INNER JOIN #Ho h       ON h.Id = ((s.n / 2) % 20 * 3 + (s.n / 2) / 20) % 20
INNER JOIN #TenNam nam ON nam.Id = (s.n / 2) % 20
INNER JOIN #TenNu nu   ON nu.Id = (s.n / 2) % 20
INNER JOIN #DiaChi d   ON d.Id = s.R % 7
ORDER BY s.n;

-- 5. BỆNH THEO KHOA (mã ICD-10) VÀ THUỐC THƯỜNG KÊ CHO TỪNG BỆNH
-- COLLATE DATABASE_DEFAULT: bảng tạm nằm trong tempdb, mặc định theo collation của server,
-- khác collation tiếng Việt của ClinicDb nên so sánh chuỗi sẽ báo lỗi.
CREATE TABLE #Benh
(
    KhoaId INT, Stt INT, MaICD VARCHAR(10) COLLATE DATABASE_DEFAULT, LyDo NVARCHAR(500), ChanDoan NVARCHAR(500)
);
INSERT INTO #Benh VALUES
(@KhoaNoi, 0, 'I10',   N'Đau đầu, chóng mặt, đo huyết áp cao',  N'Tăng huyết áp nguyên phát'),
(@KhoaNoi, 1, 'E11.9', N'Khát nước, tiểu nhiều, tái khám',      N'Đái tháo đường típ 2, không biến chứng'),
(@KhoaNoi, 2, 'K21.9', N'Ợ chua, nóng rát sau xương ức',        N'Trào ngược dạ dày - thực quản'),
(@KhoaNoi, 3, 'K29.7', N'Đau vùng thượng vị sau ăn',            N'Viêm dạ dày'),
(@KhoaNoi, 4, 'J20.9', N'Ho có đờm, mệt mỏi nhiều ngày',        N'Viêm phế quản cấp'),
(@KhoaNoi, 5, 'M54.5', N'Đau vùng thắt lưng',                   N'Đau lưng vùng thấp'),
(@KhoaNoi, 6, 'E78.5', N'Khám định kỳ, xét nghiệm mỡ máu cao',  N'Rối loạn lipid máu'),
(@KhoaDaLieu, 0, 'L20.9', N'Da khô, ngứa tái phát',             N'Viêm da cơ địa'),
(@KhoaDaLieu, 1, 'L70.0', N'Nổi mụn nhiều ở mặt',               N'Trứng cá thông thường'),
(@KhoaDaLieu, 2, 'B35.4', N'Mảng đỏ hình tròn, ngứa ở thân',    N'Nấm da thân'),
(@KhoaDaLieu, 3, 'L50.9', N'Nổi mề đay, ngứa khắp người',       N'Mày đay'),
(@KhoaDaLieu, 4, 'L23.9', N'Đỏ rát da sau khi dùng mỹ phẩm',    N'Viêm da tiếp xúc dị ứng'),
(@KhoaDaLieu, 5, 'L21.9', N'Bong vảy, ngứa da đầu',             N'Viêm da tiết bã'),
(@KhoaNhi, 0, 'J00',   N'Sổ mũi, nghẹt mũi',                    N'Viêm mũi họng cấp'),
(@KhoaNhi, 1, 'J02.9', N'Sốt, đau họng',                        N'Viêm họng cấp'),
(@KhoaNhi, 2, 'J20.9', N'Ho nhiều về đêm, khò khè',             N'Viêm phế quản cấp'),
(@KhoaNhi, 3, 'A09',   N'Tiêu chảy, nôn',                       N'Tiêu chảy cấp'),
(@KhoaNhi, 4, 'J03.9', N'Sốt cao, nuốt đau',                    N'Viêm amidan cấp');

CREATE TABLE #DonMau
(
    KhoaId INT, MaICD VARCHAR(10) COLLATE DATABASE_DEFAULT, ThuTu INT, TenThuoc NVARCHAR(150) COLLATE DATABASE_DEFAULT,
    SoLuong INT, CachDung NVARCHAR(200)
);
INSERT INTO #DonMau VALUES
(@KhoaNoi, 'I10',   1, N'Amlodipin 5mg',            30, N'Uống 1 viên buổi sáng'),
(@KhoaNoi, 'I10',   2, N'Losartan 50mg',            30, N'Uống 1 viên buổi sáng'),
(@KhoaNoi, 'I10',   3, N'Atorvastatin 20mg',        30, N'Uống 1 viên buổi tối'),
(@KhoaNoi, 'E11.9', 1, N'Metformin 500mg',          60, N'Uống 1 viên x 2 lần/ngày, trong bữa ăn'),
(@KhoaNoi, 'E11.9', 2, N'Gliclazid MR 30mg',        30, N'Uống 1 viên trước ăn sáng'),
(@KhoaNoi, 'E11.9', 3, N'Rosuvastatin 10mg',        30, N'Uống 1 viên buổi tối'),
(@KhoaNoi, 'K21.9', 1, N'Esomeprazol 40mg',         14, N'Uống 1 viên trước ăn sáng 30 phút'),
(@KhoaNoi, 'K21.9', 2, N'Nhôm - magnesi hydroxyd',  20, N'Uống 1 gói sau ăn khi ợ nóng'),
(@KhoaNoi, 'K29.7', 1, N'Omeprazol 20mg',           14, N'Uống 1 viên trước ăn sáng 30 phút'),
(@KhoaNoi, 'K29.7', 2, N'Sucralfat 1g',             20, N'Uống 1 gói trước ăn 1 giờ'),
(@KhoaNoi, 'K29.7', 3, N'Nhôm - magnesi hydroxyd',  14, N'Uống 1 gói khi đau'),
(@KhoaNoi, 'J20.9', 1, N'Acetylcystein 200mg',      15, N'Uống 1 gói x 3 lần/ngày'),
(@KhoaNoi, 'J20.9', 2, N'Paracetamol 500mg',        10, N'Uống 1 viên khi sốt trên 38,5 độ, cách 6 giờ'),
(@KhoaNoi, 'J20.9', 3, N'Dextromethorphan 15mg',    10, N'Uống 1 viên buổi tối khi ho nhiều'),
(@KhoaNoi, 'J20.9', 4, N'Azithromycin 250mg',        6, N'Uống 2 viên, 1 lần/ngày'),
(@KhoaNoi, 'M54.5', 1, N'Paracetamol 500mg',        20, N'Uống 1 viên x 3 lần/ngày khi đau'),
(@KhoaNoi, 'M54.5', 2, N'Eperison 50mg',            20, N'Uống 1 viên x 2 lần/ngày sau ăn'),
(@KhoaNoi, 'M54.5', 3, N'Meloxicam 7,5mg',          10, N'Uống 1 viên/ngày sau ăn no'),
(@KhoaNoi, 'M54.5', 4, N'Omeprazol 20mg',           10, N'Uống 1 viên trước ăn sáng'),
(@KhoaNoi, 'E78.5', 1, N'Atorvastatin 20mg',        30, N'Uống 1 viên buổi tối'),
(@KhoaDaLieu, 'L20.9', 1, N'Kem dưỡng ẩm Urê 10%',   1, N'Bôi 2 lần/ngày sau khi tắm'),
(@KhoaDaLieu, 'L20.9', 2, N'Kem Hydrocortison 1%',   1, N'Bôi lớp mỏng vùng viêm 2 lần/ngày, tối đa 7 ngày'),
(@KhoaDaLieu, 'L20.9', 3, N'Cetirizin 10mg',        10, N'Uống 1 viên buổi tối'),
(@KhoaDaLieu, 'L70.0', 1, N'Gel Benzoyl peroxid 5%', 1, N'Chấm lên mụn buổi sáng'),
(@KhoaDaLieu, 'L70.0', 2, N'Gel Adapalen 0,1%',      1, N'Bôi lớp mỏng buổi tối'),
(@KhoaDaLieu, 'B35.4', 1, N'Kem Clotrimazol 1%',     2, N'Bôi 2 lần/ngày trong 4 tuần'),
(@KhoaDaLieu, 'B35.4', 2, N'Loratadin 10mg',        10, N'Uống 1 viên/ngày khi ngứa'),
(@KhoaDaLieu, 'L50.9', 1, N'Fexofenadin 180mg',     10, N'Uống 1 viên/ngày'),
(@KhoaDaLieu, 'L23.9', 1, N'Kem Betamethason 0,05%', 1, N'Bôi lớp mỏng 1 lần/ngày, tối đa 7 ngày'),
(@KhoaDaLieu, 'L23.9', 2, N'Loratadin 10mg',        10, N'Uống 1 viên/ngày'),
(@KhoaDaLieu, 'L23.9', 3, N'Kem dưỡng ẩm Urê 10%',   1, N'Bôi khi da đã hết viêm'),
(@KhoaDaLieu, 'L21.9', 1, N'Dầu gội Ketoconazol 2%', 1, N'Gội 2 lần/tuần, để 5 phút rồi xả'),
(@KhoaDaLieu, 'L21.9', 2, N'Kem Hydrocortison 1%',   1, N'Bôi lớp mỏng vùng viêm, tối đa 7 ngày'),
(@KhoaNhi, 'J00',   1, N'Natri clorid 0,9% nhỏ mũi', 2, N'Nhỏ mỗi bên mũi 2 giọt x 3 lần/ngày'),
(@KhoaNhi, 'J00',   2, N'Paracetamol 250mg',         6, N'Uống theo cân nặng khi sốt trên 38,5 độ, cách 6 giờ'),
(@KhoaNhi, 'J02.9', 1, N'Paracetamol 250mg',         8, N'Uống theo cân nặng khi sốt trên 38,5 độ, cách 6 giờ'),
(@KhoaNhi, 'J02.9', 2, N'Amoxicillin 250mg',        14, N'Uống theo cân nặng, 2 lần/ngày'),
(@KhoaNhi, 'J02.9', 3, N'Siro ho thảo dược',         1, N'Uống theo tuổi, 2 lần/ngày'),
(@KhoaNhi, 'J20.9', 1, N'Siro ho thảo dược',         1, N'Uống theo tuổi, 2 lần/ngày'),
(@KhoaNhi, 'J20.9', 2, N'Natri clorid 0,9% nhỏ mũi', 1, N'Nhỏ mỗi bên mũi 2 giọt x 3 lần/ngày'),
(@KhoaNhi, 'J20.9', 3, N'Cefixim 100mg',            10, N'Uống theo cân nặng, 2 lần/ngày'),
(@KhoaNhi, 'A09',   1, N'Oresol',                   10, N'Pha đúng lượng nước ghi trên gói, uống từng ngụm nhỏ'),
(@KhoaNhi, 'A09',   2, N'Kẽm 10mg',                 10, N'Uống 1 lần/ngày'),
(@KhoaNhi, 'A09',   3, N'Men vi sinh',              10, N'Uống 1 ống x 2 lần/ngày'),
(@KhoaNhi, 'J03.9', 1, N'Amoxicillin 250mg',        14, N'Uống theo cân nặng, 2 lần/ngày'),
(@KhoaNhi, 'J03.9', 2, N'Paracetamol 250mg',         8, N'Uống theo cân nặng khi sốt trên 38,5 độ, cách 6 giờ');

-- Gõ sai tên thuốc thì dừng ngay, thay vì âm thầm thiếu dòng trong đơn
IF EXISTS (SELECT 1 FROM #DonMau dm WHERE NOT EXISTS (SELECT 1 FROM dbo.Thuoc t WHERE t.TenThuoc = dm.TenThuoc))
    THROW 50001, N'Có tên thuốc trong #DonMau không khớp với bảng Thuoc.', 1;

-- 6. KHOẢNG 1.000 LƯỢT KHÁM TRONG 90 NGÀY
-- Các ngày có khám: bỏ Chủ nhật (01/01/1900 là thứ Hai nên Chủ nhật có số dư 6), luôn giữ hôm nay.
SELECT d.Ngay, CASE WHEN d.Ngay = @HomNay THEN 24 ELSE 9 + (CHECKSUM(NEWID()) & 2147483647) % 9 END AS SoLuot
INTO #Ngay
FROM (SELECT DATEADD(DAY, -(n - 1), @HomNay) AS Ngay FROM #So WHERE n <= 90) d
WHERE d.Ngay = @HomNay OR DATEDIFF(DAY, '19000101', d.Ngay) % 7 <> 6;

-- Mỗi ngày xáo trộn các bệnh nhân đã đăng ký, để dưới đây lấy đúng SoLuot người khác nhau.
SELECT ng.Ngay, ng.SoLuot, bn.BenhNhanId, bn.NgaySinh,
       ROW_NUMBER() OVER (PARTITION BY ng.Ngay ORDER BY NEWID()) AS Rn,
       CHECKSUM(NEWID()) & 2147483647 AS R1,
       CHECKSUM(NEWID()) & 2147483647 AS R2
INTO #UngVien
FROM #Ngay ng
INNER JOIN dbo.BenhNhan bn ON CAST(bn.NgayTao AS DATE) <= ng.Ngay;

-- Trẻ dưới 16 tuổi vào khoa Nhi; người lớn chia Nội 60%, Da liễu 40%.
SELECT Ngay, BenhNhanId, Rn, R1, R2,
       CASE WHEN DATEADD(YEAR, 16, NgaySinh) > Ngay THEN @KhoaNhi
            WHEN R1 % 10 < 6 THEN @KhoaNoi
            ELSE @KhoaDaLieu END AS KhoaId
INTO #Kham
FROM #UngVien
WHERE Rn <= SoLuot;

-- Số thứ tự đếm lại từ 1 theo từng ngày và từng khoa.
SELECT k.*, ROW_NUMBER() OVER (PARTITION BY k.Ngay, k.KhoaId ORDER BY k.Rn) AS SoThuTu
INTO #KhamStt
FROM #Kham k;

INSERT INTO dbo.LuotKham (BenhNhanId, KhoaId, NgayKham, LyDoKham, ChanDoan, MaICD, TrangThai, SoThuTu)
SELECT k.BenhNhanId, k.KhoaId,
       DATEADD(MINUTE, 7 * 60 + 30 + (k.SoThuTu - 1) * 20, CAST(k.Ngay AS DATETIME2(0))),
       b.LyDo,
       CASE WHEN tt.TrangThai = 2 THEN b.ChanDoan END,
       CASE WHEN tt.TrangThai = 2 THEN b.MaICD END,
       tt.TrangThai, k.SoThuTu
FROM #KhamStt k
INNER JOIN #Benh b
        ON b.KhoaId = k.KhoaId
       AND b.Stt = k.R2 % (SELECT COUNT(*) FROM #Benh b2 WHERE b2.KhoaId = k.KhoaId)
CROSS APPLY (SELECT CASE
        WHEN k.Ngay = @HomNay THEN CASE k.SoThuTu WHEN 1 THEN 2 WHEN 2 THEN 1 ELSE 0 END
        WHEN k.R1 % 100 >= 95 THEN 3    -- khoảng 5% bị hủy
        ELSE 2 END AS TrangThai) tt
ORDER BY k.Ngay, k.KhoaId, k.SoThuTu;

-- Có tài khoản bác sĩ rồi (sau bước đăng nhập) thì chia đều lượt khám cho bác sĩ cùng khoa.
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
INNER JOIN BacSi bs ON bs.KhoaId = lk.KhoaId AND bs.Stt = lk.SoThuTu % bs.SoBacSi;

-- 7. ĐƠN THUỐC CHO MỌI LƯỢT ĐÃ KHÁM
INSERT INTO dbo.DonThuoc (LuotKhamId, NgayKe, LoiDan)
SELECT LuotKhamId, DATEADD(MINUTE, 15, NgayKham),
       CASE LuotKhamId % 3
            WHEN 0 THEN N'Uống thuốc đúng giờ, tái khám khi hết thuốc.'
            WHEN 1 THEN N'Uống nhiều nước, nghỉ ngơi. Tái khám nếu không đỡ sau 3 ngày.'
            ELSE N'Tái khám ngay nếu có dấu hiệu bất thường.' END
FROM dbo.LuotKham
WHERE TrangThai = 2
ORDER BY LuotKhamId;

-- Mỗi đơn lấy 1 đến 4 thuốc đầu trong đơn mẫu của bệnh; lưu giá tại lúc kê.
SELECT DonThuocId, 1 + (CHECKSUM(NEWID()) & 2147483647) % 4 AS SoThuoc
INTO #SoThuoc
FROM dbo.DonThuoc;

INSERT INTO dbo.ChiTietDonThuoc (DonThuocId, ThuocId, SoLuong, DonGia, CachDung)
SELECT dt.DonThuocId, t.ThuocId, dm.SoLuong, t.DonGia, dm.CachDung
FROM dbo.DonThuoc dt
INNER JOIN #SoThuoc st    ON st.DonThuocId = dt.DonThuocId
INNER JOIN dbo.LuotKham lk ON lk.LuotKhamId = dt.LuotKhamId
INNER JOIN #DonMau dm     ON dm.KhoaId = lk.KhoaId AND dm.MaICD = lk.MaICD AND dm.ThuTu <= st.SoThuoc
INNER JOIN dbo.Thuoc t    ON t.TenThuoc = dm.TenThuoc
ORDER BY dt.DonThuocId, dm.ThuTu;

COMMIT TRANSACTION;

-- 8. SỐ DÒNG TỪNG BẢNG
SELECT 'VaiTro' AS Bang, COUNT(*) AS SoDong FROM dbo.VaiTro
UNION ALL SELECT 'Khoa', COUNT(*) FROM dbo.Khoa
UNION ALL SELECT 'NguoiDung', COUNT(*) FROM dbo.NguoiDung
UNION ALL SELECT 'BenhNhan', COUNT(*) FROM dbo.BenhNhan
UNION ALL SELECT 'Thuoc', COUNT(*) FROM dbo.Thuoc
UNION ALL SELECT 'LuotKham', COUNT(*) FROM dbo.LuotKham
UNION ALL SELECT 'DonThuoc', COUNT(*) FROM dbo.DonThuoc
UNION ALL SELECT 'ChiTietDonThuoc', COUNT(*) FROM dbo.ChiTietDonThuoc
UNION ALL SELECT 'NhatKyTruyCap', COUNT(*) FROM dbo.NhatKyTruyCap;
GO
