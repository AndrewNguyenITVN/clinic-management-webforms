# Quản lý phòng khám mini

Ứng dụng web cho phòng khám nhỏ, đi hết một lượt khám: tiếp nhận bệnh nhân, cấp số thứ tự, khám và chẩn đoán, kê đơn có trừ kho, in đơn thuốc, báo cáo.

Đây là dự án cá nhân để học ASP.NET Web Forms. **Toàn bộ dữ liệu là giả lập**, không dùng dữ liệu bệnh nhân thật.

<!-- Khi có video demo: thay link bên dưới rồi đưa dòng này ra ngoài ghi chú.
**[Xem video demo](https://link-video)**
-->

![Màn hình khám bệnh: chẩn đoán, mã ICD-10 và kê đơn nhiều thuốc](docs/images/kham-benh.png)

[Tính năng](#tính-năng) · [Điểm kỹ thuật](#điểm-kỹ-thuật) · [Database](#sơ-đồ-database) · [Cài đặt](#cài-đặt) · [Tài khoản demo](#tài-khoản-demo) · [Giới hạn](#giới-hạn-hiện-tại)

## Tính năng

**Tiếp nhận**
- Tìm bệnh nhân theo họ tên (gõ không dấu vẫn ra), mã BN hoặc số điện thoại, có gợi ý trong lúc gõ
- Thêm, sửa hồ sơ; cảnh báo khi trùng số điện thoại
- Đăng ký khám: chọn khoa, chọn bác sĩ, cấp số thứ tự

**Bác sĩ**
- Danh sách chờ của khoa mình, gọi khám
- Ghi chẩn đoán và mã ICD-10, xem các lần khám gần nhất
- Kê đơn nhiều thuốc, tự trừ tồn kho, in đơn khổ A5

**Quản trị**
- Biểu đồ lượt khám theo ngày và theo khoa, 10 thuốc kê nhiều nhất, xuất Excel
- Quản lý thuốc (cảnh báo sắp hết) và người dùng (khóa, mở khóa, đặt lại mật khẩu)
- Nhật ký truy cập: ai đã xem, sửa, in hồ sơ nào, lúc nào

| Tìm bệnh nhân có gợi ý | Báo cáo |
|---|---|
| ![Gõ "nguyen" hiện danh sách bệnh nhân họ Nguyễn](docs/images/benh-nhan.png) | ![Biểu đồ lượt khám và thuốc kê nhiều nhất](docs/images/bao-cao.png) |

| In đơn thuốc khổ A5 | Nhật ký truy cập |
|---|---|
| ![Đơn thuốc trên khổ giấy A5](docs/images/in-don-thuoc.png) | ![Danh sách ai đã xem, sửa, in hồ sơ nào](docs/images/nhat-ky.png) |

## Điểm kỹ thuật

- **Kê đơn trong một transaction.** Lưu đơn và trừ kho cùng thành công hoặc cùng hủy. Các đơn trừ kho theo cùng thứ tự mã thuốc để tránh deadlock. → [DonThuocService.cs](ClinicManagement/Services/DonThuocService.cs)
- **Phân quyền ở máy chủ.** Bác sĩ chỉ đọc được lượt khám của khoa mình vì câu SQL đã lọc theo khoa, không chỉ ẩn trên giao diện. → [LuotKhamService.cs](ClinicManagement/Services/LuotKhamService.cs), [02_StoredProcedures.sql](ClinicManagement/Database/02_StoredProcedures.sql)
- **Mật khẩu băm bằng PBKDF2-SHA256**, 100.000 vòng, salt riêng từng người. Sai 5 lần thì khóa 15 phút. → [PasswordHasher.cs](ClinicManagement/Infrastructure/PasswordHasher.cs)
- **Khóa tài khoản có hiệu lực ngay.** Vai trò và trạng thái được đọc từ database ở mỗi request, không tin vào cookie. → [AuthHelper.cs](ClinicManagement/Infrastructure/AuthHelper.cs)
- **Không ghi được nhật ký thì không cho xem hồ sơ.** → [NhatKyService.cs](ClinicManagement/Infrastructure/NhatKyService.cs)
- **Trang lỗi có mã.** Người dùng chỉ thấy mã lỗi, chi tiết nằm trong file log ở máy chủ. → [Global.asax.cs](ClinicManagement/Global.asax.cs)
- **Mọi câu SQL là stored procedure có tham số**, không nối chuỗi. → [DAL](ClinicManagement/DAL)

## Công nghệ

| Phần | Dùng |
|---|---|
| Web | C#, ASP.NET Web Forms, .NET Framework 4.8 |
| Dữ liệu | SQL Server LocalDB, ADO.NET, stored procedure |
| Giao diện | Bootstrap 5, jQuery, Chart.js |
| Xuất Excel | ClosedXML |
| Kiểm thử | MSTest |

## Sơ đồ database

```mermaid
erDiagram
    VaiTro ||--o{ NguoiDung : "có"
    Khoa |o--o{ NguoiDung : "gồm bác sĩ"
    BenhNhan ||--o{ LuotKham : "đến khám"
    Khoa ||--o{ LuotKham : "tiếp nhận"
    NguoiDung |o--o{ LuotKham : "bác sĩ khám"
    LuotKham ||--o| DonThuoc : "có tối đa một"
    DonThuoc ||--o{ ChiTietDonThuoc : "gồm"
    Thuoc ||--o{ ChiTietDonThuoc : "được kê"
    NguoiDung ||--o{ NhatKyTruyCap : "tạo ra"

    VaiTro {
        int VaiTroId PK
        varchar TenVaiTro UK
    }
    Khoa {
        int KhoaId PK
        nvarchar TenKhoa UK
    }
    NguoiDung {
        int NguoiDungId PK
        varchar TenDangNhap UK
        varbinary MatKhauHash
        varbinary MatKhauSalt
        nvarchar HoTen
        int VaiTroId FK
        int KhoaId FK "NULL nếu không phải bác sĩ"
        bit DangHoatDong
        int SoLanSai
        datetime2 KhoaDenLuc "tạm khóa khi sai mật khẩu"
    }
    BenhNhan {
        int BenhNhanId PK
        varchar MaBN UK "dạng BN000123"
        nvarchar HoTen
        date NgaySinh
        nvarchar GioiTinh
        varchar SoDienThoai
        nvarchar DiaChi
        varchar SoTheBHYT
        datetime2 NgayTao
    }
    LuotKham {
        int LuotKhamId PK
        int BenhNhanId FK
        int KhoaId FK
        int BacSiId FK "NULL khi chưa phân"
        datetime2 NgayKham
        nvarchar LyDoKham
        nvarchar ChanDoan
        varchar MaICD
        tinyint TrangThai "0 chờ, 1 đang khám, 2 đã khám, 3 hủy"
        int SoThuTu
    }
    Thuoc {
        int ThuocId PK
        nvarchar TenThuoc
        nvarchar HoatChat
        nvarchar DonViTinh
        decimal DonGia
        int TonKho
    }
    DonThuoc {
        int DonThuocId PK
        int LuotKhamId FK, UK
        datetime2 NgayKe
        nvarchar LoiDan
    }
    ChiTietDonThuoc {
        int ChiTietDonThuocId PK
        int DonThuocId FK
        int ThuocId FK
        int SoLuong
        decimal DonGia "giá lúc kê đơn"
        nvarchar CachDung
    }
    NhatKyTruyCap {
        bigint NhatKyId PK
        int NguoiDungId FK
        nvarchar HanhDong
        varchar BangLienQuan
        int BanGhiId
        datetime2 ThoiGian
        varchar DiaChiIP
    }
```

`NhatKyTruyCap.BanGhiId` không có khóa ngoại, vì nó trỏ tới bệnh nhân, lượt khám hoặc đơn thuốc tùy theo `BangLienQuan`.

## Cài đặt

Cần có Windows và Visual Studio 2022 (workload **ASP.NET and web development**, kèm SQL Server Express LocalDB). Lần build đầu cần có mạng để tải gói NuGet.

1. Clone repo:

   ```powershell
   git clone https://github.com/AndrewNguyenITVN/clinic-management-webforms.git
   cd clinic-management-webforms
   ```

2. Tạo file chuỗi kết nối từ bản mẫu. File này không có trên git; thiếu nó trang web sẽ báo lỗi cấu hình.

   ```powershell
   Copy-Item ClinicManagement\ConnectionStrings.config.sample ClinicManagement\ConnectionStrings.config
   ```

3. Tạo database `ClinicDb`, stored procedure và dữ liệu mẫu. **Chạy lại `01_Schema.sql` sẽ xóa toàn bộ dữ liệu cũ.**

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d master -b -f 65001 -i ClinicManagement\Database\01_Schema.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\02_StoredProcedures.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\03_SeedData.sql
   ```

   Máy không có `sqlcmd` thì mở lần lượt ba file bằng SQL Server Management Studio, kết nối tới `(localdb)\MSSQLLocalDB` và chạy.

4. Mở `ClinicManagement.sln` bằng Visual Studio và nhấn **F5**.

Dữ liệu mẫu tính ngày khám lùi từ ngày chạy script. Sang ngày khác, muốn có lại danh sách chờ của hôm nay thì chạy lại `03_SeedData.sql`. Lệnh này tạo lại bệnh nhân, lượt khám và thuốc, còn tài khoản được giữ nguyên.

Khi trang báo **"Có lỗi xảy ra"**, tìm mã lỗi trong thư mục `ClinicManagement\App_Data\Logs`.

## Tài khoản demo

Mật khẩu chung: `Demo@123`

| Tên đăng nhập | Vai trò | Khoa |
|---|---|---|
| `admin` | Quản trị | |
| `tiepnhan1`, `tiepnhan2` | Tiếp nhận | |
| `bsnoi1`, `bsnoi2` | Bác sĩ | Nội tổng quát |
| `bsdalieu1`, `bsdalieu2` | Bác sĩ | Da liễu |
| `bsnhi1`, `bsnhi2` | Bác sĩ | Nhi |

Bản Debug tự tạo các tài khoản này ở lần chạy đầu tiên, khi bảng `NguoiDung` còn trống. Bản Release không tạo.

**Thử nhanh một lượt khám:** `tiepnhan1` đăng ký khám khoa Nội cho một bệnh nhân → `bsnoi1` gọi khám, lưu chẩn đoán, kê đơn, in đơn → `admin` xem báo cáo và nhật ký.

## Chạy kiểm thử

Trong Visual Studio: menu **Test → Run All Tests**. Hoặc dùng Developer PowerShell, sau khi đã build:

```powershell
vstest.console ClinicManagement.Tests\bin\Debug\ClinicManagement.Tests.dll
```

Unit test không cần database. Phần được kiểm thử: băm mật khẩu, tính tuổi, số điện thoại, tổng tiền đơn thuốc.

## Cấu trúc thư mục

Một yêu cầu đi theo thứ tự: **Trang `.aspx` → `Services` → `DAL` → stored procedure**. Trang chỉ lo hiển thị, quy tắc nghiệp vụ nằm ở `Services`, chỉ `DAL` gọi database.

| Thư mục | Nội dung |
|---|---|
| `Account` | Đăng nhập, đăng xuất |
| `TiepNhan` | Bệnh nhân, đăng ký khám |
| `Kham` | Danh sách chờ, khám bệnh, đơn thuốc |
| `BaoCao` | Báo cáo, biểu đồ |
| `QuanTri` | Người dùng, thuốc, nhật ký |
| `Services` | Nghiệp vụ, kiểm tra đầu vào |
| `DAL` | Truy cập SQL Server |
| `Models` | Các lớp dữ liệu |
| `Infrastructure` | Thành phần dùng chung: đăng nhập, băm mật khẩu, nhật ký, ghi log lỗi |
| `Database` | Script SQL |

Các thư mục trên nằm trong project `ClinicManagement`. Project `ClinicManagement.Tests` chứa unit test.

## Giới hạn hiện tại

- Chưa có trang để người dùng tự đổi mật khẩu; quản trị viên đặt lại giúp.
- Chưa có nút hủy lượt khám và chưa sửa được đơn thuốc đã lưu.
- Chưa có thanh toán, xét nghiệm và kết nối với cổng BHYT.
- Mã ICD-10 chỉ được kiểm tra đúng dạng, chưa đối chiếu với danh mục.
- Tìm theo họ tên quét cả bảng, phù hợp với dữ liệu nhỏ.
