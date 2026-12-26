using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Nghiệp vụ về bệnh nhân.</summary>
    public class BenhNhanService
    {
        private const int DoDaiTuKhoaToiDa = 100;
        private const int KichThuocTrangToiDa = 100;
        private const int DoDaiTuKhoaGoiYToiThieu = 2;
        private const int SoGoiYToiDa = 10;
        private const int DoDaiHoTenToiDa = 100;
        private const int DoDaiDiaChiToiDa = 200;

        /// <summary>Số di động Việt Nam: 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09.</summary>
        public const string MauSoDienThoai = "0[35789][0-9]{8}";

        /// <summary>Thẻ BHYT: 2 chữ cái và 13 chữ số, hoặc mã số 10 chữ số.</summary>
        public const string MauSoTheBHYT = "[A-Za-z]{2}[0-9]{13}|[0-9]{10}";

        public static readonly DateTime NgaySinhSomNhat = new DateTime(1900, 1, 1);

        private readonly BenhNhanRepository _repository = new BenhNhanRepository();

        /// <summary>
        /// Tìm theo họ tên, mã BN hoặc số điện thoại. Từ khóa rỗng thì lấy tất cả.
        /// Trang đánh số từ 1; tongSoDong là tổng số kết quả của mọi trang.
        /// </summary>
        public List<BenhNhan> TimKiem(string tuKhoa, int trang, int kichThuocTrang, out int tongSoDong)
        {
            tuKhoa = (tuKhoa ?? string.Empty).Trim();
            if (tuKhoa.Length > DoDaiTuKhoaToiDa)
            {
                throw new ArgumentException("Từ khóa quá dài.", nameof(tuKhoa));
            }
            if (trang < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(trang), "Số trang phải từ 1 trở lên.");
            }
            if (kichThuocTrang < 1 || kichThuocTrang > KichThuocTrangToiDa)
            {
                throw new ArgumentOutOfRangeException(nameof(kichThuocTrang), "Kích thước trang không hợp lệ.");
            }

            return _repository.TimKiem(tuKhoa, trang, kichThuocTrang, out tongSoDong);
        }

        /// <summary>
        /// Tối đa 10 bệnh nhân để gợi ý trong lúc gõ. Từ khóa chưa đủ 2 ký tự hoặc quá dài thì trả về danh sách rỗng,
        /// không báo lỗi, vì người dùng còn đang gõ.
        /// </summary>
        public List<GoiYBenhNhan> GoiY(string tuKhoa)
        {
            var ketQua = new List<GoiYBenhNhan>();
            tuKhoa = (tuKhoa ?? string.Empty).Trim();
            if (tuKhoa.Length < DoDaiTuKhoaGoiYToiThieu || tuKhoa.Length > DoDaiTuKhoaToiDa)
            {
                return ketQua;
            }

            int tongSoDong;     // không dùng tới, gợi ý chỉ cần trang đầu
            foreach (BenhNhan benhNhan in TimKiem(tuKhoa, 1, SoGoiYToiDa, out tongSoDong))
            {
                ketQua.Add(new GoiYBenhNhan
                {
                    BenhNhanId = benhNhan.BenhNhanId,
                    MaBN = benhNhan.MaBN,
                    HoTen = benhNhan.HoTen,
                    NgaySinh = benhNhan.NgaySinh.ToString("dd/MM/yyyy"),
                    SoDienThoai = DinhDang.CheSoDienThoai(benhNhan.SoDienThoai)
                });
            }
            return ketQua;
        }

        /// <summary>Trả về null nếu không có bệnh nhân này.</summary>
        public BenhNhan LayTheoId(int benhNhanId)
        {
            return _repository.LayTheoId(benhNhanId);
        }

        /// <summary>
        /// Những bệnh nhân khác đang dùng số điện thoại này. Trùng số chỉ để cảnh báo, không cấm,
        /// vì cha mẹ thường dùng số của mình để đăng ký cho con.
        /// </summary>
        public List<BenhNhan> LayNguoiTrungSoDienThoai(string soDienThoai, int boQuaId)
        {
            return _repository.LayTheoSoDienThoai((soDienThoai ?? string.Empty).Trim(), boQuaId);
        }

        /// <summary>
        /// Thêm bệnh nhân; BenhNhanId và MaBN được gán sau khi lưu.
        /// Dữ liệu sai thì ném DuLieuKhongHopLeException và không ghi gì.
        /// </summary>
        public void Them(BenhNhan benhNhan)
        {
            ChuanHoa(benhNhan);
            KiemTra(benhNhan);
            _repository.Them(benhNhan);
        }

        /// <summary>
        /// Trả về false nếu không tìm thấy bệnh nhân để sửa.
        /// Dữ liệu sai thì ném DuLieuKhongHopLeException và không ghi gì.
        /// </summary>
        public bool Sua(BenhNhan benhNhan)
        {
            ChuanHoa(benhNhan);
            KiemTra(benhNhan);
            return _repository.Sua(benhNhan);
        }

        /// <summary>Đúng dạng số di động Việt Nam, không có khoảng trắng hay dấu chấm. null thì trả về false.</summary>
        public static bool LaSoDienThoaiHopLe(string soDienThoai)
        {
            return soDienThoai != null && KhopToanBo(soDienThoai, MauSoDienThoai);
        }

        // Đưa dữ liệu về một dạng thống nhất trước khi kiểm tra và lưu.
        private static void ChuanHoa(BenhNhan benhNhan)
        {
            benhNhan.HoTen = DinhDang.GopKhoangTrang(benhNhan.HoTen);
            benhNhan.GioiTinh = (benhNhan.GioiTinh ?? string.Empty).Trim();
            benhNhan.SoDienThoai = (benhNhan.SoDienThoai ?? string.Empty).Trim();

            // Hai ô không bắt buộc: bỏ trống thì lưu NULL, không lưu chuỗi rỗng.
            string diaChi = DinhDang.GopKhoangTrang(benhNhan.DiaChi);
            benhNhan.DiaChi = diaChi.Length == 0 ? null : diaChi;

            string soThe = (benhNhan.SoTheBHYT ?? string.Empty).Trim().ToUpperInvariant();
            benhNhan.SoTheBHYT = soThe.Length == 0 ? null : soThe;
        }

        // Kiểm tra lại dù trang đã có Validator, vì Service có thể được gọi từ nơi khác,
        // và chuỗi quá dài sẽ bị SqlParameter cắt mà không báo lỗi.
        private static void KiemTra(BenhNhan benhNhan)
        {
            if (benhNhan.HoTen.Length == 0 || benhNhan.HoTen.Length > DoDaiHoTenToiDa)
            {
                throw new DuLieuKhongHopLeException("Họ tên phải có từ 1 đến " + DoDaiHoTenToiDa + " ký tự.");
            }
            if (benhNhan.NgaySinh < NgaySinhSomNhat || benhNhan.NgaySinh.Date > DateTime.Today)
            {
                throw new DuLieuKhongHopLeException("Ngày sinh phải từ năm 1900 và không sau hôm nay.");
            }
            if (benhNhan.GioiTinh != "Nam" && benhNhan.GioiTinh != "Nữ" && benhNhan.GioiTinh != "Khác")
            {
                throw new DuLieuKhongHopLeException("Giới tính phải là Nam, Nữ hoặc Khác.");
            }
            if (!LaSoDienThoaiHopLe(benhNhan.SoDienThoai))
            {
                throw new DuLieuKhongHopLeException("Số điện thoại không phải số di động Việt Nam.");
            }
            if (benhNhan.DiaChi != null && benhNhan.DiaChi.Length > DoDaiDiaChiToiDa)
            {
                throw new DuLieuKhongHopLeException("Địa chỉ tối đa " + DoDaiDiaChiToiDa + " ký tự.");
            }
            if (benhNhan.SoTheBHYT != null && !KhopToanBo(benhNhan.SoTheBHYT, MauSoTheBHYT))
            {
                throw new DuLieuKhongHopLeException("Số thẻ BHYT gồm 2 chữ và 13 số, hoặc 10 số.");
            }
        }

        // ^ và \z buộc cả chuỗi phải khớp, không chỉ một đoạn bên trong.
        private static bool KhopToanBo(string giaTri, string mau)
        {
            return Regex.IsMatch(giaTri, "^(" + mau + @")\z");
        }
    }
}
