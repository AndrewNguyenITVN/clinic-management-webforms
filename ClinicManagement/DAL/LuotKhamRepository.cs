using System;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc và ghi bảng LuotKham.</summary>
    public class LuotKhamRepository
    {
        /// <summary>Thêm lượt khám. Số thứ tự do procedure cấp trong transaction.</summary>
        public KetQuaDangKy DangKy(int benhNhanId, int khoaId, int? bacSiId, string lyDoKham)
        {
            var thamSoKetQua = new SqlParameter("@KetQua", SqlDbType.TinyInt)
            {
                Direction = ParameterDirection.Output
            };
            var thamSoSoThuTu = new SqlParameter("@SoThuTu", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DbHelper.ExecuteNonQuery("dbo.usp_LuotKham_DangKy",
                new SqlParameter("@BenhNhanId", SqlDbType.Int) { Value = benhNhanId },
                new SqlParameter("@KhoaId", SqlDbType.Int) { Value = khoaId },
                new SqlParameter("@BacSiId", SqlDbType.Int) { Value = (object)bacSiId ?? DBNull.Value },
                new SqlParameter("@LyDoKham", SqlDbType.NVarChar, 500) { Value = lyDoKham },
                thamSoKetQua,
                thamSoSoThuTu);

            return new KetQuaDangKy
            {
                TrangThai = (TrangThaiDangKy)(byte)thamSoKetQua.Value,
                SoThuTu = thamSoSoThuTu.Value as int?
            };
        }
    }
}
