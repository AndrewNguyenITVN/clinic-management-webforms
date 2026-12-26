namespace ClinicManagement.Models
{
    /// <summary>
    /// Một dòng gợi ý khi gõ tìm bệnh nhân. Tách khỏi BenhNhan để địa chỉ, số thẻ BHYT
    /// và số điện thoại đầy đủ không bị gửi xuống trình duyệt.
    /// </summary>
    public class GoiYBenhNhan
    {
        public int BenhNhanId { get; set; }
        public string MaBN { get; set; }
        public string HoTen { get; set; }
        public string NgaySinh { get; set; }        // dạng dd/MM/yyyy, vì DateTime đổi sang JSON rất khó đọc
        public string SoDienThoai { get; set; }     // đã che
    }
}
