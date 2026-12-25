using System;

namespace ClinicManagement.Models
{
    /// <summary>Lượt khám kèm thông tin bệnh nhân, khoa và bác sĩ lấy từ các bảng khác, dùng để hiển thị.</summary>
    public class LuotKhamChiTiet : LuotKham
    {
        public string MaBN { get; set; }
        public string HoTenBenhNhan { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoTheBHYT { get; set; }  // có thể null
        public string TenKhoa { get; set; }
        public string TenBacSi { get; set; }  // null khi chưa phân bác sĩ

        public string TenTrangThai
        {
            get
            {
                switch (TrangThai)
                {
                    case TrangThaiLuotKham.ChoKham:
                        return "Chờ khám";
                    case TrangThaiLuotKham.DangKham:
                        return "Đang khám";
                    case TrangThaiLuotKham.DaKham:
                        return "Đã khám";
                    default:
                        return "Đã hủy";
                }
            }
        }
    }
}
