using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Ghi thêm và đọc bảng NhatKyTruyCap. Cố ý không có hàm sửa hay xóa.</summary>
    public class NhatKyRepository
    {
        public void Ghi(NhatKyTruyCap nhatKy)
        {
            DbHelper.ExecuteNonQuery("dbo.usp_NhatKy_Ghi",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nhatKy.NguoiDungId },
                new SqlParameter("@HanhDong", SqlDbType.NVarChar, 50) { Value = nhatKy.HanhDong },
                new SqlParameter("@BangLienQuan", SqlDbType.VarChar, 50) { Value = nhatKy.BangLienQuan },
                new SqlParameter("@BanGhiId", SqlDbType.Int) { Value = (object)nhatKy.BanGhiId ?? DBNull.Value },
                new SqlParameter("@DiaChiIP", SqlDbType.VarChar, 45) { Value = (object)nhatKy.DiaChiIP ?? DBNull.Value });
        }

        /// <summary>Lấy một trang nhật ký, mới nhất trước. nguoiDungId là null thì lấy mọi người.</summary>
        public List<NhatKyTruyCap> TimKiem(int? nguoiDungId, DateTime tuNgay, DateTime denNgay,
            int trang, int kichThuocTrang, out int tongSoDong)
        {
            var thamSoTong = new SqlParameter("@TongSoDong", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_NhatKy_TimKiem",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = (object)nguoiDungId ?? DBNull.Value },
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay },
                new SqlParameter("@Trang", SqlDbType.Int) { Value = trang },
                new SqlParameter("@KichThuocTrang", SqlDbType.Int) { Value = kichThuocTrang },
                thamSoTong);
            tongSoDong = (int)thamSoTong.Value;

            var danhSach = new List<NhatKyTruyCap>();
            foreach (DataRow dong in bang.Rows)
            {
                danhSach.Add(new NhatKyTruyCap
                {
                    NhatKyId = (long)dong["NhatKyId"],
                    NguoiDungId = (int)dong["NguoiDungId"],
                    HanhDong = (string)dong["HanhDong"],
                    BangLienQuan = (string)dong["BangLienQuan"],
                    BanGhiId = dong["BanGhiId"] as int?,
                    ThoiGian = (DateTime)dong["ThoiGian"],
                    DiaChiIP = dong["DiaChiIP"] as string,
                    TenDangNhap = (string)dong["TenDangNhap"],
                    HoTenNguoiDung = (string)dong["HoTenNguoiDung"],
                    MaBN = dong["MaBN"] as string
                });
            }
            return danhSach;
        }
    }
}
