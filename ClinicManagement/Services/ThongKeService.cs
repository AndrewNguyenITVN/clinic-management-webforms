using System;
using System.Collections.Generic;
using ClinicManagement.DAL;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Số liệu cho trang chủ và báo cáo.</summary>
    public class ThongKeService
    {
        public const int SoNgayBaoCaoToiDa = 366;

        private readonly ThongKeRepository _repository = new ThongKeRepository();

        public SoLieuTrangChu LaySoLieuTrangChu()
        {
            return _repository.LaySoLieuTrangChu();
        }

        /// <summary>
        /// Số liệu báo cáo, tính cả hai ngày đầu và cuối, không tính lượt đã hủy.
        /// Khoảng ngày sai thì ném DuLieuKhongHopLeException.
        /// </summary>
        public SoLieuBaoCao LaySoLieuBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoangNgay(tuNgay, denNgay);

            return new SoLieuBaoCao
            {
                TheoNgay = _repository.LayLuotKhamTheoNgay(tuNgay, denNgay),
                TheoKhoa = _repository.LayLuotKhamTheoKhoa(tuNgay, denNgay),
                TopThuoc = _repository.LayTopThuoc(tuNgay, denNgay)
            };
        }

        /// <summary>
        /// Các lượt khám để xuất Excel, cùng cách tính với báo cáo nên số dòng bằng tổng số lượt trên trang.
        /// Khoảng ngày sai thì ném DuLieuKhongHopLeException.
        /// </summary>
        public List<LuotKhamChiTiet> LayDanhSachLuotKham(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoangNgay(tuNgay, denNgay);
            return new LuotKhamRepository().LayTheoKhoangNgay(tuNgay, denNgay);
        }

        private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay)
            {
                throw new DuLieuKhongHopLeException("Từ ngày phải trước hoặc bằng đến ngày.");
            }
            if (denNgay > DateTime.Today)
            {
                throw new DuLieuKhongHopLeException("Đến ngày không được sau hôm nay.");
            }
            if ((denNgay - tuNgay).Days + 1 > SoNgayBaoCaoToiDa)
            {
                throw new DuLieuKhongHopLeException("Khoảng ngày tối đa " + SoNgayBaoCaoToiDa + " ngày.");
            }
        }
    }
}
