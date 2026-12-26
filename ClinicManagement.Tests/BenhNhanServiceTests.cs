using ClinicManagement.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClinicManagement.Tests
{
    [TestClass]
    public class BenhNhanServiceTests
    {
        [DataTestMethod]
        [DataRow("0312345678")]
        [DataRow("0512345678")]
        [DataRow("0712345678")]
        [DataRow("0812345678")]
        [DataRow("0912345678")]
        public void LaSoDienThoaiHopLe_DungDauSoVaDu10So_TraVeTrue(string soDienThoai)
        {
            Assert.IsTrue(BenhNhanService.LaSoDienThoaiHopLe(soDienThoai));
        }

        [DataTestMethod]
        [DataRow("091234567", DisplayName = "Thiếu một số")]
        [DataRow("09123456789", DisplayName = "Thừa một số")]
        [DataRow("0212345678", DisplayName = "Đầu số máy bàn")]
        [DataRow("1912345678", DisplayName = "Không bắt đầu bằng 0")]
        [DataRow("+84912345678", DisplayName = "Viết dạng +84")]
        [DataRow("09123a5678", DisplayName = "Có chữ")]
        [DataRow("0912 345 678", DisplayName = "Có dấu cách")]
        [DataRow("0912.345.678", DisplayName = "Có dấu chấm")]
        [DataRow(" 0912345678", DisplayName = "Dấu cách ở đầu")]
        [DataRow("0912345678\n", DisplayName = "Xuống dòng ở cuối")]
        [DataRow("٠912345678", DisplayName = "Chữ số Ả Rập")]
        [DataRow("", DisplayName = "Rỗng")]
        [DataRow(null, DisplayName = "null")]
        public void LaSoDienThoaiHopLe_SaiDang_TraVeFalse(string soDienThoai)
        {
            Assert.IsFalse(BenhNhanService.LaSoDienThoaiHopLe(soDienThoai));
        }
    }
}
