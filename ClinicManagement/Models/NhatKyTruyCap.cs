using System;

namespace ClinicManagement.Models
{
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
    }
}
