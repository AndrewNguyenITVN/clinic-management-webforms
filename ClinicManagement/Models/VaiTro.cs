namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng VaiTro.</summary>
    public class VaiTro
    {
        // Phải khớp với cột TenVaiTro trong database và thuộc tính roles trong Web.config.
        public const string Admin = "Admin";
        public const string TiepNhan = "TiepNhan";
        public const string BacSi = "BacSi";

        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; }

        /// <summary>Tên vai trò có dấu để hiện trên giao diện.</summary>
        public static string LayTenHienThi(string tenVaiTro)
        {
            switch (tenVaiTro)
            {
                case Admin:
                    return "Quản trị";
                case TiepNhan:
                    return "Tiếp nhận";
                case BacSi:
                    return "Bác sĩ";
                default:
                    return tenVaiTro;
            }
        }
    }
}
