# Quản lý phòng khám mini

Ứng dụng web quản lý phòng khám: tiếp nhận bệnh nhân, khám bệnh, kê đơn thuốc và báo cáo thống kê.

> Dự án đang được xây dựng. Dữ liệu hoàn toàn giả lập, không dùng dữ liệu bệnh nhân thật.

## Công nghệ

- C#, ASP.NET Web Forms trên .NET Framework 4.8
- ADO.NET và stored procedure, SQL Server LocalDB
- Bootstrap 5, jQuery

## Cài đặt

Cần có Windows và Visual Studio 2022 (workload **ASP.NET and web development**, kèm SQL Server Express LocalDB).

1. Clone repo:

   ```powershell
   git clone https://github.com/AndrewNguyenITVN/clinic-management-webforms.git
   cd clinic-management-webforms
   ```

2. Tạo file chuỗi kết nối từ bản mẫu. Thiếu file này trang web sẽ báo lỗi cấu hình.

   ```powershell
   Copy-Item ClinicManagement\ConnectionStrings.config.sample ClinicManagement\ConnectionStrings.config
   ```

3. Tạo database `ClinicDb`, stored procedure và dữ liệu mẫu. Chạy lại sẽ xóa toàn bộ dữ liệu cũ.

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d master -b -f 65001 -i ClinicManagement\Database\01_Schema.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\02_StoredProcedures.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d ClinicDb -b -f 65001 -i ClinicManagement\Database\03_SeedData.sql
   ```

   Ngày khám mẫu tính lùi từ ngày chạy script. Muốn có lại danh sách chờ của hôm nay thì chỉ cần chạy lại `03_SeedData.sql`.

4. Mở `ClinicManagement.sln` bằng Visual Studio và nhấn **F5**.

## Tài khoản demo

Bản Debug tự tạo các tài khoản này ở lần chạy đầu tiên, khi bảng `NguoiDung` còn trống. Bản Release không tạo.
Tất cả dùng chung mật khẩu `Demo@123`.

| Tên đăng nhập | Vai trò | Khoa |
|---|---|---|
| `admin` | Quản trị | |
| `tiepnhan1`, `tiepnhan2` | Tiếp nhận | |
| `bsnoi1`, `bsnoi2` | Bác sĩ | Nội tổng quát |
| `bsdalieu1`, `bsdalieu2` | Bác sĩ | Da liễu |
| `bsnhi1`, `bsnhi2` | Bác sĩ | Nhi |

Nhập sai mật khẩu 5 lần liên tiếp thì tài khoản bị khóa 15 phút.

## Chạy kiểm thử

Trong Visual Studio: menu **Test → Run All Tests**. Hoặc dùng Developer PowerShell, sau khi đã build:

```powershell
vstest.console ClinicManagement.Tests\bin\Debug\ClinicManagement.Tests.dll
```

## Cấu trúc thư mục

| Thư mục | Nội dung |
|---|---|
| `Account` | Đăng nhập, đăng xuất |
| `TiepNhan` | Bệnh nhân, đăng ký khám |
| `Kham` | Danh sách chờ, khám bệnh, đơn thuốc |
| `BaoCao` | Báo cáo, biểu đồ |
| `QuanTri` | Người dùng, thuốc, nhật ký |
| `Models` | Các lớp dữ liệu |
| `DAL` | Truy cập SQL Server |
| `Services` | Nghiệp vụ, kiểm tra đầu vào |
| `Infrastructure` | Thành phần dùng chung: băm mật khẩu, ghi log |
| `Database` | Script SQL |

Các thư mục trên nằm trong project `ClinicManagement`. Project `ClinicManagement.Tests` chứa kiểm thử tự động (MSTest).
