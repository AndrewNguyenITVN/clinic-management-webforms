using System;

namespace ClinicManagement.Models
{
    /// <summary>Một dòng thuốc trong đơn (bảng ChiTietDonThuoc).</summary>
    [Serializable]  // để cất được vào ViewState
    public class ChiTietDonThuoc
    {
        public int ChiTietDonThuocId { get; set; }
        public int DonThuocId { get; set; }
        public int ThuocId { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }  // giá lúc kê đơn, có thể khác giá hiện tại của thuốc
        public string CachDung { get; set; }
    }
}
