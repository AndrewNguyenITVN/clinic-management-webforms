using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Các truy vấn số liệu tổng hợp.</summary>
    public class ThongKeRepository
    {
        public SoLieuTrangChu LaySoLieuTrangChu()
        {
            // Procedure luôn trả về đúng một dòng, kể cả khi chưa có dữ liệu.
            DataRow dong = DbHelper.ExecuteDataTable("dbo.usp_TrangChu_LaySoLieu").Rows[0];

            return new SoLieuTrangChu
            {
                LuotKhamHomNay = (int)dong["LuotKhamHomNay"],
                DangCho = (int)dong["DangCho"],
                BenhNhanMoiTrongThang = (int)dong["BenhNhanMoiTrongThang"]
            };
        }

        /// <summary>Mỗi ngày trong khoảng một phần tử, kể cả ngày không có lượt khám.</summary>
        public List<SoLuotKham> LayLuotKhamTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            var danhSach = new List<SoLuotKham>();
            foreach (DataRow dong in LayBang("dbo.usp_BaoCao_LuotKhamTheoNgay", tuNgay, denNgay).Rows)
            {
                danhSach.Add(new SoLuotKham
                {
                    Nhan = ((DateTime)dong["Ngay"]).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    SoLuot = (int)dong["SoLuot"]
                });
            }
            return danhSach;
        }

        /// <summary>Mỗi khoa một phần tử, kể cả khoa không có lượt khám.</summary>
        public List<SoLuotKham> LayLuotKhamTheoKhoa(DateTime tuNgay, DateTime denNgay)
        {
            var danhSach = new List<SoLuotKham>();
            foreach (DataRow dong in LayBang("dbo.usp_BaoCao_LuotKhamTheoKhoa", tuNgay, denNgay).Rows)
            {
                danhSach.Add(new SoLuotKham
                {
                    Nhan = (string)dong["TenKhoa"],
                    SoLuot = (int)dong["SoLuot"]
                });
            }
            return danhSach;
        }

        /// <summary>Tối đa 10 thuốc có mặt trong nhiều đơn nhất.</summary>
        public List<ThuocDuocKe> LayTopThuoc(DateTime tuNgay, DateTime denNgay)
        {
            var danhSach = new List<ThuocDuocKe>();
            foreach (DataRow dong in LayBang("dbo.usp_BaoCao_TopThuoc", tuNgay, denNgay).Rows)
            {
                danhSach.Add(new ThuocDuocKe
                {
                    TenThuoc = (string)dong["TenThuoc"],
                    DonViTinh = (string)dong["DonViTinh"],
                    SoDon = (int)dong["SoDon"],
                    TongSoLuong = (int)dong["TongSoLuong"]
                });
            }
            return danhSach;
        }

        // Ba procedure báo cáo có cùng hai tham số.
        private static DataTable LayBang(string tenProcedure, DateTime tuNgay, DateTime denNgay)
        {
            return DbHelper.ExecuteDataTable(tenProcedure,
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay });
        }
    }
}
