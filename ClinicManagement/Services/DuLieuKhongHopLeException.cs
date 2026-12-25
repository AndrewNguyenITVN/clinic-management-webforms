using System;

namespace ClinicManagement.Services
{
    /// <summary>
    /// Dữ liệu người dùng nhập không đúng quy tắc nghiệp vụ.
    /// Message viết bằng tiếng Việt và hiện được cho người dùng.
    /// </summary>
    public class DuLieuKhongHopLeException : Exception
    {
        public DuLieuKhongHopLeException(string message) : base(message)
        {
        }
    }
}
