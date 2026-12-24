using System;

namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng BenhNhan.</summary>
    public class BenhNhan
    {
        public int BenhNhanId { get; set; }
        public string MaBN { get; set; }  // database tự sinh, dạng BN000123
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }  // Nam, Nữ hoặc Khác
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }  // có thể null
        public string SoTheBHYT { get; set; }  // có thể null
        public DateTime NgayTao { get; set; }
    }
}
