using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Quản lý danh mục thuốc và tồn kho.</summary>
    public class ThuocService
    {
        /// <summary>Tồn kho dưới số này thì coi là sắp hết.</summary>
        public const int NguongSapHet = 50;

        public const int TonKhoToiDa = 1000000;
        public const int DoDaiTenToiDa = 150;
        public const int DoDaiDonViToiDa = 20;

        /// <summary>
        /// Đơn giá là số nguyên đồng: 1500 hoặc 1.500. Không nhận dấu phẩy,
        /// vì theo cách viết tiếng Việt thì 1,500 là một đồng rưỡi.
        /// Dạng có dấu chấm phải đứng trước: Validator lấy kết quả khớp đầu tiên,
        /// nếu đảo lại thì với 1.500 nó chỉ khớp được số 1 rồi báo sai.
        /// </summary>
        public const string MauDonGia = @"[0-9]{1,3}(\.[0-9]{3}){1,2}|[0-9]{1,9}";

        private readonly ThuocRepository _repository = new ThuocRepository();

        public List<Thuoc> LayDanhSach(bool chiSapHet)
        {
            List<Thuoc> danhSach = _repository.LayTatCa();
            return chiSapHet ? danhSach.Where(LaSapHet).ToList() : danhSach;
        }

        public static bool LaSapHet(Thuoc thuoc)
        {
            return thuoc.TonKho < NguongSapHet;
        }

        /// <summary>Đổi "1.500" thành 1500. Viết sai dạng thì ném DuLieuKhongHopLeException.</summary>
        public static decimal DocDonGia(string giaTri)
        {
            giaTri = (giaTri ?? string.Empty).Trim();
            if (!Regex.IsMatch(giaTri, "^(" + MauDonGia + @")\z"))
            {
                throw new DuLieuKhongHopLeException("Đơn giá là số nguyên đồng, ví dụ 1500 hoặc 1.500.");
            }
            return decimal.Parse(giaTri.Replace(".", string.Empty), NumberStyles.None, CultureInfo.InvariantCulture);
        }

        /// <summary>Dữ liệu sai hoặc trùng tên thì ném DuLieuKhongHopLeException và không ghi gì.</summary>
        public void Them(Thuoc thuoc)
        {
            thuoc.TenThuoc = DinhDang.GopKhoangTrang(thuoc.TenThuoc);
            thuoc.HoatChat = DinhDang.GopKhoangTrang(thuoc.HoatChat);
            thuoc.DonViTinh = DinhDang.GopKhoangTrang(thuoc.DonViTinh);

            KiemTraDoDai(thuoc.TenThuoc, "Tên thuốc", DoDaiTenToiDa);
            KiemTraDoDai(thuoc.HoatChat, "Hoạt chất", DoDaiTenToiDa);
            KiemTraDoDai(thuoc.DonViTinh, "Đơn vị tính", DoDaiDonViToiDa);
            KiemTraSo(thuoc.DonGia, thuoc.TonKho);

            if (!_repository.Them(thuoc))
            {
                throw new DuLieuKhongHopLeException("Đã có thuốc tên " + thuoc.TenThuoc + ".");
            }
        }

        /// <summary>
        /// Sửa đơn giá và tồn kho. tonKhoCu là số người sửa đang nhìn thấy.
        /// Trả về false, không ghi gì, nếu tồn kho đã bị thay đổi sau lúc đó.
        /// Đơn thuốc cũ không đổi, vì mỗi dòng đơn đã lưu riêng đơn giá lúc kê.
        /// </summary>
        public bool CapNhat(int thuocId, decimal donGia, int tonKho, int tonKhoCu)
        {
            KiemTraSo(donGia, tonKho);
            return _repository.CapNhat(thuocId, donGia, tonKho, tonKhoCu);
        }

        private static void KiemTraDoDai(string giaTri, string tenO, int toiDa)
        {
            if (giaTri.Length == 0 || giaTri.Length > toiDa)
            {
                throw new DuLieuKhongHopLeException(tenO + " phải có từ 1 đến " + toiDa + " ký tự.");
            }
        }

        private static void KiemTraSo(decimal donGia, int tonKho)
        {
            if (donGia < 0 || donGia != decimal.Truncate(donGia))
            {
                throw new DuLieuKhongHopLeException("Đơn giá phải là số nguyên đồng, không âm.");
            }
            if (tonKho < 0 || tonKho > TonKhoToiDa)
            {
                throw new DuLieuKhongHopLeException("Tồn kho phải từ 0 đến " + TonKhoToiDa.ToString("N0") + ".");
            }
        }
    }
}
