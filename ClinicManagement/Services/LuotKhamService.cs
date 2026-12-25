using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Nghiệp vụ về lượt khám.</summary>
    public class LuotKhamService
    {
        public const int DoDaiLyDoToiDa = 500;
        public const int DoDaiChanDoanToiDa = 500;

        /// <summary>Mã ICD-10: một chữ cái và 2 chữ số, có thể thêm dấu chấm và 1-2 chữ số (J20 hoặc J20.9).</summary>
        public const string MauMaICD = @"[A-Za-z][0-9]{2}(\.[0-9]{1,2})?";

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

        /// <summary>Lượt chờ khám và đang khám hôm nay mà người này được xem.</summary>
        public List<LuotKhamChiTiet> LayDanhSachCho(NguoiDung nguoiXem)
        {
            return _repository.LayDanhSachCho(LayKhoaDuocXem(nguoiXem));
        }

        /// <summary>Trả về null nếu lượt khám không tồn tại hoặc người này không có quyền xem.</summary>
        public LuotKhamChiTiet LayTheoId(int luotKhamId, NguoiDung nguoiXem)
        {
            return _repository.LayTheoId(luotKhamId, LayKhoaDuocXem(nguoiXem));
        }

        /// <summary>5 lần khám gần nhất của bệnh nhân, chỉ gồm lượt mà người này được xem.</summary>
        public List<LuotKhamChiTiet> LayLichSu(LuotKham luotKham, NguoiDung nguoiXem)
        {
            return _repository.LayLichSu(luotKham.BenhNhanId, luotKham.LuotKhamId, LayKhoaDuocXem(nguoiXem));
        }

        /// <summary>Trả về false nếu lượt khám không còn chờ, hoặc người gọi không phải bác sĩ khoa đó.</summary>
        public bool GoiKham(int luotKhamId, NguoiDung bacSi)
        {
            return _repository.GoiKham(luotKhamId, bacSi.NguoiDungId);
        }

        /// <summary>
        /// Lưu chẩn đoán; hoanThanh là true thì kết thúc lượt khám.
        /// Trả về false nếu lượt khám không do bác sĩ này đang khám.
        /// Dữ liệu sai thì ném DuLieuKhongHopLeException và không ghi gì.
        /// </summary>
        public bool LuuKham(int luotKhamId, NguoiDung bacSi, string chanDoan, string maICD, bool hoanThanh)
        {
            chanDoan = DinhDang.GopKhoangTrang(chanDoan);
            if (chanDoan.Length == 0 || chanDoan.Length > DoDaiChanDoanToiDa)
            {
                throw new DuLieuKhongHopLeException("Chẩn đoán phải có từ 1 đến " + DoDaiChanDoanToiDa + " ký tự.");
            }

            maICD = (maICD ?? string.Empty).Trim().ToUpperInvariant();
            if (!Regex.IsMatch(maICD, "^(" + MauMaICD + @")\z"))
            {
                throw new DuLieuKhongHopLeException("Mã ICD-10 không đúng dạng, ví dụ J20 hoặc J20.9.");
            }

            return _repository.LuuKham(luotKhamId, bacSi.NguoiDungId, chanDoan, maICD, hoanThanh);
        }

        // null nghĩa là xem được mọi khoa, nên chỉ trả về null khi chắc chắn là admin.
        // Bác sĩ chưa được gán khoa thì nhận 0: không khoa nào có mã 0 nên không thấy gì.
        internal static int? LayKhoaDuocXem(NguoiDung nguoiXem)
        {
            if (nguoiXem.TenVaiTro == VaiTro.Admin)
            {
                return null;
            }
            return nguoiXem.KhoaId ?? 0;
        }
    }
}
