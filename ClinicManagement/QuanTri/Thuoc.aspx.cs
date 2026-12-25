using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.QuanTri
{
    /// <summary>Danh mục thuốc: thêm, sửa đơn giá và tồn kho ngay trên bảng. Chỉ admin vào được.</summary>
    public partial class QuanLyThuoc : Page   // không đặt tên Thuoc để khỏi trùng với Models.Thuoc
    {
        private readonly ThuocService _service = new ThuocService();

        protected void Page_Load(object sender, EventArgs e)
        {
            revDonGia.ValidationExpression = ThuocService.MauDonGia;
            rgvTonKho.MinimumValue = "0";
            rgvTonKho.MaximumValue = ThuocService.TonKhoToiDa.ToString();

            if (!IsPostBack)
            {
                NapBang();
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                var thuoc = new Thuoc
                {
                    TenThuoc = txtTenThuoc.Text,
                    HoatChat = txtHoatChat.Text,
                    DonViTinh = txtDonViTinh.Text,
                    DonGia = ThuocService.DocDonGia(txtDonGia.Text),
                    TonKho = int.Parse(txtTonKho.Text)      // RangeValidator đã bảo đảm là số nguyên
                };
                _service.Them(thuoc);

                // Chuyển trang để nhấn F5 không gửi lại form.
                SiteMaster.GuiThongBaoSangTrangSau("Đã thêm thuốc " + thuoc.TenThuoc + ".", LoaiThongBao.ThanhCong);
                Response.Redirect("~/QuanTri/Thuoc", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
        }

        protected void chkSapHet_CheckedChanged(object sender, EventArgs e)
        {
            VeCheDoXem();
        }

        // Bấm Sửa: vẽ lại bảng, dòng có số thứ tự EditIndex dùng EditItemTemplate.
        protected void grvThuoc_RowEditing(object sender, GridViewEditEventArgs e)
        {
            // Bảng nạp lại có thể khác lúc người dùng bấm (vừa có thuốc mới), nên tìm dòng theo mã thuốc.
            var thuocId = (int)grvThuoc.DataKeys[e.NewEditIndex].Values["ThuocId"];
            List<Thuoc> danhSach = _service.LayDanhSach(chkSapHet.Checked);
            int viTri = danhSach.FindIndex(x => x.ThuocId == thuocId);

            // Phải sửa cả e.NewEditIndex: hàm này chạy xong thì GridView lấy số đó gán lại cho EditIndex.
            // Bỏ dòng này thì lúc bấm Lưu, GridView coi dòng ở vị trí cũ là dòng đang sửa.
            e.NewEditIndex = viTri;
            grvThuoc.EditIndex = viTri;
            HienBang(danhSach);

            if (viTri >= 0)
            {
                // Đặt con trỏ vào ô đơn giá; trình duyệt tự cuộn tới dòng đang sửa thay vì về đầu trang.
                grvThuoc.Rows[viTri].FindControl("txtSuaDonGia").Focus();
            }
        }

        protected void grvThuoc_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            VeCheDoXem();
        }

        protected void grvThuoc_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            GridViewRow dong = grvThuoc.Rows[e.RowIndex];
            var khoa = grvThuoc.DataKeys[e.RowIndex].Values;
            var tenThuoc = (string)khoa["TenThuoc"];
            try
            {
                bool daLuu = _service.CapNhat(
                    (int)khoa["ThuocId"],
                    ThuocService.DocDonGia(((TextBox)dong.FindControl("txtSuaDonGia")).Text),
                    int.Parse(((TextBox)dong.FindControl("txtSuaTonKho")).Text),
                    (int)khoa["TonKho"]);

                if (daLuu)
                {
                    Master.HienThongBao("Đã lưu " + tenThuoc + ".", LoaiThongBao.ThanhCong);
                }
                else
                {
                    Master.HienThongBao("Tồn kho của " + tenThuoc + " vừa thay đổi, có thể do bác sĩ vừa kê đơn. "
                        + "Chưa lưu gì. Bảng đã cập nhật số mới, vui lòng sửa lại.", LoaiThongBao.CanhBao);
                }
                VeCheDoXem();
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);     // giữ nguyên dòng đang sửa
            }
        }

        private void VeCheDoXem()
        {
            grvThuoc.EditIndex = -1;    // -1: không dòng nào đang sửa
            NapBang();
        }

        private void NapBang()
        {
            HienBang(_service.LayDanhSach(chkSapHet.Checked));
        }

        private void HienBang(List<Thuoc> danhSach)
        {
            grvThuoc.DataSource = danhSach;
            grvThuoc.DataBind();
            litKetQua.Text = danhSach.Count + " thuốc" + (chkSapHet.Checked ? " còn dưới " + ThuocService.NguongSapHet : string.Empty) + ".";
        }
    }
}
