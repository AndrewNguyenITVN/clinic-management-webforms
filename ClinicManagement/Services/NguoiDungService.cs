using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Quản lý tài khoản. Chỉ trang trong thư mục QuanTri (admin) dùng lớp này.</summary>
    public class NguoiDungService
    {
        public const int DoDaiHoTenToiDa = 100;

        /// <summary>Tên đăng nhập: 3 đến 50 ký tự, bắt đầu bằng chữ, chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.</summary>
        public const string MauTenDangNhap = "[A-Za-z][A-Za-z0-9._]{2,49}";

        private const int DoDaiMatKhau = 12;

        private readonly NguoiDungRepository _repository = new NguoiDungRepository();

        public List<NguoiDung> LayTatCa()
        {
            return _repository.LayTatCa();
        }

        public List<Khoa> LayDanhSachKhoa()
        {
            return new KhoaRepository().LayTatCa();
        }

        /// <summary>
        /// Thêm tài khoản và trả về mật khẩu ngẫu nhiên. Mật khẩu không được lưu ở đâu cả,
        /// nên nơi gọi phải hiện cho admin ngay.
        /// Dữ liệu sai hoặc trùng tên thì ném DuLieuKhongHopLeException và không ghi gì.
        /// </summary>
        public string Them(NguoiDung nguoiDung)
        {
            nguoiDung.TenDangNhap = (nguoiDung.TenDangNhap ?? string.Empty).Trim().ToLowerInvariant();
            nguoiDung.HoTen = DinhDang.GopKhoangTrang(nguoiDung.HoTen);
            KiemTra(nguoiDung);

            string matKhau = PasswordHasher.TaoMatKhauNgauNhien(DoDaiMatKhau);
            byte[] salt;
            nguoiDung.MatKhauHash = PasswordHasher.BamMatKhau(matKhau, out salt);
            nguoiDung.MatKhauSalt = salt;

            if (!_repository.Them(nguoiDung))
            {
                throw new DuLieuKhongHopLeException("Tên đăng nhập " + nguoiDung.TenDangNhap + " đã có người dùng.");
            }
            return matKhau;
        }

        /// <summary>Khóa hoặc mở khóa. Trả về false nếu không có tài khoản này.</summary>
        public bool DatTrangThai(int nguoiDungId, bool dangHoatDong, NguoiDung nguoiThucHien)
        {
            KhongTuLamVoiMinh(nguoiDungId, nguoiThucHien);
            return _repository.DatTrangThai(nguoiDungId, dangHoatDong);
        }

        /// <summary>Đặt mật khẩu ngẫu nhiên mới và trả về mật khẩu đó; null nếu không có tài khoản này.</summary>
        public string DatLaiMatKhau(int nguoiDungId, NguoiDung nguoiThucHien)
        {
            KhongTuLamVoiMinh(nguoiDungId, nguoiThucHien);

            string matKhau = PasswordHasher.TaoMatKhauNgauNhien(DoDaiMatKhau);
            byte[] salt;
            byte[] hash = PasswordHasher.BamMatKhau(matKhau, out salt);
            return _repository.DatMatKhau(nguoiDungId, hash, salt) ? matKhau : null;
        }

        // Nhờ quy tắc này luôn còn ít nhất một admin đăng nhập được: chính người đang thao tác.
        private static void KhongTuLamVoiMinh(int nguoiDungId, NguoiDung nguoiThucHien)
        {
            if (nguoiDungId == nguoiThucHien.NguoiDungId)
            {
                throw new DuLieuKhongHopLeException("Không thể khóa hoặc đặt lại mật khẩu của chính mình.");
            }
        }

        private void KiemTra(NguoiDung nguoiDung)
        {
            if (!Regex.IsMatch(nguoiDung.TenDangNhap, "^(" + MauTenDangNhap + @")\z"))
            {
                throw new DuLieuKhongHopLeException(
                    "Tên đăng nhập từ 3 đến 50 ký tự, bắt đầu bằng chữ, chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.");
            }
            if (nguoiDung.HoTen.Length == 0 || nguoiDung.HoTen.Length > DoDaiHoTenToiDa)
            {
                throw new DuLieuKhongHopLeException("Họ tên phải có từ 1 đến " + DoDaiHoTenToiDa + " ký tự.");
            }

            switch (nguoiDung.TenVaiTro)
            {
                case VaiTro.BacSi:
                    if (LayDanhSachKhoa().All(k => k.KhoaId != nguoiDung.KhoaId))
                    {
                        throw new DuLieuKhongHopLeException("Bác sĩ phải thuộc một khoa.");
                    }
                    break;
                case VaiTro.Admin:
                case VaiTro.TiepNhan:
                    nguoiDung.KhoaId = null;    // chỉ bác sĩ mới thuộc khoa
                    break;
                default:
                    throw new DuLieuKhongHopLeException("Vui lòng chọn vai trò.");
            }
        }
    }
}
