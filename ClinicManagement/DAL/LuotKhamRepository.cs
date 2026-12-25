using System;
using System.Collections.Generic;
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

        /// <summary>Lượt chờ khám và đang khám hôm nay. khoaId là null thì lấy mọi khoa.</summary>
        public List<LuotKhamChiTiet> LayDanhSachCho(int? khoaId)
        {
            return ChuyenThanhDanhSach(DbHelper.ExecuteDataTable("dbo.usp_LuotKham_LayDanhSachCho",
                TaoThamSoKhoa(khoaId)));
        }

        /// <summary>Trả về null nếu không có lượt khám này, hoặc lượt khám không thuộc khoaId.</summary>
        public LuotKhamChiTiet LayTheoId(int luotKhamId, int? khoaId)
        {
            List<LuotKhamChiTiet> danhSach = ChuyenThanhDanhSach(DbHelper.ExecuteDataTable("dbo.usp_LuotKham_LayTheoId",
                new SqlParameter("@LuotKhamId", SqlDbType.Int) { Value = luotKhamId },
                TaoThamSoKhoa(khoaId)));

            return danhSach.Count == 0 ? null : danhSach[0];
        }

        /// <summary>Lượt khám của mọi khoa, tính cả hai ngày đầu và cuối, trừ lượt đã hủy.</summary>
        public List<LuotKhamChiTiet> LayTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            return ChuyenThanhDanhSach(DbHelper.ExecuteDataTable("dbo.usp_BaoCao_DanhSachLuotKham",
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay }));
        }

        /// <summary>5 lần khám xong gần nhất của bệnh nhân, trừ lượt boQuaId.</summary>
        public List<LuotKhamChiTiet> LayLichSu(int benhNhanId, int boQuaId, int? khoaId)
        {
            return ChuyenThanhDanhSach(DbHelper.ExecuteDataTable("dbo.usp_LuotKham_LayLichSu",
                new SqlParameter("@BenhNhanId", SqlDbType.Int) { Value = benhNhanId },
                new SqlParameter("@BoQuaId", SqlDbType.Int) { Value = boQuaId },
                TaoThamSoKhoa(khoaId)));
        }

        /// <summary>Trả về false nếu lượt khám không còn chờ, hoặc không thuộc khoa của bác sĩ.</summary>
        public bool GoiKham(int luotKhamId, int bacSiId)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_LuotKham_GoiKham",
                new SqlParameter("@LuotKhamId", SqlDbType.Int) { Value = luotKhamId },
                new SqlParameter("@BacSiId", SqlDbType.Int) { Value = bacSiId }) > 0;
        }

        /// <summary>Trả về false nếu lượt khám không ở trạng thái đang khám, hoặc do bác sĩ khác phụ trách.</summary>
        public bool LuuKham(int luotKhamId, int bacSiId, string chanDoan, string maICD, bool hoanThanh)
        {
            return DbHelper.ExecuteNonQuery("dbo.usp_LuotKham_LuuKham",
                new SqlParameter("@LuotKhamId", SqlDbType.Int) { Value = luotKhamId },
                new SqlParameter("@BacSiId", SqlDbType.Int) { Value = bacSiId },
                new SqlParameter("@ChanDoan", SqlDbType.NVarChar, 500) { Value = chanDoan },
                new SqlParameter("@MaICD", SqlDbType.VarChar, 10) { Value = maICD },
                new SqlParameter("@HoanThanh", SqlDbType.Bit) { Value = hoanThanh }) > 0;
        }

        private static SqlParameter TaoThamSoKhoa(int? khoaId)
        {
            return new SqlParameter("@KhoaId", SqlDbType.Int) { Value = (object)khoaId ?? DBNull.Value };
        }

        private static List<LuotKhamChiTiet> ChuyenThanhDanhSach(DataTable bang)
        {
            var danhSach = new List<LuotKhamChiTiet>();
            foreach (DataRow dong in bang.Rows)
            {
                danhSach.Add(new LuotKhamChiTiet
                {
                    LuotKhamId = (int)dong["LuotKhamId"],
                    BenhNhanId = (int)dong["BenhNhanId"],
                    KhoaId = (int)dong["KhoaId"],
                    BacSiId = dong["BacSiId"] as int?,
                    NgayKham = (DateTime)dong["NgayKham"],
                    LyDoKham = (string)dong["LyDoKham"],
                    ChanDoan = dong["ChanDoan"] as string,
                    MaICD = dong["MaICD"] as string,
                    TrangThai = (TrangThaiLuotKham)(byte)dong["TrangThai"],
                    SoThuTu = (int)dong["SoThuTu"],
                    MaBN = (string)dong["MaBN"],
                    HoTenBenhNhan = (string)dong["HoTenBenhNhan"],
                    NgaySinh = (DateTime)dong["NgaySinh"],
                    GioiTinh = (string)dong["GioiTinh"],
                    SoTheBHYT = dong["SoTheBHYT"] as string,
                    TenKhoa = (string)dong["TenKhoa"],
                    TenBacSi = dong["TenBacSi"] as string
                });
            }
            return danhSach;
        }
    }
}
