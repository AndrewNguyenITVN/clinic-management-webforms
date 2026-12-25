using System;

namespace ClinicManagement.Models
{
    /// <summary>Các giá trị của cột HanhDong. Dùng hằng số để không gõ sai chữ ở mỗi trang.</summary>
    public static class NhatKyHanhDong
    {
        public const string Xem = "Xem";
        public const string Them = "Thêm";
        public const string Sua = "Sửa";
        public const string In = "In";
        public const string XuatExcel = "Xuất Excel";
    }

    /// <summary>Các giá trị của cột BangLienQuan, trùng với tên bảng.</summary>
    public static class NhatKyBang
    {
        public const string BenhNhan = "BenhNhan";
        public const string LuotKham = "LuotKham";
        public const string DonThuoc = "DonThuoc";
    }

    /// <summary>Một dòng của bảng NhatKyTruyCap.</summary>
    public class NhatKyTruyCap
    {
        public long NhatKyId { get; set; }  // cột BIGINT
        public int NguoiDungId { get; set; }
        public string HanhDong { get; set; }
        public string BangLienQuan { get; set; }
        public int? BanGhiId { get; set; }
        public DateTime ThoiGian { get; set; }
        public string DiaChiIP { get; set; }  // có thể null

        // Ba thuộc tính dưới lấy từ bảng khác, chỉ để hiển thị.
        public string TenDangNhap { get; set; }
        public string HoTenNguoiDung { get; set; }
        public string MaBN { get; set; }  // null khi xuất Excel, hoặc bản ghi không còn

        /// <summary>Mô tả bản ghi bằng mã, không có tên bệnh nhân.</summary>
        public string TenDoiTuong
        {
            get
            {
                string maBN = MaBN == null ? string.Empty : " (" + MaBN + ")";
                switch (BangLienQuan)
                {
                    case NhatKyBang.BenhNhan:
                        return "Bệnh nhân " + (MaBN ?? "#" + BanGhiId);
                    case NhatKyBang.DonThuoc:
                        return "Đơn thuốc #" + BanGhiId + maBN;
                    case NhatKyBang.LuotKham:
                        return BanGhiId == null ? "Danh sách lượt khám" : "Lượt khám #" + BanGhiId + maBN;
                    default:
                        return BangLienQuan + " #" + BanGhiId;
                }
            }
        }
    }
}
