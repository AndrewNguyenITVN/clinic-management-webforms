using System;
using System.Globalization;
using ClinicManagement.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClinicManagement.Tests
{
    [TestClass]
    public class DinhDangTests
    {
        // DataRow chỉ nhận hằng số, không nhận DateTime, nên ngày viết dạng chuỗi yyyy-MM-dd.
        [DataTestMethod]
        [DataRow("1990-03-05", "2026-03-04", 35, DisplayName = "Trước sinh nhật một ngày")]
        [DataRow("1990-03-05", "2026-03-05", 36, DisplayName = "Đúng ngày sinh nhật")]
        [DataRow("1990-03-05", "2026-03-06", 36, DisplayName = "Sau sinh nhật một ngày")]
        [DataRow("1990-10-01", "2026-03-31", 35, DisplayName = "Chưa tới tháng sinh, dù ngày lớn hơn")]
        [DataRow("2026-12-26", "2026-12-26", 0, DisplayName = "Trẻ sinh trong ngày")]
        [DataRow("2025-12-31", "2026-01-01", 0, DisplayName = "Sang năm mới nhưng mới một ngày tuổi")]
        [DataRow("1900-01-01", "2026-12-26", 126, DisplayName = "Ngày sinh sớm nhất được nhập")]
        public void TinhTuoi_NgayThuong(string ngaySinh, string tinhDenNgay, int tuoiDung)
        {
            Assert.AreEqual(tuoiDung, DinhDang.TinhTuoi(Ngay(ngaySinh), Ngay(tinhDenNgay)));
        }

        // Năm không nhuận không có ngày 29/02. Dự án này tính sinh nhật là 28/02.
        [DataTestMethod]
        [DataRow("2024-02-28", 19, DisplayName = "Năm nhuận, 28/02: chưa tới sinh nhật")]
        [DataRow("2024-02-29", 20, DisplayName = "Năm nhuận, 29/02: đúng sinh nhật")]
        [DataRow("2025-02-27", 20, DisplayName = "Năm thường, 27/02: chưa tới sinh nhật")]
        [DataRow("2025-02-28", 21, DisplayName = "Năm thường, 28/02: tính là sinh nhật")]
        [DataRow("2025-03-01", 21, DisplayName = "Năm thường, 01/03")]
        public void TinhTuoi_SinhNgay29Thang2(string tinhDenNgay, int tuoiDung)
        {
            Assert.AreEqual(tuoiDung, DinhDang.TinhTuoi(new DateTime(2004, 2, 29), Ngay(tinhDenNgay)));
        }

        [TestMethod]
        public void TinhTuoi_NgayKhamCoGio_KhongAnhHuongKetQua()
        {
            // Trang in đơn tính tuổi tại NgayKham, là ngày có kèm giờ.
            var ngaySinh = new DateTime(1990, 3, 5);

            Assert.AreEqual(35, DinhDang.TinhTuoi(ngaySinh, new DateTime(2026, 3, 4, 23, 59, 59)));
            Assert.AreEqual(36, DinhDang.TinhTuoi(ngaySinh, new DateTime(2026, 3, 5, 0, 0, 1)));
            Assert.AreEqual(36, DinhDang.TinhTuoi(ngaySinh.AddHours(20), new DateTime(2026, 3, 5, 8, 0, 0)));
        }

        [DataTestMethod]
        [DataRow("0900000123", "0900***123")]
        [DataRow("12345678", "1234***678", DisplayName = "8 ký tự: ngắn nhất còn hiện đầu và cuối")]
        [DataRow("1234567", "***", DisplayName = "7 ký tự: che hết, vì đầu và cuối ghép lại là cả số")]
        [DataRow("", "***")]
        [DataRow(null, "***")]
        public void CheSoDienThoai_ChiHienDauVaCuoi(string soDienThoai, string ketQuaDung)
        {
            Assert.AreEqual(ketQuaDung, DinhDang.CheSoDienThoai(soDienThoai));
        }

        private static DateTime Ngay(string giaTri)
        {
            return DateTime.ParseExact(giaTri, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
