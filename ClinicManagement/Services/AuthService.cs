using System;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    public enum TrangThaiDangNhap
    {
        ThanhCong,
        SaiThongTin,
        BiKhoa,
        NgungHoatDong
    }

    /// <summary>Kết quả một lần đăng nhập. NguoiDung chỉ có khi thành công.</summary>
    public class KetQuaDangNhap
    {
        public TrangThaiDangNhap TrangThai { get; set; }
        public NguoiDung NguoiDung { get; set; }
        public DateTime? KhoaDenLuc { get; set; }
    }

    /// <summary>Kiểm tra đăng nhập và khóa tài khoản khi nhập sai nhiều lần.</summary>
    public class AuthService
    {
        private const int SoLanSaiToiDa = 5;
        private const int SoPhutKhoa = 15;

        // Hash giả, dùng khi tên đăng nhập không tồn tại (xem DangNhap).
        private static readonly byte[] SaltGia;
        private static readonly byte[] HashGia = PasswordHasher.BamMatKhau("mat-khau-gia", out SaltGia);

        private readonly NguoiDungRepository _repository = new NguoiDungRepository();

        public KetQuaDangNhap DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                throw new ArgumentException("Tên đăng nhập không được để trống.", nameof(tenDangNhap));
            }
            if (string.IsNullOrEmpty(matKhau))
            {
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(matKhau));
            }

            NguoiDung nguoiDung = _repository.LayTheoTenDangNhap(tenDangNhap.Trim());
            if (nguoiDung == null)
            {
                // Vẫn băm một lần để thời gian trả lời giống như khi tên đăng nhập có thật,
                // nếu không có thể đo thời gian để dò ra tên nào tồn tại.
                PasswordHasher.KiemTraMatKhau(matKhau, HashGia, SaltGia);
                return new KetQuaDangNhap { TrangThai = TrangThaiDangNhap.SaiThongTin };
            }

            if (nguoiDung.KhoaDenLuc > DateTime.Now)
            {
                return BiKhoa(nguoiDung.KhoaDenLuc);
            }

            if (!PasswordHasher.KiemTraMatKhau(matKhau, nguoiDung.MatKhauHash, nguoiDung.MatKhauSalt))
            {
                DateTime? khoaDenLuc = _repository.GhiDangNhapSai(nguoiDung.NguoiDungId, SoLanSaiToiDa, SoPhutKhoa);
                return khoaDenLuc.HasValue
                    ? BiKhoa(khoaDenLuc)
                    : new KetQuaDangNhap { TrangThai = TrangThaiDangNhap.SaiThongTin };
            }

            // Chỉ báo ngừng hoạt động khi mật khẩu đúng, để người lạ không biết tài khoản này có thật.
            if (!nguoiDung.DangHoatDong)
            {
                return new KetQuaDangNhap { TrangThai = TrangThaiDangNhap.NgungHoatDong };
            }

            if (!_repository.GhiDangNhapDung(nguoiDung.NguoiDungId))
            {
                return BiKhoa(DateTime.Now.AddMinutes(SoPhutKhoa));
            }

            return new KetQuaDangNhap { TrangThai = TrangThaiDangNhap.ThanhCong, NguoiDung = nguoiDung };
        }

        /// <summary>
        /// Người dùng của một cookie đăng nhập. Trả về null nếu tài khoản không còn, đã bị khóa,
        /// hoặc đã đặt lại mật khẩu sau khi cookie được tạo.
        /// </summary>
        public NguoiDung LayNguoiDungCuaPhien(int nguoiDungId, string maPhien)
        {
            NguoiDung nguoiDung = _repository.LayPhien(nguoiDungId);
            return nguoiDung != null && nguoiDung.DangHoatDong && nguoiDung.MaPhien == maPhien
                ? nguoiDung
                : null;
        }

        private static KetQuaDangNhap BiKhoa(DateTime? khoaDenLuc)
        {
            return new KetQuaDangNhap { TrangThai = TrangThaiDangNhap.BiKhoa, KhoaDenLuc = khoaDenLuc };
        }
    }
}
