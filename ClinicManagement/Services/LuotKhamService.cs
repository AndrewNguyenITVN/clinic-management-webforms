using System.Collections.Generic;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Nghiệp vụ về lượt khám.</summary>
    public class LuotKhamService
    {
        public const int DoDaiLyDoToiDa = 500;

        private readonly LuotKhamRepository _repository = new LuotKhamRepository();

        public List<Khoa> LayDanhSachKhoa()
        {
            return new KhoaRepository().LayTatCa();
        }

        public List<NguoiDung> LayBacSiTheoKhoa(int khoaId)
        {
            return new NguoiDungRepository().LayBacSiTheoKhoa(khoaId);
        }

        /// <summary>
        /// Đăng ký khám hôm nay và cấp số thứ tự theo khoa. bacSiId là null khi chưa phân bác sĩ.
        /// Lý do khám sai quy tắc thì ném DuLieuKhongHopLeException và không ghi gì.
        /// </summary>
        public KetQuaDangKy DangKy(int benhNhanId, int khoaId, int? bacSiId, string lyDoKham)
        {
            lyDoKham = DinhDang.GopKhoangTrang(lyDoKham);
            if (lyDoKham.Length == 0 || lyDoKham.Length > DoDaiLyDoToiDa)
            {
                throw new DuLieuKhongHopLeException("Lý do khám phải có từ 1 đến " + DoDaiLyDoToiDa + " ký tự.");
            }

            // Khoa, bác sĩ, bệnh nhân và đăng ký trùng được kiểm tra trong procedure,
            // cùng transaction với lúc cấp số, nên không có khoảng hở giữa kiểm tra và ghi.
            return _repository.DangKy(benhNhanId, khoaId, bacSiId, lyDoKham);
        }
    }
}
