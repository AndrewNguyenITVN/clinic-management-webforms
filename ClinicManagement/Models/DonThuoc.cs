using System;

namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng DonThuoc.</summary>
    public class DonThuoc
    {
        public int DonThuocId { get; set; }
        public int LuotKhamId { get; set; }
        public DateTime NgayKe { get; set; }
        public string LoiDan { get; set; }  // có thể null
    }
}
