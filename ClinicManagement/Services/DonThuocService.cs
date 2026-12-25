using System.Collections.Generic;
using System.Linq;
using ClinicManagement.DAL;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement.Services
{
    /// <summary>Nghiệp vụ kê đơn thuốc.</summary>
    public class DonThuocService
    {
        public const int SoLuongToiDa = 1000;
        public const int DoDaiCachDungToiDa = 200;
        public const int DoDaiLoiDanToiDa = 500;

        private readonly DonThuocRepository _donThuocRepository = new DonThuocRepository();
        private readonly ThuocRepository _thuocRepository = new ThuocRepository();

        public List<Thuoc> LayDanhSachThuoc()
        {
            return _thuocRepository.LayTatCa();
        }

        /// <summary>Trả về null nếu lượt khám chưa có đơn, hoặc người này không có quyền xem.</summary>
        public DonThuoc LayTheoLuotKham(int luotKhamId, NguoiDung nguoiXem)
        {
            return _donThuocRepository.LayTheoLuotKham(luotKhamId, LuotKhamService.LayKhoaDuocXem(nguoiXem));
        }

        /// <summary>Ghép tên, giá và tồn kho hiện tại vào các dòng đang kê để hiển thị.</summary>
        public List<DongDonThuoc> GhepThongTinThuoc(List<ChiTietDonThuoc> cacDong)
        {
            Dictionary<int, Thuoc> danhMuc = LayDanhSachThuoc().ToDictionary(x => x.ThuocId);
            return cacDong.Where(x => danhMuc.ContainsKey(x.ThuocId)).Select(x => new DongDonThuoc
            {
                ThuocId = x.ThuocId,
                TenThuoc = danhMuc[x.ThuocId].TenThuoc,
                DonViTinh = danhMuc[x.ThuocId].DonViTinh,
                DonGia = danhMuc[x.ThuocId].DonGia,
                TonKho = danhMuc[x.ThuocId].TonKho,
                SoLuong = x.SoLuong,
                CachDung = x.CachDung
            }).ToList();
        }

        public static decimal TinhTongTien(IEnumerable<DongDonThuoc> cacDong)
        {
            return cacDong.Sum(x => x.ThanhTien);
        }

        /// <summary>
        /// Lưu đơn, các dòng thuốc và trừ kho trong một transaction: hoặc lưu hết, hoặc không lưu gì.
        /// Ném KhongDuTonKhoException nếu thiếu thuốc, DuLieuKhongHopLeException nếu dữ liệu sai
        /// hoặc bác sĩ không được kê đơn cho lượt khám này. Trả về mã đơn vừa lưu.
        /// </summary>
        public int KeDon(int luotKhamId, NguoiDung bacSi, List<ChiTietDonThuoc> cacDong, string loiDan)
        {
            Dictionary<int, Thuoc> danhMuc = LayDanhSachThuoc().ToDictionary(x => x.ThuocId);
            KiemTra(cacDong, danhMuc);

            loiDan = DinhDang.GopKhoangTrang(loiDan);
            if (loiDan.Length > DoDaiLoiDanToiDa)
            {
                throw new DuLieuKhongHopLeException("Lời dặn tối đa " + DoDaiLoiDanToiDa + " ký tự.");
            }

            int maDon = 0;
            DbHelper.ChayTrongTransaction(giaoDich =>
            {
                int? donThuocId = _donThuocRepository.Them(giaoDich, luotKhamId, bacSi.NguoiDungId,
                    loiDan.Length == 0 ? null : loiDan);
                if (donThuocId == null)
                {
                    throw new DuLieuKhongHopLeException(
                        "Không kê được đơn: lượt khám đã có đơn, chưa có chẩn đoán hoặc không do bạn khám.");
                }

                // Mọi đơn đều trừ kho theo thứ tự mã thuốc tăng dần. Nếu đơn này giữ thuốc A chờ thuốc B,
                // còn đơn kia giữ B chờ A, thì cả hai chờ nhau mãi (deadlock).
                foreach (ChiTietDonThuoc dong in cacDong.OrderBy(x => x.ThuocId))
                {
                    int tonKho;
                    if (!_thuocRepository.TruTonKho(giaoDich, dong, out tonKho))
                    {
                        throw new KhongDuTonKhoException(danhMuc[dong.ThuocId].TenThuoc, dong.SoLuong, tonKho);
                    }
                }

                // Lưu các dòng theo đúng thứ tự bác sĩ đã kê.
                foreach (ChiTietDonThuoc dong in cacDong)
                {
                    _donThuocRepository.ThemDong(giaoDich, donThuocId.Value, dong);
                }
                maDon = donThuocId.Value;
            });
            return maDon;
        }

        private static void KiemTra(List<ChiTietDonThuoc> cacDong, Dictionary<int, Thuoc> danhMuc)
        {
            if (cacDong.Count == 0)
            {
                throw new DuLieuKhongHopLeException("Đơn chưa có thuốc nào.");
            }
            if (cacDong.Select(x => x.ThuocId).Distinct().Count() != cacDong.Count)
            {
                throw new DuLieuKhongHopLeException("Mỗi thuốc chỉ được có một dòng trong đơn.");
            }

            foreach (ChiTietDonThuoc dong in cacDong)
            {
                dong.CachDung = DinhDang.GopKhoangTrang(dong.CachDung);
                if (!danhMuc.ContainsKey(dong.ThuocId))
                {
                    throw new DuLieuKhongHopLeException("Đơn có thuốc không còn trong danh mục.");
                }
                if (dong.SoLuong < 1 || dong.SoLuong > SoLuongToiDa)
                {
                    throw new DuLieuKhongHopLeException("Số lượng mỗi thuốc phải từ 1 đến " + SoLuongToiDa + ".");
                }
                if (dong.CachDung.Length == 0 || dong.CachDung.Length > DoDaiCachDungToiDa)
                {
                    throw new DuLieuKhongHopLeException("Cách dùng phải có từ 1 đến " + DoDaiCachDungToiDa + " ký tự.");
                }
            }
        }
    }
}
