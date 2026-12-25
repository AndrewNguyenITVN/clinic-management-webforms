#if DEBUG   // bản Release không có lớp này, nên mật khẩu demo không lọt ra bản chạy thật
using System;
using System.Collections.Generic;
using System.Linq;
using ClinicManagement.DAL;
using ClinicManagement.Models;

namespace ClinicManagement.Infrastructure
{
    /// <summary>Tạo tài khoản demo khi bảng NguoiDung trống. Danh sách có trong README.</summary>
    public static class TaiKhoanMau
    {
        private const string MatKhauDemo = "Demo@123";

        public static void TaoNeuChuaCo()
        {
            var repository = new NguoiDungRepository();
            if (repository.Dem() > 0)
            {
                return;
            }

            List<Khoa> cacKhoa = new KhoaRepository().LayTatCa();
            if (cacKhoa.Count == 0)
            {
                throw new InvalidOperationException("Chưa có dữ liệu khoa. Hãy chạy Database/03_SeedData.sql trước.");
            }
            int khoaNoi = cacKhoa.Single(k => k.TenKhoa == "Nội tổng quát").KhoaId;
            int khoaDaLieu = cacKhoa.Single(k => k.TenKhoa == "Da liễu").KhoaId;
            int khoaNhi = cacKhoa.Single(k => k.TenKhoa == "Nhi").KhoaId;

            Tao(repository, "admin", "Quản trị viên", VaiTro.Admin, null);
            Tao(repository, "tiepnhan1", "Lê Thị Thu", VaiTro.TiepNhan, null);
            Tao(repository, "tiepnhan2", "Trần Văn Phúc", VaiTro.TiepNhan, null);
            Tao(repository, "bsnoi1", "BS. Nguyễn Văn An", VaiTro.BacSi, khoaNoi);
            Tao(repository, "bsnoi2", "BS. Phạm Thị Bình", VaiTro.BacSi, khoaNoi);
            Tao(repository, "bsdalieu1", "BS. Võ Minh Châu", VaiTro.BacSi, khoaDaLieu);
            Tao(repository, "bsdalieu2", "BS. Đặng Quốc Dũng", VaiTro.BacSi, khoaDaLieu);
            Tao(repository, "bsnhi1", "BS. Huỳnh Ngọc Giang", VaiTro.BacSi, khoaNhi);
            Tao(repository, "bsnhi2", "BS. Bùi Thanh Hải", VaiTro.BacSi, khoaNhi);

            // Lượt khám mẫu được tạo trước khi có bác sĩ, nên gán bác sĩ tại đây.
            repository.GanBacSiChoLuotKhamMau();
        }

        private static void Tao(NguoiDungRepository repository, string tenDangNhap, string hoTen, string vaiTro, int? khoaId)
        {
            byte[] salt;
            byte[] hash = PasswordHasher.BamMatKhau(MatKhauDemo, out salt);
            repository.Them(new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                MatKhauHash = hash,
                MatKhauSalt = salt,
                HoTen = hoTen,
                TenVaiTro = vaiTro,
                KhoaId = khoaId
            });
        }
    }
}
#endif
