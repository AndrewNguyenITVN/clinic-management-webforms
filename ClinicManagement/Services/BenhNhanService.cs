using System;
using System.Collections.Generic;
using ClinicManagement.DAL;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Nghiệp vụ về bệnh nhân.</summary>
    public class BenhNhanService
    {
        private const int DoDaiTuKhoaToiDa = 100;
        private const int KichThuocTrangToiDa = 100;

        private readonly BenhNhanRepository _repository = new BenhNhanRepository();

        /// <summary>
        /// Tìm theo họ tên, mã BN hoặc số điện thoại. Từ khóa rỗng thì lấy tất cả.
        /// Trang đánh số từ 1; tongSoDong là tổng số kết quả của mọi trang.
        /// </summary>
        public List<BenhNhan> TimKiem(string tuKhoa, int trang, int kichThuocTrang, out int tongSoDong)
        {
            tuKhoa = (tuKhoa ?? string.Empty).Trim();
            if (tuKhoa.Length > DoDaiTuKhoaToiDa)
            {
                throw new ArgumentException("Từ khóa quá dài.", nameof(tuKhoa));
            }
            if (trang < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(trang), "Số trang phải từ 1 trở lên.");
            }
            if (kichThuocTrang < 1 || kichThuocTrang > KichThuocTrangToiDa)
            {
                throw new ArgumentOutOfRangeException(nameof(kichThuocTrang), "Kích thước trang không hợp lệ.");
            }

            return _repository.TimKiem(tuKhoa, trang, kichThuocTrang, out tongSoDong);
        }
    }
}
