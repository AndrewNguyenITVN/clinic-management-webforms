using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ClinicManagement.Infrastructure
{
    /// <summary>Các hàm tính toán, định dạng để hiển thị. Không phụ thuộc database hay trang web.</summary>
    public static class DinhDang
    {
        // Thẻ input type="date" luôn gửi và nhận ngày dạng này, dù trình duyệt hiện kiểu khác.
        private const string DangOChonNgay = "yyyy-MM-dd";

        /// <summary>Đổi ngày thành chuỗi để gán vào ô TextMode="Date".</summary>
        public static string GhiOChonNgay(DateTime ngay)
        {
            return ngay.ToString(DangOChonNgay, CultureInfo.InvariantCulture);
        }

        /// <summary>Đọc ngày từ ô TextMode="Date". Trả về false nếu bỏ trống hoặc sai dạng.</summary>
        public static bool DocOChonNgay(string giaTri, out DateTime ngay)
        {
            return DateTime.TryParseExact(giaTri, DangOChonNgay, CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay);
        }

        /// <summary>
        /// Tuổi tròn tại một ngày. Nhận ngày cần tính qua tham số thay vì tự lấy hôm nay,
        /// để kiểm thử được với ngày bất kỳ.
        /// </summary>
        public static int TinhTuoi(DateTime ngaySinh, DateTime tinhDenNgay)
        {
            int tuoi = tinhDenNgay.Year - ngaySinh.Year;

            // Năm nay chưa tới sinh nhật thì bớt một tuổi.
            // Sinh ngày 29/02 thì ở năm không nhuận, AddYears tính sinh nhật là 28/02.
            if (ngaySinh.Date.AddYears(tuoi) > tinhDenNgay.Date)
            {
                tuoi--;
            }
            return tuoi;
        }

        /// <summary>
        /// Bỏ khoảng trắng ở hai đầu, gộp nhiều khoảng trắng hoặc xuống dòng thành một dấu cách.
        /// null thì trả về chuỗi rỗng.
        /// </summary>
        public static string GopKhoangTrang(string giaTri)
        {
            // Normalize: chữ "ễ" có thể là một ký tự hoặc "e" kèm hai dấu rời, tùy bộ gõ.
            // Đưa về một ký tự để tìm kiếm khớp và đếm độ dài đúng.
            return Regex.Replace((giaTri ?? string.Empty).Normalize(), @"\s+", " ").Trim();
        }

        /// <summary>Che các số giữa: 0900000123 thành 0900***123.</summary>
        public static string CheSoDienThoai(string soDienThoai)
        {
            const int soDau = 4;
            const int soCuoi = 3;

            // Số quá ngắn thì che hết, vì giữ lại đầu và cuối là lộ gần như cả số.
            if (string.IsNullOrEmpty(soDienThoai) || soDienThoai.Length <= soDau + soCuoi)
            {
                return "***";
            }
            return soDienThoai.Substring(0, soDau) + "***" + soDienThoai.Substring(soDienThoai.Length - soCuoi);
        }
    }
}
