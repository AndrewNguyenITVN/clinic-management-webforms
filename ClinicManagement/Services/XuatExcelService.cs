using System.Collections.Generic;
using System.IO;
using ClinicManagement.Models;
using ClosedXML.Excel;

namespace ClinicManagement.Services
{
    /// <summary>Tạo file Excel (.xlsx) bằng thư viện ClosedXML. Máy chủ không cần cài Excel.</summary>
    public class XuatExcelService
    {
        // Không xuất số điện thoại, địa chỉ, số thẻ BHYT: file tải về dễ bị chuyển đi nơi khác.
        private static readonly string[] TieuDe =
        {
            "STT", "Ngày khám", "Giờ khám", "Mã BN", "Họ tên", "Ngày sinh", "Giới tính",
            "Khoa", "Bác sĩ", "Lý do khám", "Chẩn đoán", "Mã ICD", "Trạng thái"
        };

        /// <summary>Trả về nội dung file, chưa ghi xuống đĩa.</summary>
        public byte[] TaoFileLuotKham(List<LuotKhamChiTiet> danhSach)
        {
            using (var file = new XLWorkbook())
            {
                IXLWorksheet trang = file.Worksheets.Add("Lượt khám");

                // Trong Excel, dòng và cột đếm từ 1, không phải từ 0.
                for (int i = 0; i < TieuDe.Length; i++)
                {
                    trang.Cell(1, i + 1).Value = TieuDe[i];
                }

                for (int i = 0; i < danhSach.Count; i++)
                {
                    GhiDong(trang, i + 2, i + 1, danhSach[i]);
                }

                DinhDangTrang(trang);

                using (var boNho = new MemoryStream())
                {
                    file.SaveAs(boNho);
                    return boNho.ToArray();
                }
            }
        }

        private static void GhiDong(IXLWorksheet trang, int dong, int stt, LuotKhamChiTiet luotKham)
        {
            trang.Cell(dong, 1).Value = stt;
            trang.Cell(dong, 2).Value = luotKham.NgayKham.Date;         // ghi DateTime, không ghi chuỗi, để Excel sắp xếp và lọc được
            trang.Cell(dong, 3).Value = luotKham.NgayKham.TimeOfDay;

            // Gán Value kiểu string thì ô luôn là chữ, kể cả khi nội dung bắt đầu bằng dấu "=".
            trang.Cell(dong, 4).Value = luotKham.MaBN;
            trang.Cell(dong, 5).Value = luotKham.HoTenBenhNhan;
            trang.Cell(dong, 6).Value = luotKham.NgaySinh;
            trang.Cell(dong, 7).Value = luotKham.GioiTinh;
            trang.Cell(dong, 8).Value = luotKham.TenKhoa;
            trang.Cell(dong, 9).Value = luotKham.TenBacSi;              // null thì để ô trống
            trang.Cell(dong, 10).Value = luotKham.LyDoKham;
            trang.Cell(dong, 11).Value = luotKham.ChanDoan;
            trang.Cell(dong, 12).Value = luotKham.MaICD;
            trang.Cell(dong, 13).Value = luotKham.TenTrangThai;
        }

        private static void DinhDangTrang(IXLWorksheet trang)
        {
            trang.Column(2).Style.DateFormat.Format = "dd/MM/yyyy";
            trang.Column(3).Style.DateFormat.Format = "HH:mm";
            trang.Column(6).Style.DateFormat.Format = "dd/MM/yyyy";

            trang.Row(1).Style.Font.Bold = true;
            trang.SheetView.FreezeRows(1);              // dòng tiêu đề đứng yên khi cuộn
            trang.RangeUsed().SetAutoFilter();          // nút lọc ở mỗi cột

            // Rộng vừa nội dung, trong khoảng 6 đến 50 ký tự. Phải viết 6.0 và 50.0:
            // nếu viết 6 và 50 (số nguyên) thì ClosedXML hiểu là chỉ xét từ dòng 6 đến dòng 50.
            trang.Columns().AdjustToContents(6.0, 50.0);
        }
    }
}
