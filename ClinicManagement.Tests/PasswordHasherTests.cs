using System;
using ClinicManagement.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClinicManagement.Tests
{
    [TestClass]
    public class PasswordHasherTests
    {
        private const string MatKhau = "MatKhau@123";

        [TestMethod]
        public void BamMatKhau_CungMatKhauHaiLan_RaSaltVaHashKhacNhau()
        {
            byte[] salt1, salt2;
            byte[] hash1 = PasswordHasher.BamMatKhau(MatKhau, out salt1);
            byte[] hash2 = PasswordHasher.BamMatKhau(MatKhau, out salt2);

            // CollectionAssert so từng phần tử; Assert.AreNotEqual chỉ so tham chiếu của mảng.
            CollectionAssert.AreNotEqual(salt1, salt2);
            CollectionAssert.AreNotEqual(hash1, hash2);
        }

        [TestMethod]
        public void BamMatKhau_DoDaiKhopVoiCotTrongDatabase()
        {
            byte[] salt;
            byte[] hash = PasswordHasher.BamMatKhau(MatKhau, out salt);

            Assert.AreEqual(16, salt.Length);
            Assert.AreEqual(32, hash.Length);
        }

        [TestMethod]
        public void KiemTraMatKhau_DungMatKhau_TraVeTrue()
        {
            byte[] salt;
            byte[] hash = PasswordHasher.BamMatKhau(MatKhau, out salt);

            Assert.IsTrue(PasswordHasher.KiemTraMatKhau(MatKhau, hash, salt));
        }

        [TestMethod]
        public void KiemTraMatKhau_SaiMatKhau_TraVeFalse()
        {
            byte[] salt;
            byte[] hash = PasswordHasher.BamMatKhau(MatKhau, out salt);

            Assert.IsFalse(PasswordHasher.KiemTraMatKhau("SaiMatKhau", hash, salt));
            Assert.IsFalse(PasswordHasher.KiemTraMatKhau("matkhau@123", hash, salt), "Phải phân biệt hoa thường.");
        }

        [TestMethod]
        public void MatKhauRong_BiTuChoi()
        {
            byte[] salt;
            Assert.ThrowsException<ArgumentException>(() => PasswordHasher.BamMatKhau("", out salt));

            byte[] hash = PasswordHasher.BamMatKhau(MatKhau, out salt);
            Assert.IsFalse(PasswordHasher.KiemTraMatKhau("", hash, salt));
            Assert.IsFalse(PasswordHasher.KiemTraMatKhau(null, hash, salt));
        }
    }
}
