using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Đọc và ghi bảng BenhNhan. Không kiểm tra nghiệp vụ, việc đó thuộc về Service.</summary>
    public class BenhNhanRepository
    {
        /// <summary>Lấy một trang bệnh nhân; tongSoDong là tổng số dòng khớp để tính số trang.</summary>
        public List<BenhNhan> TimKiem(string tuKhoa, int trang, int kichThuocTrang, out int tongSoDong)
        {
            var thamSoTong = new SqlParameter("@TongSoDong", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_BenhNhan_TimKiem",
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100) { Value = GiaTriSql(tuKhoa) },
                new SqlParameter("@Trang", SqlDbType.Int) { Value = trang },
                new SqlParameter("@KichThuocTrang", SqlDbType.Int) { Value = kichThuocTrang },
                thamSoTong);

            // Tham số OUTPUT chỉ có giá trị sau khi procedure chạy xong.
            tongSoDong = (int)thamSoTong.Value;

            return ChuyenThanhDanhSach(bang);
        }

        /// <summary>Trả về null nếu không có bệnh nhân này.</summary>
        public BenhNhan LayTheoId(int benhNhanId)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_BenhNhan_LayTheoId",
                new SqlParameter("@BenhNhanId", SqlDbType.Int) { Value = benhNhanId });

            return bang.Rows.Count == 0 ? null : ChuyenThanhBenhNhan(bang.Rows[0]);
        }

        /// <summary>
        /// Lấy tối đa 5 người đang dùng số điện thoại này, trừ người có mã boQuaId.
        /// Không có ai thì trả về danh sách rỗng.
        /// </summary>
        public List<BenhNhan> LayTheoSoDienThoai(string soDienThoai, int boQuaId)
        {
            DataTable bang = DbHelper.ExecuteDataTable("dbo.usp_BenhNhan_LayTheoSoDienThoai",
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 15) { Value = GiaTriSql(soDienThoai) },
                new SqlParameter("@BoQuaId", SqlDbType.Int) { Value = boQuaId });

            return ChuyenThanhDanhSach(bang);
        }

        /// <summary>Thêm bệnh nhân, rồi gán BenhNhanId và MaBN do database sinh ra vào đối tượng.</summary>
        public void Them(BenhNhan benhNhan)
        {
            var thamSoId = new SqlParameter("@BenhNhanId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var thamSoMa = new SqlParameter("@MaBN", SqlDbType.VarChar, 10)
            {
                Direction = ParameterDirection.Output
            };

            List<SqlParameter> thamSo = TaoThamSoThongTin(benhNhan);
            thamSo.Add(thamSoId);
            thamSo.Add(thamSoMa);
            DbHelper.ExecuteNonQuery("dbo.usp_BenhNhan_Them", thamSo.ToArray());

            benhNhan.BenhNhanId = (int)thamSoId.Value;
            benhNhan.MaBN = (string)thamSoMa.Value;
        }

        /// <summary>Trả về false nếu không tìm thấy bệnh nhân để sửa.</summary>
        public bool Sua(BenhNhan benhNhan)
        {
            List<SqlParameter> thamSo = TaoThamSoThongTin(benhNhan);
            thamSo.Add(new SqlParameter("@BenhNhanId", SqlDbType.Int) { Value = benhNhan.BenhNhanId });

            return DbHelper.ExecuteNonQuery("dbo.usp_BenhNhan_Sua", thamSo.ToArray()) > 0;
        }

        // Các tham số dùng chung cho thêm và sửa.
        // Lưu ý: chuỗi dài hơn độ dài khai báo sẽ bị cắt mà không báo lỗi,
        // nên Service phải kiểm tra độ dài trước khi gọi.
        private static List<SqlParameter> TaoThamSoThongTin(BenhNhan benhNhan)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = GiaTriSql(benhNhan.HoTen) },
                new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = benhNhan.NgaySinh },
                new SqlParameter("@GioiTinh", SqlDbType.NVarChar, 5) { Value = GiaTriSql(benhNhan.GioiTinh) },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 15) { Value = GiaTriSql(benhNhan.SoDienThoai) },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200) { Value = GiaTriSql(benhNhan.DiaChi) },
                new SqlParameter("@SoTheBHYT", SqlDbType.VarChar, 15) { Value = GiaTriSql(benhNhan.SoTheBHYT) }
            };
        }

        private static List<BenhNhan> ChuyenThanhDanhSach(DataTable bang)
        {
            var danhSach = new List<BenhNhan>();
            foreach (DataRow dong in bang.Rows)
            {
                danhSach.Add(ChuyenThanhBenhNhan(dong));
            }
            return danhSach;
        }

        private static BenhNhan ChuyenThanhBenhNhan(DataRow dong)
        {
            return new BenhNhan
            {
                BenhNhanId = (int)dong["BenhNhanId"],
                MaBN = (string)dong["MaBN"],
                HoTen = (string)dong["HoTen"],
                NgaySinh = (DateTime)dong["NgaySinh"],
                GioiTinh = (string)dong["GioiTinh"],
                SoDienThoai = (string)dong["SoDienThoai"],
                // "as string" cho ra null khi ô là DBNull; ép kiểu (string) sẽ báo lỗi.
                DiaChi = dong["DiaChi"] as string,
                SoTheBHYT = dong["SoTheBHYT"] as string,
                NgayTao = (DateTime)dong["NgayTao"]
            };
        }

        // ADO.NET cần DBNull.Value để ghi NULL; gán null thì SQL Server báo thiếu tham số.
        private static object GiaTriSql(string giaTri)
        {
            return (object)giaTri ?? DBNull.Value;
        }
    }
}
