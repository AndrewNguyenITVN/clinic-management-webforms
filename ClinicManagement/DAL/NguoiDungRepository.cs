using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc và ghi bảng NguoiDung.</summary>
    public class NguoiDungRepository
    {
        /// <summary>Trả về null nếu không có tên đăng nhập này.</summary>
        public NguoiDung LayTheoTenDangNhap(string tenDangNhap)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_NguoiDung_LayTheoTenDangNhap",
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap });
            if (bang.Rows.Count == 0)
            {
                return null;
            }

            DataRow dong = bang.Rows[0];
            return new NguoiDung
            {
                NguoiDungId = (int)dong["NguoiDungId"],
                TenDangNhap = (string)dong["TenDangNhap"],
                MatKhauHash = (byte[])dong["MatKhauHash"],
                MatKhauSalt = (byte[])dong["MatKhauSalt"],
                HoTen = (string)dong["HoTen"],
                VaiTroId = (int)dong["VaiTroId"],
                TenVaiTro = (string)dong["TenVaiTro"],
                KhoaId = dong["KhoaId"] as int?,
                DangHoatDong = (bool)dong["DangHoatDong"],
                SoLanSai = (int)dong["SoLanSai"],
                KhoaDenLuc = dong["KhoaDenLuc"] as DateTime?
            };
        }

        /// <summary>Bác sĩ đang hoạt động của một khoa. Chỉ có NguoiDungId và HoTen.</summary>
        public List<NguoiDung> LayBacSiTheoKhoa(int khoaId)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_NguoiDung_LayBacSiTheoKhoa",
                new SqlParameter("@KhoaId", SqlDbType.Int) { Value = khoaId });

            var danhSach = new List<NguoiDung>();
            foreach (DataRow dong in bang.Rows)
            {
                danhSach.Add(new NguoiDung
                {
                    NguoiDungId = (int)dong["NguoiDungId"],
                    HoTen = (string)dong["HoTen"]
                });
            }
            return danhSach;
        }

        /// <summary>Trả về giờ hết khóa nếu tài khoản bị khóa, null nếu chưa bị khóa.</summary>
        public DateTime? GhiDangNhapSai(int nguoiDungId, int soLanToiDa, int soPhutKhoa)
        {
            var thamSoKhoa = new SqlParameter("@KhoaDenLuc", SqlDbType.DateTime2)
            {
                Direction = ParameterDirection.Output
            };

            DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_GhiDangNhapSai",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nguoiDungId },
                new SqlParameter("@SoLanToiDa", SqlDbType.Int) { Value = soLanToiDa },
                new SqlParameter("@SoPhutKhoa", SqlDbType.Int) { Value = soPhutKhoa },
                thamSoKhoa);

            return thamSoKhoa.Value as DateTime?;
        }

        /// <summary>Trả về false nếu tài khoản đang bị khóa.</summary>
        public bool GhiDangNhapDung(int nguoiDungId)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_GhiDangNhapDung",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nguoiDungId }) > 0;
        }

        public int Dem()
        {
            return (int)DbHelper.ExecuteScalar("dbo.usp_NguoiDung_Dem");
        }

        /// <summary>Thêm người dùng; vai trò lấy theo TenVaiTro. Gán NguoiDungId mới vào đối tượng.</summary>
        public void Them(NguoiDung nguoiDung)
        {
            var thamSoId = new SqlParameter("@NguoiDungId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_Them",
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = nguoiDung.TenDangNhap },
                new SqlParameter("@MatKhauHash", SqlDbType.VarBinary, 32) { Value = nguoiDung.MatKhauHash },
                new SqlParameter("@MatKhauSalt", SqlDbType.VarBinary, 16) { Value = nguoiDung.MatKhauSalt },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = nguoiDung.HoTen },
                new SqlParameter("@TenVaiTro", SqlDbType.VarChar, 20) { Value = nguoiDung.TenVaiTro },
                new SqlParameter("@KhoaId", SqlDbType.Int) { Value = (object)nguoiDung.KhoaId ?? DBNull.Value },
                thamSoId);

            nguoiDung.NguoiDungId = (int)thamSoId.Value;
        }

        /// <summary>Chỉ dùng cho dữ liệu mẫu: chia lượt khám chưa có bác sĩ cho bác sĩ cùng khoa.</summary>
        public void GanBacSiChoLuotKhamMau()
        {
            DbHelper.ExecuteNonQuery("dbo.usp_DuLieuMau_GanBacSi");
        }
    }
}
