using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClinicManagement.Tests
{
    [TestClass]
    public class DonThuocServiceTests
    {
        [TestMethod]
        public void TinhTongTien_DonRong_BangKhong()
        {
            Assert.AreEqual(0m, DonThuocService.TinhTongTien(new List<DongDonThuoc>()));
        }

        [TestMethod]
        public void TinhTongTien_MotDong_BangSoLuongNhanDonGia()
        {
            Assert.AreEqual(15000m, DonThuocService.TinhTongTien(new[] { Dong(10, 1500m) }));
        }

        [TestMethod]
        public void TinhTongTien_NhieuDong_CongTatCa()
        {
            var cacDong = new[] { Dong(10, 1500m), Dong(1, 85000m), Dong(21, 3200m) };

            Assert.AreEqual(167200m, DonThuocService.TinhTongTien(cacDong));
        }

        [TestMethod]
        public void TinhTongTien_GiaCoPhanLe_KhongSaiSo()
        {
            // Với kiểu double, 0.1 * 3 ra 0.30000000000000004. Tiền phải dùng decimal.
            Assert.AreEqual(0.3m, DonThuocService.TinhTongTien(new[] { Dong(3, 0.1m) }));
            Assert.AreEqual(3000.75m, DonThuocService.TinhTongTien(new[] { Dong(1, 1000.25m), Dong(2, 1000.25m) }));
        }

        [TestMethod]
        public void TinhTongTien_SoLuongVaGiaLonNhat_KhongTran()
        {
            // 999.999.999.000 lớn hơn nhiều so với giá trị lớn nhất của int (khoảng 2,1 tỷ).
            Assert.AreEqual(999999999000m,
                DonThuocService.TinhTongTien(new[] { Dong(DonThuocService.SoLuongToiDa, 999999999m) }));
        }

        private static DongDonThuoc Dong(int soLuong, decimal donGia)
        {
            return new DongDonThuoc { SoLuong = soLuong, DonGia = donGia };
        }
    }
}
