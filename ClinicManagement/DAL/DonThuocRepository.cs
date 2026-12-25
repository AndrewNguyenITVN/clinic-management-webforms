using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc và ghi bảng DonThuoc, ChiTietDonThuoc.</summary>
    public class DonThuocRepository
    {
        /// <summary>Tạo đơn rỗng và trả về mã đơn; null nếu bác sĩ không được kê đơn cho lượt khám này.</summary>
        public int? Them(SqlTransaction giaoDich, int luotKhamId, int bacSiId, string loiDan)
        {
            var thamSoId = new SqlParameter("@DonThuocId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DbHelper.ExecuteNonQuery(giaoDich, "dbo.usp_DonThuoc_Them",
                new SqlParameter("@LuotKhamId", SqlDbType.Int) { Value = luotKhamId },
                new SqlParameter("@BacSiId", SqlDbType.Int) { Value = bacSiId },
                new SqlParameter("@LoiDan", SqlDbType.NVarChar, 500) { Value = (object)loiDan ?? DBNull.Value },
                thamSoId);

            return thamSoId.Value as int?;
        }

        public void ThemDong(SqlTransaction giaoDich, int donThuocId, ChiTietDonThuoc dong)
        {
            DbHelper.ExecuteNonQuery(giaoDich, "dbo.usp_ChiTietDonThuoc_Them",
                new SqlParameter("@DonThuocId", SqlDbType.Int) { Value = donThuocId },
                new SqlParameter("@ThuocId", SqlDbType.Int) { Value = dong.ThuocId },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = dong.SoLuong },
                new SqlParameter("@DonGia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dong.DonGia },
                new SqlParameter("@CachDung", SqlDbType.NVarChar, 200) { Value = dong.CachDung });
        }

        /// <summary>Đơn của lượt khám kèm các dòng thuốc. null nếu chưa có đơn hoặc không thuộc khoaId.</summary>
        public DonThuoc LayTheoLuotKham(int luotKhamId, int? khoaId)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_DonThuoc_LayTheoLuotKham",
                new SqlParameter("@LuotKhamId", SqlDbType.Int) { Value = luotKhamId },
                new SqlParameter("@KhoaId", SqlDbType.Int) { Value = (object)khoaId ?? DBNull.Value });
            if (bang.Rows.Count == 0)
            {
                return null;
            }

            // Thông tin của đơn lặp lại ở mọi dòng, nên lấy từ dòng đầu tiên.
            DataRow dau = bang.Rows[0];
            var donThuoc = new DonThuoc
            {
                DonThuocId = (int)dau["DonThuocId"],
                LuotKhamId = (int)dau["LuotKhamId"],
                NgayKe = (DateTime)dau["NgayKe"],
                LoiDan = dau["LoiDan"] as string,
                CacDong = new List<DongDonThuoc>()
            };
            foreach (DataRow dong in bang.Rows)
            {
                donThuoc.CacDong.Add(new DongDonThuoc
                {
                    ChiTietDonThuocId = (int)dong["ChiTietDonThuocId"],
                    DonThuocId = donThuoc.DonThuocId,
                    ThuocId = (int)dong["ThuocId"],
                    TenThuoc = (string)dong["TenThuoc"],
                    DonViTinh = (string)dong["DonViTinh"],
                    SoLuong = (int)dong["SoLuong"],
                    DonGia = (decimal)dong["DonGia"],
                    CachDung = (string)dong["CachDung"]
                });
            }
            return donThuoc;
        }
    }
}
