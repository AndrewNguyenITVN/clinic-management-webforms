using System;

namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng LuotKham.</summary>
    public class LuotKham
    {
        public int LuotKhamId { get; set; }
        public int BenhNhanId { get; set; }
        public int KhoaId { get; set; }
        public int? BacSiId { get; set; }  // null khi chưa phân bác sĩ
        public DateTime NgayKham { get; set; }
        public string LyDoKham { get; set; }
        public string ChanDoan { get; set; }  // null khi chưa khám xong
        public string MaICD { get; set; }  // null khi chưa khám xong
        public TrangThaiLuotKham TrangThai { get; set; }
        public int SoThuTu { get; set; }
    }
}
