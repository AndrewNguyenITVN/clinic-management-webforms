using System;
using System.Collections.Generic;
using System.Web;
using ClinicManagement.DAL;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Infrastructure
{
    /// <summary>Nhật ký truy cập hồ sơ bệnh nhân: ai, làm gì, bản ghi nào, lúc nào, từ đâu.</summary>
    public static class NhatKyService
    {
        /// <summary>
        /// Ghi một dòng cho người đang đăng nhập. Dùng NhatKyHanhDong và NhatKyBang cho hai tham số đầu.
        /// Không bắt lỗi ở đây: ghi không được thì trang báo lỗi, chứ không cho xem hồ sơ mà không để lại dấu vết.
        /// </summary>
        public static void Ghi(string hanhDong, string bang, int? banGhiId)
        {
            new NhatKyRepository().Ghi(new NhatKyTruyCap
            {
                // Người và IP do máy chủ tự lấy, trình duyệt không gửi lên nên không giả được.
                NguoiDungId = AuthHelper.LayNguoiDungHienTai().NguoiDungId,
                HanhDong = hanhDong,
                BangLienQuan = bang,
                BanGhiId = banGhiId,

                // Không dùng header X-Forwarded-For, vì người gửi tự viết được header.
                DiaChiIP = HttpContext.Current.Request.UserHostAddress
            });
        }

        /// <summary>
        /// Một trang nhật ký, mới nhất trước. Trang đánh số từ 1; nguoiDungId là null thì lấy mọi người.
        /// Khoảng ngày sai thì ném DuLieuKhongHopLeException.
        /// </summary>
        public static List<NhatKyTruyCap> TimKiem(int? nguoiDungId, DateTime tuNgay, DateTime denNgay,
            int trang, int kichThuocTrang, out int tongSoDong)
        {
            if (tuNgay > denNgay)
            {
                throw new DuLieuKhongHopLeException("Từ ngày phải trước hoặc bằng đến ngày.");
            }
            if (denNgay > DateTime.Today)
            {
                throw new DuLieuKhongHopLeException("Đến ngày không được sau hôm nay.");
            }
            return new NhatKyRepository().TimKiem(nguoiDungId, tuNgay, denNgay, trang, kichThuocTrang, out tongSoDong);
        }
    }
}
