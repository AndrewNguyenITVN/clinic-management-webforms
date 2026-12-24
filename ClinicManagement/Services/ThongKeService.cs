using ClinicManagement.DAL;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Số liệu cho trang chủ và báo cáo.</summary>
    public class ThongKeService
    {
        private readonly ThongKeRepository _repository = new ThongKeRepository();

        public SoLieuTrangChu LaySoLieuTrangChu()
        {
            return _repository.LaySoLieuTrangChu();
        }
    }
}
