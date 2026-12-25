using System;
using System.Security.Cryptography;

namespace ClinicManagement.Infrastructure
{
    /// <summary>
    /// Băm mật khẩu bằng PBKDF2-SHA256. Database chỉ lưu hash và salt, không lưu mật khẩu.
    /// Lớp static vì không giữ trạng thái: kết quả chỉ phụ thuộc vào tham số truyền vào.
    /// </summary>
    public static class PasswordHasher
    {
        // Độ dài phải khớp với cột MatKhauSalt VARBINARY(16) và MatKhauHash VARBINARY(32).
        private const int DoDaiSalt = 16;
        private const int DoDaiHash = 32;

        // Lặp nhiều vòng để mỗi lần thử mật khẩu đều chậm, kẻ tấn công khó dò hàng loạt.
        // Đổi số này thì mọi mật khẩu đã lưu sẽ không còn khớp.
        private const int SoVongLap = 100000;

        // 32 ký tự, bỏ i, o, 0, 1 vì dễ đọc nhầm. Đúng 32 vì 256 chia hết cho 32: ký tự nào cũng có cơ hội như nhau.
        private const string KyTuMatKhau = "abcdefghjklmnpqrstuvwxyz23456789";

        /// <summary>Sinh salt mới và trả về hash của mật khẩu. Phải lưu cả hai vào database.</summary>
        public static byte[] BamMatKhau(string matKhau, out byte[] salt)
        {
            if (string.IsNullOrEmpty(matKhau))
            {
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(matKhau));
            }

            salt = new byte[DoDaiSalt];
            // Không dùng lớp Random: số của Random đoán trước được.
            using (var boSinhSo = RandomNumberGenerator.Create())
            {
                boSinhSo.GetBytes(salt);
            }

            return TinhHash(matKhau, salt);
        }

        /// <summary>Sinh mật khẩu ngẫu nhiên để cấp cho người dùng.</summary>
        public static string TaoMatKhauNgauNhien(int doDai)
        {
            var cacByte = new byte[doDai];
            using (var boSinhSo = RandomNumberGenerator.Create())
            {
                boSinhSo.GetBytes(cacByte);
            }

            var kyTu = new char[doDai];
            for (int i = 0; i < doDai; i++)
            {
                kyTu[i] = KyTuMatKhau[cacByte[i] % KyTuMatKhau.Length];
            }
            return new string(kyTu);
        }

        /// <summary>Băm lại mật khẩu vừa nhập với salt đã lưu rồi so với hash đã lưu.</summary>
        public static bool KiemTraMatKhau(string matKhau, byte[] hash, byte[] salt)
        {
            if (string.IsNullOrEmpty(matKhau) || hash == null || salt == null)
            {
                return false;
            }

            return SoSanhThoiGianCoDinh(TinhHash(matKhau, salt), hash);
        }

        private static byte[] TinhHash(string matKhau, byte[] salt)
        {
            // Phải ghi rõ SHA256, vì mặc định của lớp này là SHA1.
            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, SoVongLap, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(DoDaiHash);
            }
        }

        // Luôn duyệt hết mảng thay vì dừng ở byte sai đầu tiên: thời gian chạy
        // không cho biết đã đúng được bao nhiêu byte.
        private static bool SoSanhThoiGianCoDinh(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int khacBiet = 0;
            for (int i = 0; i < a.Length; i++)
            {
                khacBiet |= a[i] ^ b[i];    // hai byte giống nhau thì XOR bằng 0
            }
            return khacBiet == 0;
        }
    }
}
