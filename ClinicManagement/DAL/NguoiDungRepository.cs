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
        private const int LoiTrungKhoaUnique = 2627;    // mã lỗi của SQL Server khi vi phạm ràng buộc UNIQUE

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
                KhoaDenLuc = dong["KhoaDenLuc"] as DateTime?,
                MaPhien = (string)dong["MaPhien"]
            };
        }

        /// <summary>Thông tin hiện tại để kiểm tra cookie đăng nhập; null nếu không có người này.</summary>
        public NguoiDung LayPhien(int nguoiDungId)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_NguoiDung_LayPhien",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nguoiDungId });
            if (bang.Rows.Count == 0)
            {
                return null;
            }

            DataRow dong = bang.Rows[0];
            return new NguoiDung
            {
                NguoiDungId = (int)dong["NguoiDungId"],
                TenDangNhap = (string)dong["TenDangNhap"],
                HoTen = (string)dong["HoTen"],
                TenVaiTro = (string)dong["TenVaiTro"],
                KhoaId = dong["KhoaId"] as int?,
                DangHoatDong = (bool)dong["DangHoatDong"],
                MaPhien = (string)dong["MaPhien"]
            };
        }

        /// <summary>Danh sách cho trang quản trị, không có hash và salt.</summary>
        public List<NguoiDung> LayTatCa()
        {
            var danhSach = new List<NguoiDung>();
            foreach (DataRow dong in DbHelper.ExecuteDataTable("dbo.usp_NguoiDung_LayTatCa").Rows)
            {
                danhSach.Add(new NguoiDung
                {
                    NguoiDungId = (int)dong["NguoiDungId"],
                    TenDangNhap = (string)dong["TenDangNhap"],
                    HoTen = (string)dong["HoTen"],
                    TenVaiTro = (string)dong["TenVaiTro"],
                    TenKhoa = dong["TenKhoa"] as string,
                    DangHoatDong = (bool)dong["DangHoatDong"],
                    KhoaDenLuc = dong["KhoaDenLuc"] as DateTime?
                });
            }
            return danhSach;
        }

        /// <summary>Khóa hoặc mở khóa. Trả về false nếu không có người này.</summary>
        public bool DatTrangThai(int nguoiDungId, bool dangHoatDong)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_DatTrangThai",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nguoiDungId },
                new SqlParameter("@DangHoatDong", SqlDbType.Bit) { Value = dangHoatDong }) > 0;
        }

        /// <summary>Trả về false nếu không có người này.</summary>
        public bool DatMatKhau(int nguoiDungId, byte[] hash, byte[] salt)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_DatMatKhau",
                new SqlParameter("@NguoiDungId", SqlDbType.Int) { Value = nguoiDungId },
                new SqlParameter("@MatKhauHash", SqlDbType.VarBinary, 32) { Value = hash },
                new SqlParameter("@MatKhauSalt", SqlDbType.VarBinary, 16) { Value = salt }) > 0;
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

        /// <summary>
        /// Thêm người dùng; vai trò lấy theo TenVaiTro. Gán NguoiDungId mới vào đối tượng.
        /// Trả về false nếu tên đăng nhập đã có.
        /// </summary>
        public bool Them(NguoiDung nguoiDung)
        {
            var thamSoId = new SqlParameter("@NguoiDungId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            try
            {
                DbHelper.ExecuteNonQuery("dbo.usp_NguoiDung_Them",
                    new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = nguoiDung.TenDangNhap },
                    new SqlParameter("@MatKhauHash", SqlDbType.VarBinary, 32) { Value = nguoiDung.MatKhauHash },
                    new SqlParameter("@MatKhauSalt", SqlDbType.VarBinary, 16) { Value = nguoiDung.MatKhauSalt },
                    new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = nguoiDung.HoTen },
                    new SqlParameter("@TenVaiTro", SqlDbType.VarChar, 20) { Value = nguoiDung.TenVaiTro },
                    new SqlParameter("@KhoaId", SqlDbType.Int) { Value = (object)nguoiDung.KhoaId ?? DBNull.Value },
                    thamSoId);
            }
            catch (SqlException loi) when (loi.Number == LoiTrungKhoaUnique)
            {
                // Để UQ_NguoiDung_TenDangNhap chặn thay vì kiểm tra trước: hai người thêm cùng lúc vẫn không trùng.
                return false;
            }

            nguoiDung.NguoiDungId = (int)thamSoId.Value;
            return true;
        }

        /// <summary>Chỉ dùng cho dữ liệu mẫu: chia lượt khám chưa có bác sĩ cho bác sĩ cùng khoa.</summary>
        public void GanBacSiChoLuotKhamMau()
        {
            DbHelper.ExecuteNonQuery("dbo.usp_DuLieuMau_GanBacSi");
        }
    }
}
