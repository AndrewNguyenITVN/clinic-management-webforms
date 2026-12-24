namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng Thuoc.</summary>
    public class Thuoc
    {
        public int ThuocId { get; set; }
        public string TenThuoc { get; set; }
        public string HoatChat { get; set; }
        public string DonViTinh { get; set; }
        public decimal DonGia { get; set; }  // decimal để tính tiền chính xác, không dùng double
        public int TonKho { get; set; }
    }
}
